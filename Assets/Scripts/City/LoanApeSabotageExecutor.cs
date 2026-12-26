using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// V9 §21.2 (C02, rev 63) — the single code path that damages buildings for overdue loan debt.
    /// Overdue &gt; 3 days (day 4 on): the Ape damages ONE random owned building per day that is not damaged yet.
    /// No tier loss ever; the player repairs it. Already damaged buildings are never hit again; when every
    /// eligible building is damaged nothing more happens. Runs at most once per game day (guard persisted
    /// on <see cref="CityBuildingSystem.LastApeSabotageDayIndex"/>). The walk-in animation is visual only.
    /// The day may turn at midnight, but he comes at 06:00, when the hero has slept (owner 2026-12-26).
    /// </summary>
    public static class LoanApeSabotageExecutor
    {
        public struct Result
        {
            public bool ran;
            /// <summary>Instance guid of the placed BuildingDB building damaged today (empty if none).</summary>
            public string damagedPlacedGuid;
            /// <summary>CityBuildingSystem (heart-unlocked) id damaged today (empty if none).</summary>
            public string damagedCityBuildingId;

            public int NewlyDamagedTotal =>
                (string.IsNullOrEmpty(damagedPlacedGuid) ? 0 : 1) + (string.IsNullOrEmpty(damagedCityBuildingId) ? 0 : 1);

            public bool HasEffect => NewlyDamagedTotal > 0;
        }

        /// <summary>What the last run broke, so that the walk-in goes to that very building. Not saved.</summary>
        public static Result Latest { get; private set; }

        private const int NoDay = -1;
        private static int s_dueDay = NoDay;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget()
        {
            Latest = default;
            s_dueDay = NoDay;
        }

        public static bool ShouldSabotage(int overdueDays)
        {
            return overdueDays > LoanDelinquencyActionRules.SabotageThresholdDays;
        }

        /// <summary>
        /// The day's settlement asks for him. Where there is a clock he waits for the morning (<see cref="ComeWithTheMorning"/>); without one he comes at once.
        /// </summary>
        public static Result ExecuteForCurrentDay(CityBuildingSystem city, int overdueDays)
        {
            if (Application.isPlaying && Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include) != null)
            {
                s_dueDay = CurrentDayIndex();
                return default;
            }

            return ExecuteNow(city, overdueDays);
        }

        /// <summary>06:00. What the settlement asked for happens now, once; whoever has paid in the meantime is left alone.</summary>
        public static void ComeWithTheMorning()
        {
            if (s_dueDay == NoDay)
            {
                return;
            }

            int day = s_dueDay;
            s_dueDay = NoDay;
            CityFinanceSystem finance = Object.FindFirstObjectByType<CityFinanceSystem>(FindObjectsInactive.Include);
            if (finance == null || day != CurrentDayIndex())
            {
                return;
            }

            Result sabotage = ExecuteNow(null, finance.DelinquentDays);
            if (sabotage.HasEffect)
            {
                UIManager.Instance?.ShowPrompt(
                    $"Ape Loan Broker damaged {sabotage.NewlyDamagedTotal} building(s) due to overdue debt!");
            }
        }

        private static int CurrentDayIndex()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            return cycle != null ? cycle.TotalDaysElapsed : -1;
        }

        /// <summary>Resolves systems + current day and runs <see cref="Execute"/>.</summary>
        private static Result ExecuteNow(CityBuildingSystem city, int overdueDays)
        {
            if (city == null)
            {
                city = Object.FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
            }

            BuildingSystem buildings = BuildingSystem.Instance ??
                Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
            return Execute(city, buildings, overdueDays, CurrentDayIndex());
        }

        /// <param name="rng">Optional deterministic RNG (tests). Null = UnityEngine.Random.</param>
        public static Result Execute(
            CityBuildingSystem city,
            BuildingSystem buildings,
            int overdueDays,
            int dayIndex,
            System.Random rng = null)
        {
            Result result = default;
            if (!ShouldSabotage(overdueDays) || (city == null && buildings == null))
            {
                return result;
            }

            if (city != null && dayIndex >= 0 && city.LastApeSabotageDayIndex == dayIndex)
            {
                return result;
            }

            result.ran = true;
            Latest = result;
            city?.MarkApeSabotageDay(dayIndex);

            List<string> placedCandidates = CollectPlacedCandidates(buildings);
            List<string> cityCandidates = city != null ? city.GetUndamagedUnlockedBuildingIds() : new List<string>();
            int total = placedCandidates.Count + cityCandidates.Count;
            if (total == 0)
            {
                Debug.Log($"[LoanSharkApe] overdue={overdueDays} day={dayIndex} — every eligible building already damaged.");
                return result;
            }

            int pick = rng != null ? rng.Next(total) : Random.Range(0, total);
            if (pick < placedCandidates.Count)
            {
                string guid = placedCandidates[pick];
                if (buildings.SetPlacedDamaged(guid, true))
                {
                    result.damagedPlacedGuid = guid;
                }
            }
            else
            {
                string id = city.ApplyApeSabotageToBuildingId(cityCandidates[pick - placedCandidates.Count]);
                result.damagedCityBuildingId = id ?? string.Empty;
            }

            Latest = result;
            Debug.Log(
                $"[LoanSharkApe] overdue={overdueDays} day={dayIndex} damagedPlaced='{result.damagedPlacedGuid}' " +
                $"damagedCity='{result.damagedCityBuildingId}' candidates={total}");
            return result;
        }

        private static List<string> CollectPlacedCandidates(BuildingSystem buildings)
        {
            var guids = new List<string>();
            if (buildings == null)
            {
                return guids;
            }

            IReadOnlyList<BuildingSystem.PlacedBuilding> placed = buildings.GetPlacedBuildings();
            for (int i = 0; i < placed.Count; i++)
            {
                BuildingSystem.PlacedBuilding p = placed[i];
                if (p == null || p.isDamaged || string.IsNullOrWhiteSpace(p.instanceGuid)
                    || !LoanApeSabotageTargetRules.IsEligibleBuildingDbTarget(p.buildingId))
                {
                    continue;
                }

                guids.Add(p.instanceGuid);
            }

            return guids;
        }
    }
}
