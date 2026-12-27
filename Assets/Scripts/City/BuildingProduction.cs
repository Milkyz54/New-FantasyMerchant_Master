using System;
using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// What the workshops make. A Sawmill, an Iron Foundry and a Research Laboratory work on the same days on which other buildings earn; when a round is
    /// done, its goods go into the hero's bag, or into the warehouse if they do not fit. How much and how often stands in Resources/Data/BuildingProduction.csv.
    /// </summary>
    public static class BuildingProduction
    {
        public sealed class Round
        {
            public string BuildingId, ItemId;
            public int Amount, Days;

            /// <summary>What a day of this work is worth at the usual price of the goods.</summary>
            public int WorthPerDay => ItemDatabase.TryGetItem(ItemId, out ItemDbEntry item) ? Mathf.RoundToInt(item.sellPrice * Amount / (float)Days) : 0;
        }

        private const string Table = "Data/BuildingProduction";
        private const float Nearly = .001f;                                 // five times a fifth is not quite a whole

        private static Dictionary<string, Round> rounds;
        private static readonly List<(string item, int count, bool stored)> made = new();
        private static int madeOn = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Forget()
        {
            rounds = null;
            made.Clear();
            madeOn = -1;
        }

        public static IEnumerable<Round> All => Rounds.Values;

        private static Dictionary<string, Round> Rounds
        {
            get
            {
                if (rounds != null) return rounds;
                rounds = new Dictionary<string, Round>(StringComparer.OrdinalIgnoreCase);
                TextAsset table = Resources.Load<TextAsset>(Table);
                List<string[]> rows = table ? LanguageBook.Cells(table.text) : new List<string[]>();
                for (int i = 1; i < rows.Count; i++)
                {
                    string[] cell = rows[i];
                    if (cell.Length < 4 || !int.TryParse(cell[2], out int amount) || !int.TryParse(cell[3], out int days) || amount <= 0 || days <= 0) continue;
                    rounds[cell[0].Trim()] = new Round { BuildingId = cell[0].Trim(), ItemId = cell[1].Trim(), Amount = amount, Days = days };
                }
                return rounds;
            }
        }

        public static bool TryGet(string buildingId, out Round round)
        {
            round = null;
            return !string.IsNullOrWhiteSpace(buildingId) && Rounds.TryGetValue(buildingId.Trim(), out round);
        }

        /// <summary>
        /// One day's work of every workshop that stands and is whole; returns how many things came out. A helpful neighbour that lets other buildings earn
        /// more lets these work faster. Nobody works while the town riots.
        /// </summary>
        public static int WorkADay(BuildingSystem buildings, int dayNumber)
        {
            madeOn = dayNumber;
            made.Clear();
            if (buildings == null || Riot) return 0;
            int all = 0;
            foreach (BuildingSystem.PlacedBuilding one in buildings.GetPlacedBuildings())
            {
                if (one == null || one.isDamaged || !TryGet(one.buildingId, out Round round)) continue;
                one.workDays += Speed(one.instanceGuid);
                int times = Mathf.FloorToInt(one.workDays / round.Days + Nearly);
                if (times <= 0 || !Store(round.ItemId, times * round.Amount, out bool stored)) continue;        // nowhere to put it: it stays in the workshop until tomorrow
                one.workDays = Mathf.Max(0f, one.workDays - times * round.Days);
                all += times * round.Amount;
                int same = made.FindIndex(m => m.item == round.ItemId && m.stored == stored);
                if (same < 0) made.Add((round.ItemId, times * round.Amount, stored));
                else made[same] = (round.ItemId, made[same].count + times * round.Amount, stored);
            }
            if (made.Count > 0) WorkshopNews.Tell(made);
            return all;
        }

        private static bool Riot => CityScoreManager.Instance != null && CityScoreManager.Instance.BlocksProduction();

        private static float Speed(string instanceGuid) => 1f + Mathf.Max(0f, BuildingSynergyRuntimeStore.IncomeBonus(instanceGuid));

        private static bool Store(string item, int count, out bool stored)
        {
            stored = false;
            if (InventoryGateway.TryAdd(item, count)) return true;
            stored = true;
            return InventoryGateway.TryAddTo(InventoryOwner.Main, item, count);
        }

        /// <summary>For the page at the end of the day, which is written twice for the same day: what the workshops made on it, or nothing.</summary>
        public static string LineForDay(int dayNumber)
        {
            if (madeOn != dayNumber || made.Count == 0) return string.Empty;
            var each = new List<string>();
            foreach ((string item, int count, _) in made) each.Add(Goods(item, count));
            return "\nMade in your workshops: " + string.Join(", ", each);
        }

        /// <summary>When the goods of this workshop are ready, or why nobody works; empty for every other building and for one that lies in ruins.</summary>
        public static string Next(BuildingSystem.PlacedBuilding one)
        {
            if (one == null || one.isDamaged || !TryGet(one.buildingId, out Round round)) return string.Empty;
            if (Riot) return "Nobody works while the town riots.";
            int days = Mathf.Max(1, Mathf.CeilToInt((round.Days - one.workDays) / Speed(one.instanceGuid) - Nearly));
            return (days == 1 ? "Ready tonight: " : $"Ready in {days} days: ") + Goods(round.ItemId, round.Amount);
        }

        internal static string Goods(string item, int count) => $"{ItemDatabase.GetItemDisplayName(item)} x{count}";
    }

    /// <summary>The workshops finish at night. This tells it in the morning, when the page of the day is closed and somebody can read it.</summary>
    internal sealed class WorkshopNews : MonoBehaviour
    {
        private const float Rests = .8f, Reads = 5f;

        private static WorkshopNews live;
        private readonly List<string> bag = new(), warehouse = new();
        private float since;

        internal static void Tell(List<(string item, int count, bool stored)> made)
        {
            if (!Application.isPlaying) return;
            if (!live)
            {
                var host = new GameObject("__WorkshopNews");
                DontDestroyOnLoad(host);
                live = host.AddComponent<WorkshopNews>();
            }
            foreach ((string item, int count, bool stored) in made) (stored ? live.warehouse : live.bag).Add(BuildingProduction.Goods(item, count));
        }

        private static bool Night() => SleepSequence.IsRunning || DailySummaryPanelVisibilityBridge.IsOpen || Time.timeScale <= 0f
            || FindFirstObjectByType<SleepPanel>() is { } bed && bed && bed.IsEndingTheDay;

        private void Update()
        {
            if (Night())
            {
                since = 0f;
                return;
            }
            since += Time.unscaledDeltaTime;
            if (since < Rests) return;
            if (bag.Count > 0) Say("Your workshops are done. In your bag: ", bag);
            if (warehouse.Count > 0) Say("Your bag is full. In the warehouse: ", warehouse);
            Destroy(gameObject);
        }

        private static void Say(string where, List<string> goods) =>
            ToastQueueManager.Enqueue(ToastQueuePriority.P4_Low, where + string.Join(", ", goods), ToastQueuePlacement.TopCenter, ToastQueueStyle.Success, Reads);
    }
}
