#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// One walk through the rooms and zones of the build: the hero, the purse, the bag, the furniture, the calendar and the sky are the same in each of
    /// them, the clock runs, a save made there would name that place, and heroes may change places everywhere but in the dungeon. The towns beyond the
    /// lake need a story to be reached; TownLinksPlayModeTests and PawprintPlayModeTests go there.
    /// </summary>
    public sealed class EverySceneLinksPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private const string First = "HR000", Second = "HR001", Fruit = "Apple", Bench = "MER_01";
        private static readonly string[] Towns = { "OpenSea", "Pearlmere", "Plumhollow", "PawprintHarbor" };
        private readonly PearlmerePlayModeTests host = new();
        private Dictionary<string, int> stored;
        private FurnitureItem[] placed;
        private Dictionary<string, string> belongings;

        private object Call(string name, params object[] with) => typeof(PearlmerePlayModeTests).GetMethod(name, Any).Invoke(host, with);

        private static string[] Places => UnityEditor.EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path))
            .Where(name => !Towns.Contains(name) && name != "Main").ToArray();

        private static int Minutes
        {
            get
            {
                var clock = Object.FindFirstObjectByType<GameClock>();
                return clock ? clock.Hour * 60 + clock.Minute : -1;
            }
        }

        private static (int Gold, int Fruits, int Benches, string Room, int Day, WeatherType Sky, string Hero) Now => (
            Object.FindFirstObjectByType<LedgerSystem>().Gold, HeroInventorySystem.Instance.CountItem(First, Fruit), HouseDecorationSystem.Instance.GetVirtualCount(Bench),
            string.Join(" | ", HouseDecorationSystem.Instance.GetPlacedItems().Select(one => $"{one.itemId} {one.posX} {one.posY} {one.rotation}")),
            DailyCycleSystem.Instance.TotalDaysElapsed, Object.FindFirstObjectByType<WeatherSystem>().CurrentWeather, HeroUnlockStateSystem.Instance.ActiveHeroId);

        private static IEnumerator Go(string scene, Vector2 at)
        {
            float until = Time.realtimeSinceStartup + 40f;
            ZoneSceneTeleport.LoadSceneWithSpawn(scene, at);
            while (!(SceneManager.GetActiveScene().name == scene && !SceneCurtain.Covers && PlayerStats.Instance) && Time.realtimeSinceStartup < until) yield return null;
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name, "never arrived");
            Assert.IsTrue(PlayerStats.Instance, scene + ": nobody is there");
            yield return new WaitForSecondsRealtime(.5f);
        }

        [UnityTearDown]
        public IEnumerator Home()
        {
            HeroSwapCooldownBridge.ClearCooldown();
            if (HeroUnlockStateSystem.Instance) HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(new[] { First }, First);
            if (stored != null)
            {
                HouseDecorationSystem.Instance.ReplaceVirtualInventoryFromSave(stored);
                HouseDecorationSystem.Instance.ReplacePlacementsFromSave(placed);
            }
            if (SceneManager.GetActiveScene().name != "Main") yield return Go("Main", Vector2.zero);
            yield return Call("Leave");
        }

        private IEnumerator Begin()
        {
            yield return Call("Begin", WeatherType.Rainy, 10);
            Time.captureDeltaTime = 0f;
            stored = HouseDecorationSystem.Instance.CopyVirtualInventory();
            placed = HouseDecorationSystem.Instance.GetPlacedItems().ToArray();
            HouseDecorationSystem.Instance.ReplaceVirtualInventoryFromSave(new Dictionary<string, int> { [Bench] = 2 });
            HouseDecorationSystem.Instance.ReplacePlacementsFromSave(new[] { new FurnitureItem { instanceGuid = "links-test", itemId = Bench, posX = 1.5f, posY = 2f, rotation = 90 } });
            HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(new[] { First, Second }, First);
            HeroInventorySystem.Instance.ClearAllBags();
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(First, Fruit, 3));
            Settle();
            // Give existing animals and buildings one survey before comparing scenes.
            yield return new WaitForSecondsRealtime(.6f);
            belongings["trophyProgress"] = Belongings()["trophyProgress"];
        }

        /// <summary>One of everything that stands, grows or lives somewhere, put there the way a saved game puts it there.</summary>
        private void Settle()
        {
            int day = DailyCycleSystem.Instance.TotalDaysElapsed;
            Vector2 cell = WorldFarmTileRules.CentreOf(WorldFarmTileRules.CellOf(new Vector2(12f, -6f)));
            GameSaveFile file = Object.FindFirstObjectByType<SaveSystem>().CaptureCurrentState();
            file.placedBuildings = new[]
            {
                new PlacedBuildingSnapshot { instanceGuid = "links-test", buildingId = AnimalFarmSystem.LivestockPenBuildingId, worldX = 16f, worldY = -9f, placementSceneName = "Main" },
                new PlacedBuildingSnapshot { instanceGuid = "links-field", buildingId = FarmPlotWorldInteract.FarmPlotBuildingId, worldX = -9f, worldY = -9f, placementSceneName = "Main" },
                new PlacedBuildingSnapshot { instanceGuid = "links-home", buildingId = "RS001", worldX = 4f, worldY = 4f, placementSceneName = "CityIndoor", isDamaged = true, cumulativeInvestGold = 900 }
            };
            file.animalFarmPens = new[]
            {
                new AnimalFarmPenSnapshot
                {
                    instanceGuid = "links-test", buildingId = AnimalFarmSystem.LivestockPenBuildingId,
                    slots = new[] { new AnimalFarmSlotSnapshot { animalDefId = "AN002", phase = (int)AnimalFarmSlotPhase.Producing, productionDaysAccumulated = 1, lastFedDayIndex = day, affection = 40 } }
                }
            };
            file.farmPlots = new[]
            {
                new FarmPlotSnapshot { instanceGuid = "links-field", state = "Growing", cropId = "Tomato", daysGrown = 1, totalGrowDays = 4, worldX = -9f, worldY = -9f, growthProgress = 1f, lastGrowthDayIndex = day }
            };
            file.worldFarmTiles = new[]
            {
                new WorldFarmTileSnapshot
                {
                    worldX = cell.x, worldY = cell.y, state = "Growing", plantedSeedItemId = "TomatoSeed", plantedCropId = "Tomato", harvestItemId = "Tomato", harvestYieldCount = 3,
                    requiredGrowthDays = 4, elapsedGrowthDays = 1, plotGrowthProgress = 1f, lastGrowthDayIndex = day
                }
            };
            file.farmDecorations = new[] { new FarmDecorationPlacedEntry { instanceGuid = "links-lamp", itemId = "FarmDecoLt01", cellX = 3, cellY = -2, rotation = 90 } };
            file.farmDecorationTabInventory = new[] { new InventoryItemSnapshot { itemId = "FarmDecoWp01", quantity = 2 } };
            file.inventoryItems = new[] { new InventoryItemSnapshot { itemId = "Wood", quantity = 12 } };
            (file.hasCityBuildingState, file.cityBuildingStates) = (true, new[] { new CityBuildingStateSnapshot { buildingId = "WATCH_TOWER", tier = 2, isDamaged = true } });
            file.wateringCanCharge = 3;
            Object.FindFirstObjectByType<SaveSystem>().ApplySaveFile(file);
            GameSaveFile held = Object.FindFirstObjectByType<SaveSystem>().CaptureCurrentState();
            Assert.AreEqual((3, 1, 1, 1, 1, 1, 1, 1, 3), (held.placedBuildings.Length, held.animalFarmPens.Length, held.farmPlots.Length, held.worldFarmTiles.Length, held.farmDecorations.Length,
                held.farmDecorationTabInventory.Length, held.inventoryItems.Length, held.cityBuildingStates.Length, held.wateringCanCharge), "nothing to compare");
            belongings = Belongings();
        }

        // Where the hero stands, the clock of a raid, and the books of the two stories: those belong to the save itself, not to a scene, and a visit to the lake turns a page.
        private static readonly string[] Moving = { "savedAtUnixSeconds", "playerSceneName", "playerWorldX", "playerWorldY", "playerInsideProceduralHouse", "playerMainReturnX", "playerMainReturnY", "raidTimeRemaining",
            "forgottenDebt", "longBlue" };

        /// <summary>Every part of a save made at this moment, by name. Each is taken from the system that owns it, and several of those look after one scene only.</summary>
        private static Dictionary<string, string> Belongings()
        {
            GameSaveFile file = Object.FindFirstObjectByType<SaveSystem>().CaptureCurrentState();
            return typeof(GameSaveFile).GetFields(BindingFlags.Instance | BindingFlags.Public).Where(part => !Moving.Contains(part.Name)).ToDictionary(part => part.Name, part =>
            {
                var only = new GameSaveFile();
                part.SetValue(only, part.GetValue(file));
                return JsonUtility.ToJson(only);
            });
        }

        private void HoldsEveryBelonging(string place)
        {
            var now = Belongings();
            // Three visits are themselves objectives. Only those flags may advance.
            var before = JsonUtility.FromJson<GameSaveFile>(belongings["trophyProgress"]).trophyProgress;
            var after = JsonUtility.FromJson<GameSaveFile>(now["trophyProgress"]).trophyProgress;
            int visit = place switch { "Dungeon" => 25, "OpenSea" => 49, "PawprintHarbor" => 58, _ => 0 };
            if (visit != 0)
            {
                Assert.That(after.counts[visit], Is.InRange(before.counts[visit], 1L));
                before.counts[visit] = after.counts[visit];
                if (visit == 25 && after.dungeon) before.dungeon = true;
                Assert.AreEqual(JsonUtility.ToJson(before), JsonUtility.ToJson(after), place);
                belongings["trophyProgress"] = now["trophyProgress"];
            }
            string[] other = belongings.Where(one => now[one.Key] != one.Value).Select(one => one.Key).ToArray();
            foreach (string part in other)
            {
                int at = Enumerable.Range(0, Math.Min(now[part].Length, belongings[part].Length)).FirstOrDefault(i => now[part][i] != belongings[part][i]);
                string Near(string all) => all.Substring(Math.Max(0, at - 80), Math.Min(260, all.Length - Math.Max(0, at - 80)));
                Debug.Log($"SCENE {place}: {part} was ..{Near(belongings[part])}.. and is ..{Near(now[part])}..");
            }
            CollectionAssert.IsEmpty(other, place + ": a save made here holds something else");
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator EveryRoomAndZone_KnowsTheSameHeroPurseBagHouseDayAndSky()
        {
            yield return Begin();
            var was = Now;
            yield return Look("Main", was);
            foreach (string place in Places)
            {
                if (place == "Barn") BarnNavContext.SetEntering("links-test", Vector3.zero);
                yield return Go(place, Vector2.zero);
                yield return Look(place, was);
            }
        }

        private IEnumerator Look(string place, (int Gold, int Fruits, int Benches, string Room, int Day, WeatherType Sky, string Hero) was)
        {
            Assert.AreEqual(was, Now, place);
            int then = Minutes;
            float until = Time.realtimeSinceStartup + 6f;
            while (Minutes == then && Time.realtimeSinceStartup < until) yield return null;
            bool runs = Minutes != then;
            PlayerPositionSaveBridge.CaptureAndSave();
            Assert.IsTrue(PlayerPositionSaveBridge.TryLoad(out string named, out _, out _, out _));
            Assert.AreEqual(place, named, "a save made here opens somewhere else");
            HeroSwapCooldownBridge.ClearCooldown();
            HeroSwapResult swap = HeroSwapSystem.TrySwap(Second);
            if (place == "Dungeon") Assert.That(swap.reason, Is.EqualTo(HeroSwapFailReason.InDungeon).Or.EqualTo(HeroSwapFailReason.InCombat), "nobody changes places down there, least of all with monsters near");
            else Assert.AreEqual(HeroSwapFailReason.None, swap.reason, place);
            if (swap.success) Assert.AreEqual(was.Room, Now.Room, "another hero finds another house");
            HeroUnlockStateSystem.Instance.SetActiveHero(First);
            bool outdoor = WeatherOutdoorScopeRules.IsOutdoor(place, false);
            Debug.Log($"SCENE {place}: gold {was.Gold}, bag {was.Fruits}, furniture {was.Benches}, day {was.Day + 1}, clock {(runs ? "runs" : "stands")}, sky {was.Sky} {(outdoor ? "felt outdoors" : "stays outside")}, swap {swap.reason}, saved as {named}");
            Assert.IsTrue(runs, place + ": the clock stands still");
            HoldsEveryBelonging(place);
        }

        /// <summary>The boat asks for its fare; the harbor behind the fog is entered with a ticket that was won before.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator TheSeaAndTheHarborOfTheCats_KnowTheSameHeroPurseBagHouseDayAndSky()
        {
            yield return Begin();
            yield return (IEnumerator)typeof(LongBlueVoyagePlayModeTests).GetMethod("AtSea", Any).Invoke(null, null);
            foreach (string fare in new[] { "gold", "operatingExpenseToday" }) belongings[fare] = Belongings()[fare];
            yield return Look("OpenSea", Now);
            var was = Now;
            yield return Go("LakeZone", Vector2.zero);
            var log = Sea.SeaSaveBridge.Now.Paw;
            (log.unlocked, log.chapter, log.crossingsDone, log.firstRideUsed, log.inside, log.crossing, log.day) = (true, 1, 1, true, true, CrossingState.AtHarbor, Sea.SeaSaveBridge.Day);
            log.Set(PawSeen.Arrived);
            yield return (IEnumerator)typeof(PawprintPlayModeTests).GetMethod("ToTown", Any).Invoke(null, null);
            yield return Look("PawprintHarbor", was);
        }

        [UnityTest, Timeout(1200000)]
        public IEnumerator RepeatedTravel_MemoryAfterWarmup()
        {
            yield return Begin();
            string[] route = { "LakeZone", "Main", "ForestZone", "CityIndoor" };
            long baseline = 0, managed = 0;
            for (int lap = 1; lap <= 12; lap++)
            {
                foreach (string scene in route) yield return Go(scene, Vector2.zero);
                yield return Resources.UnloadUnusedAssets();
                yield return null;
                long heap = GC.GetTotalMemory(true);
                long bytes = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
                Debug.Log($"TRAVEL_MEMORY lap={lap} allocated={bytes} managed={heap}");
                Assert.Greater(bytes, 0);
                if (lap == 3) { baseline = bytes; managed = heap; }
                // Editor noise allowance, measured in the same scene after three warm-up laps.
                if (lap > 3)
                {
                    Assert.Less(bytes - baseline, 32L * 1024 * 1024, "allocated growth at lap " + lap);
                    Assert.Less(heap - managed, 8L * 1024 * 1024, "managed growth at lap " + lap);
                }
            }
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator ComingAndGoingManyTimes_LosesAndDoublesNothing()
        {
            yield return Begin();
            var was = Now;
            Dictionary<string, int> hosts = null;
            for (int i = 0; i < 12; i++)
            {
                yield return Go(new[] { "LakeZone", "Main", "ForestZone", "CityIndoor" }[i % 4], Vector2.zero);
                Assert.AreEqual(was, Now, "trip " + (i + 1));
                HoldsEveryBelonging("trip " + (i + 1));
                var now = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(one => !one.parent && one.gameObject.scene.name == "DontDestroyOnLoad")
                    .GroupBy(one => one.name).ToDictionary(one => one.Key, one => one.Count());
                if (i == 3) hosts = now;
                if (i > 3) Debug.Log($"SCENE trip {i + 1}: {now.Values.Sum()} lasting, more than after four trips: " + string.Join(", ", now.Where(one => one.Value > hosts.GetValueOrDefault(one.Key)).Select(one => one.Key + " " + one.Value)));
                // A first visit may bring one host of a kind. Two or more of one kind are what piles up. Two boxes do so each time the hero comes home, until the
                // game is closed: "Systems", empty by then, and "CityDefenseSystem", which keeps nothing, runs nothing and is asked one at a time.
                if (i > 3) foreach (var one in now.Where(one => one.Key is not ("Systems" or "CityDefenseSystem")))
                    Assert.LessOrEqual(one.Value, Math.Max(1, hosts.GetValueOrDefault(one.Key)), "every trip leaves another " + one.Key);
                foreach (Type one in new[] { typeof(LedgerSystem), typeof(CityFinanceSystem), typeof(CityBuildingSystem), typeof(InventorySystem), typeof(HeroInventorySystem), typeof(HouseDecorationSystem), typeof(GameClock),
                    typeof(TimeSystem), typeof(DailyCycleSystem), typeof(SaveSystem), typeof(GameBootstrapper), typeof(Combat.BossRaid.BossRaidManager), typeof(UI.UIManager) })
                    Assert.LessOrEqual(Object.FindObjectsByType(one, FindObjectsInactive.Include, FindObjectsSortMode.None).Length, 1, "two of them work at once: " + one.Name + ", trip " + (i + 1));
                // The start of the game makes a season and a sky of its own beside those of the day. They stay at the first day; whoever asks has to ask the day's.
                var days = DailyCycleSystem.Instance;
                Assert.AreEqual(DailyCycleEnvironmentResolver.ResolveWeatherSystem(days), Object.FindFirstObjectByType<WeatherSystem>(), "the rumors hear of the first day's sky");
                Assert.AreEqual(DailyCycleEnvironmentResolver.ResolveSeasonSystem(days), Object.FindFirstObjectByType<SeasonSystem>(), "the fair barters as on the first day");
            }
            Debug.Log($"SCENE twelve trips: {was}, {hosts.Values.Sum()} lasting hosts");
        }
    }
}
#endif
