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
