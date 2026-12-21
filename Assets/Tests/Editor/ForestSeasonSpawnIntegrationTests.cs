using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ForestSeasonSpawnIntegrationTests
    {
        [SetUp]
        public void SetUp()
        {
            WildMushroomWorldState.ClearAll();
            WildMushroomPersistenceBridge.ResetForTests();
            WinterForestWorldState.ClearAll();
            WinterForestPersistenceBridge.ResetForTests();
            PurgeSceneObjects<WildMushroomSpawnCoordinator>();
            PurgeSceneObjects<WinterForestSpawnCoordinator>();
            PurgeSceneObjects<DailyCycleSystem>();
        }

        [TearDown]
        public void TearDown()
        {
            WildMushroomWorldState.ClearAll();
            WildMushroomPersistenceBridge.ResetForTests();
            WinterForestWorldState.ClearAll();
            WinterForestPersistenceBridge.ResetForTests();
            PurgeSceneObjects<WildMushroomSpawnCoordinator>();
            PurgeSceneObjects<WinterForestSpawnCoordinator>();
            PurgeSceneObjects<DailyCycleSystem>();
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ForestLoot_YearBatchesRespectWeatherExpiryAndBudget(bool extreme)
        {
            var cycle = CreateDailyCycle();
            var prop = typeof(DailyCycleSystem).GetProperty("Instance");
            var previous = DailyCycleSystem.Instance;
            prop.SetValue(null, cycle);
            try
            {
                var sky = DailyCycleEnvironmentResolver.ResolveWeatherSystem(cycle);
                cycle.OnDayAdvanced += index => sky.RestoreSavedWeather(!extreme ? WeatherType.Sunny :
                    index < 80 ? WeatherType.HeavyRain : WeatherType.Freezing);
                EnsureCoordinators();
                int batches = 0, gross = 0, rare = 0;
                for (int day = 2; day <= 121; day++)
                {
                    cycle.AdvanceDay();
                    bool wet = day >= 41 && day <= 80;
                    bool cold = day >= 81 && day <= 120;
                    var mushrooms = WildMushroomWorldState.ActiveEntries;
                    var winter = WinterForestWorldState.ActiveEntries;
                    if (!wet) Assert.Zero(mushrooms.Count);
                    if (!cold) Assert.Zero(winter.Count);
                    if (!wet && !cold) continue;
                    int start = wet ? 41 : 81;
                    int born = day - (day - start) % 3;
                    int count = mushrooms.Count + winter.Count;
                    Assert.That(count, Is.InRange(3, 8));
                    foreach (var e in mushrooms) Assert.AreEqual(born, e.spawnedOnDay);
                    foreach (var e in winter) Assert.AreEqual(born, e.spawnedOnDay);
                    if (born != day) continue;
                    batches++;
                    int slot = 0, deer = 0;
                    foreach (var e in mushrooms)
                    {
                        int roll = ForestDayNightSpawnMultiplier.RollSlot(day - 1, slot++, true, sky.CurrentWeather);
                        Assert.AreEqual(WildMushroomSpawnRules.RollMushroomItemId(roll), e.itemId);
                        if (WildMushroomSpawnRules.IsPoisonous(e.itemId))
                        {
                            Assert.IsFalse(WildMushroomWorldState.TryCollect(e.entryId));
                            continue;
                        }
                        if (e.itemId == "SHR004") rare++;
                        gross += Economy.ItemDatabase.GetSuggestedSellPrice(e.itemId);
                    }
                    foreach (var e in winter)
                    {
                        int roll = ForestDayNightSpawnMultiplier.RollSlot(day - 1, slot++, false, sky.CurrentWeather);
                        if (e.spawnKind == WinterForestSpawnKind.Deer) deer++;
                        else Assert.AreEqual(WinterForestSpawnRules.RollSpawnKind(roll), e.spawnKind);
                        if (e.spawnKind == WinterForestSpawnKind.IceFish) rare++;
                        gross += Economy.ItemDatabase.GetSuggestedSellPrice(e.spawnKind == WinterForestSpawnKind.Deer
                            ? WinterForestSpawnRules.DeerMeatId : e.itemId);
                    }
                    if (cold) Assert.GreaterOrEqual(deer, 1);
                }
                Assert.AreEqual(28, batches);
                Assert.Greater(rare, 0);
                Assert.That(gross, Is.InRange(1, 120 * 150));
                Debug.Log($"[ForestYear] extreme={extreme} batches={batches} rare={rare} base={gross}");
            }
            finally { prop.SetValue(null, previous); }
        }

        [Test]
        public void ForestLoot_WeatherOnlyUpgradesCommonSlots()
        {
            int gold = 0, ice = 0, wetBonus = 0, coldBonus = 0;
            for (int day = 0; day < 10000; day++)
            {
                int Roll(bool wet, WeatherType sky) => ForestDayNightSpawnMultiplier.RollSlot(day, 0, wet, sky);
                int a = Roll(true, WeatherType.Sunny), b = Roll(true, WeatherType.HeavyRain);
                int c = Roll(false, WeatherType.Sunny), d = Roll(false, WeatherType.Freezing);
                if (a >= 95) gold++;
                if (c >= 87) ice++;
                if (a != b) { Assert.Less(a, 5); Assert.GreaterOrEqual(b, 95); wetBonus++; }
                if (c != d) { Assert.That(c, Is.InRange(82, 86)); Assert.GreaterOrEqual(d, 87); coldBonus++; }
            }
            Assert.That(gold, Is.InRange(400, 600));
            Assert.That(ice, Is.InRange(1150, 1450));
            Assert.That(wetBonus, Is.InRange(400, 600));
            Assert.That(coldBonus, Is.InRange(400, 600));
        }

        [Test]
        public void ForestLoot_FungicideShopUsesWiredSeasonAndPurchaseGate()
        {
            var cycle = CreateDailyCycle();
            var instance = typeof(DailyCycleSystem).GetProperty("Instance");
            var previous = DailyCycleSystem.Instance;
            instance.SetValue(null, cycle);
            try
            {
                var rows = new System.Collections.Generic.List<Economy.ItemDbEntry>();
                foreach (int day in new[] { 40, 41, 80, 81, 121 })
                {
                    cycle.ApplyLoadedTotalDaysElapsed(day - 1);
                    bool rainy = day >= 41 && day <= 80;
                    Economy.ItemDatabase.CollectNpcMerchantShopInventory(Economy.NpcMerchantShopKind.SeedShop, rows);
                    Assert.AreEqual(rainy, rows.Exists(e => e.id == SeasonalFungusRules.FungicideItemId));
                    Assert.AreEqual(rainy ? 20 : 0, Economy.ItemDatabase.GetNpcBuyPrice("TL002"));
                }
            }
            finally { instance.SetValue(null, previous); }
        }

        [Test]
        public void EnvironmentResolver_FindsSeasonSystem_OnInitializedDailyCycle()
        {
            DailyCycleSystem cycle = CreateDailyCycle();
            cycle.ApplyLoadedTotalDaysElapsed(80);

            SeasonSystem season = DailyCycleEnvironmentResolver.ResolveSeasonSystem(cycle);
            Assert.IsNotNull(season);
            Assert.AreEqual(SeasonType.Winter, season.CurrentSeason);

            Object.DestroyImmediate(cycle.gameObject);
        }

        [Test]
        public void AdvanceDay_FirstWinterSpawnDay_AddsWinterForestEntries()
        {
            DailyCycleSystem cycle = CreateDailyCycle();
            EnsureCoordinators();

            cycle.ApplyLoadedTotalDaysElapsed(79);
            cycle.AdvanceDay();

            Assert.Greater(WinterForestWorldState.ActiveEntries.Count, 0,
                "Winter forest should spawn on winter day 1 (global day 81).");

            Object.DestroyImmediate(cycle.gameObject);
        }

        [Test]
        public void AdvanceDay_FirstRainySpawnDay_AddsWildMushrooms()
        {
            DailyCycleSystem cycle = CreateDailyCycle();
            EnsureCoordinators();

            cycle.ApplyLoadedTotalDaysElapsed(39);
            cycle.AdvanceDay();

            Assert.Greater(WildMushroomWorldState.ActiveEntries.Count, 0,
                "Wild mushrooms should spawn on rainy day 1 (global day 41).");

            Object.DestroyImmediate(cycle.gameObject);
        }

        [Test]
        public void AdvanceDay_WinterNonSpawnDay_DoesNotSpawn()
        {
            DailyCycleSystem cycle = CreateDailyCycle();
            EnsureCoordinators();

            cycle.ApplyLoadedTotalDaysElapsed(80);
            cycle.AdvanceDay();

            Assert.AreEqual(0, WinterForestWorldState.ActiveEntries.Count,
                "Winter spawn schedule is days 1,4,7 — not day 2.");

            Object.DestroyImmediate(cycle.gameObject);
        }

        private static DailyCycleSystem CreateDailyCycle()
        {
            var go = new GameObject("DailyCycle_ForestSpawnTest");
            var cycle = go.AddComponent<DailyCycleSystem>();
            cycle.Initialize();
            return cycle;
        }

        private static void EnsureCoordinators()
        {
            var wildGo = new GameObject(nameof(WildMushroomSpawnCoordinator));
            wildGo.AddComponent<WildMushroomSpawnCoordinator>().RefreshDailyCycleBinding();
            var winterGo = new GameObject(nameof(WinterForestSpawnCoordinator));
            winterGo.AddComponent<WinterForestSpawnCoordinator>().RefreshDailyCycleBinding();
        }

        private static void PurgeSceneObjects<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && found[i].gameObject != null)
                {
                    Object.DestroyImmediate(found[i].gameObject);
                }
            }
        }
    }
}
