#if UNITY_EDITOR
using System;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Fishing;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Manual §SEA-7 and §PEARLMERE (Editor, Play Mode only). The boat comes from day 12 on, each evening of Pearlmere needs a day of its own, and Ink and
    /// the Overdue Fleet come when the dice of the day say so; these go straight there. They change the running game and what it saves, so take a game that may be thrown away.
    /// </summary>
    public static class SeaManualTestEditorMenu
    {
        private const string Root = "FantasyMerchant/Debug/SEA-7 Sea And Pearlmere/";

        [MenuItem(Root + "Aboard, With Rod And Bait", false, 2600)]
        private static void Aboard() => Sail(10, SeaMap.Start);

        [MenuItem(Root + "The Next Bite Is A Special One", false, 2601)]
        private static void Special()
        {
            if (!Playing()) return;
            var special = SeaFish.All.Where(fish => fish.Tier == SeaTier.Special).ToArray();
            SeaFishing.Next = special[UnityEngine.Random.Range(0, special.Length)];
            Debug.Log($"[SEA-7] The next bite at the rail is a {SeaFish.All.First(fish => fish == SeaFishing.Next).Name}.");
        }

        [MenuItem(Root + "The Song At Mermaid Shoal", false, 2602)]
        private static void Song()
        {
            if (!Playing()) return;
            To(PearlStory.Listen);
            foreach (var (id, count) in PearlRules.BreathPearl) Bag(id, count);
            Sail(17, PearlShoal.Rock + new Vector2(-3f, 10f));
        }

        [MenuItem(Root + "Ink Comes, As For The First Time", false, 2603)]
        private static void InkComes()
        {
            if (!Playing()) return;
            var log = SeaSaveBridge.Now;
            (log.inkMet, log.inkShells) = (false, false);
            Bag(SeaFavour.Shell, SeaFavour.Shells);
            SeaInk.Called = true;
            Out(new Vector2(10f, 12f));
        }

        // They do not come where they may not follow, near The Narrows and in the light of Lantern Rock, so the boat is put into open water first.
        [MenuItem(Root + "The Overdue Fleet, As For The First Time", false, 2604)]
        private static void FleetComes()
        {
            if (!Playing()) return;
            var log = SeaSaveBridge.Now;
            (log.fleetMet, log.homeKnown, log.fleetCaught) = (false, false, 0);
            SeaFleet.Called = true;
            Sail(11, new Vector2(2f, 8f));
        }

        [MenuItem(Root + "Somebody Comes Up Beside The Boat", false, 2605)]
        private static void Guest()
        {
            if (!Playing()) return;
            SeaGuests.Called = true;
            Out(new Vector2(10f, 12f));
        }

        [MenuItem(Root + "Tully At The Beach", false, 2606)]
        private static void Tully()
        {
            if (!Playing()) return;
            SeaTully.Called = true;
            Clock(9);
            ZoneSceneTeleport.LoadSceneWithSpawn(LakeNavContext.LakeSceneName, SeaTully.Stands + new Vector2(1f, -1.6f));
        }

        [MenuItem(Root + "With Noland, And A Fish For All He Builds", false, 2607)]
        private static void Makings()
        {
            if (!Playing()) return;
            SeaSaveBridge.Now.sunSails = false;
            var left = SeaMakings.All.SelectMany(piece => piece.Needs).GroupBy(need => need.Fish).Where(same => !Bag(same.Key.Id, same.Sum(need => need.Count))).Select(same => same.Key.Name).ToArray();
            if (left.Length > 0) Debug.LogWarning($"[SEA-7] The bag is full. No room for: {string.Join(", ", left)}. Let Noland build, or put something into the chest, and choose this again.");
            Clock(9);
            ZoneSceneTeleport.LoadSceneWithSpawn(SeaDust.Scene, LakeNolandShopInteriorRules.PlayerSpawnPosition);
        }

        [MenuItem(Root + "After The Story, A Tail On The Whale Road", false, 2608)]
        private static void Tail()
        {
            if (!Playing()) return;
            Ended(1);
            Sail(15, SeaMap.WhaleRoad + new Vector2(0f, 3f));
        }

        [MenuItem(Root + "After The Story, 20.59 At Sea", false, 2609)]
        private static void Lull()
        {
            if (!Playing()) return;
            Ended(2);
            Sail(20, SeaMap.Start, 50);
        }

        [MenuItem(Root + "Evening 1, The Shut Gate", false, 2610)]
        private static void One() => Evening("r1_gate", 1);

        [MenuItem(Root + "Evening 2, The Market", false, 2611)]
        private static void Two() => Evening("r2_market", 2);

        [MenuItem(Root + "Evening 3, The Queen", false, 2612)]
        private static void Three() => Evening("r3_door", 3);

        [MenuItem(Root + "Evening 4, The Seven Debts", false, 2613)]
        private static void Four() => Evening("r4_brine", 4);

        [MenuItem(Root + "Evening 5, Fathom Wakes", false, 2614)]
        private static void Five() => Evening("r5_waking", 5);

        [MenuItem(Root + "After The Story, The Gate Is Open", false, 2620)]
        private static void Gate() => After(1);

        [MenuItem(Root + "After The Story, The Lullaby", false, 2621)]
        private static void Lullaby() => After(2);

        [MenuItem(Root + "A King For Maelis", false, 2622)]
        private static void King()
        {
            if (!Playing()) return;
            var log = Ended(1);
            Bag(PearlRules.Oyster, 1);
            Below(log, PearlMap.ThroneDoor + Vector2.up * 2f);
        }

        [MenuItem(Root + "The Hall Of Songs", false, 2623)]
        private static void Songs()
        {
            if (Playing()) Below(Ended(1), PearlMap.Hall + new Vector2(0f, -3f));
        }

        [MenuItem(Root + "Told Scenes/The Boat Has Come", false, 2630)]
        private static void TellArrive() => Tell(SeaTales.Arrive);

        [MenuItem(Root + "Told Scenes/The Storm", false, 2631)]
        private static void TellStorm() => Tell(SeaTales.Storm);

        [MenuItem(Root + "Told Scenes/The Overdue Fleet", false, 2632)]
        private static void TellFleet() => Tell(SeaTales.Fleet);

        [MenuItem(Root + "Told Scenes/Waking At Home", false, 2633)]
        private static void TellWaking() => Tell(SeaTales.Waking);

        [MenuItem(Root + "Told Scenes/Ink", false, 2634)]
        private static void TellInk() => Tell(SeaTales.Ink);

        private static void Tell(string scene)
        {
            if (Playing()) PearlStage.Show(scene, () => { if (!SeaVoyage.Live) SeaArt.Forget(); });
        }

        private static void Evening(string step, int trips)
        {
            if (!Playing()) return;
            var log = To(step);
            log.trips = trips;
            Below(log, trips == 1 ? PearlMap.OldStreet : PearlMap.Landing);
        }

        private static void After(int ending)
        {
            if (Playing()) Below(Ended(ending), PearlMap.Landing);
        }

        private static PearlLog Ended(int ending)
        {
            var log = To("r5_waking");
            (log.trips, log.ending, log.toldDay) = (5, ending, SeaSaveBridge.Day - PearlRules.Week);       // so that the tide is in today
            SeaSaveBridge.Now.Fish.lastLetter = true;
            return log;
        }

        /// <summary>The story as somebody would have it who has come to this step: with the clues, the debts and what was bought back.</summary>
        private static PearlLog To(string step)
        {
            var log = SeaSaveBridge.Now.pearl = new PearlLog { at = step };
            if (step != PearlStory.Listen) log.Find(PearlClue.Receipt);         // Nerissa gives it away at the rocks, before the first evening
            foreach (string act in PearlStory.Steps.TakeWhile(one => one.Id != step).SelectMany(one => one.Do.Concat((one.Each ?? Array.Empty<string[]>()).SelectMany(part => part))))
            {
                var word = act.Split(' ');
                if (word[0] == "clue") log.Find((PearlClue)Enum.Parse(typeof(PearlClue), word[1]));
                if (word[0] == "paid") log.Take((PearlDebt)Enum.Parse(typeof(PearlDebt), word[1]));
                if (word[0] == "hush") log.Take((PearlDebt)int.Parse(word[1]));         // what went in the silence of an evening
                if (word[0] == "back") log.BuyBack((PearlDebt)Enum.Parse(typeof(PearlDebt), word[1]));
            }
            return log;
        }

        private static void Below(PearlLog log, Vector2 at)
        {
            log.inside = true;
            SeaSaveBridge.Now.Land();
            Bag(PearlRules.Shell, 9);
            Clock(16);
            ZoneSceneTeleport.LoadSceneWithSpawn(PearlCity.Scene, at);
        }

        /// <summary>Out on the open sea; whoever is there already stays where they are.</summary>
        private static void Out(Vector2 at)
        {
            if (!SeaVoyage.Live) Sail(11, at);
        }

        private static void Sail(int hour, Vector2 at, int minute = 0)
        {
            if (!Playing()) return;
            var log = SeaSaveBridge.Now;
            log.aboard = true;
            log.Boat = at;
            Bag("FishingRod", 1);
            Bag(FishingBaitUseBridge.BasicBaitId, 10);
            ActiveFarmToolStore.SetEquipped("FishingRod");
            Clock(hour, minute);
            ZoneSceneTeleport.LoadSceneWithSpawn(SeaNow.Scene, SeaBoat.HelmAt);
        }

        /// <summary>So many of them in the bag; false when it has no room for them.</summary>
        private static bool Bag(string id, int count)
        {
            var bag = HeroInventorySystem.Instance;
            string hero = NpcShopHeroBagSellBridge.ResolveActiveHeroId();
            return bag && (bag.CountItem(hero, id) >= count || bag.TryAddItem(hero, id, count));
        }

        private static void Clock(int hour, int minute = 0)
        {
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(hour);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(hour, minute, clock.Day, clock.Month, clock.Year);
        }

        private static bool Playing()
        {
            if (Application.isPlaying) return true;
            Debug.LogWarning("[SEA-7] Press Play and begin a game first.");
            return false;
        }
    }
}
#endif
