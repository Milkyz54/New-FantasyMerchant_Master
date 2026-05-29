using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmPlotPersistenceHardeningTests
    {
        [SetUp]
        public void SetUp()
        {
            FarmPlotPersistenceBridge.ResetForTests();
            DestroyAllRootsWithComponent<DailyCycleSystem>();
            DestroyAllRootsWithComponent<BuildingSystem>();
        }

        [TearDown]
        public void TearDown()
        {
            FarmPlotPersistenceBridge.ResetForTests();
            DestroyAllRootsWithComponent<DailyCycleSystem>();
            DestroyAllRootsWithComponent<FarmPlotWorldInteract>();
            DestroyAllRootsWithComponent<BuildingSystem>();
        }

        [Test]
        public void BuildSnapshot_RoundTripsSeasonalWateringFields()
        {
            FarmPlotWorldInteract plot = CreateBarePlot();
            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = "plot-a",
                state = FarmPlotWorldInteract.PlotState.Growing.ToString(),
                cropId = "TomatoSeed",
                daysGrown = 1,
                totalGrowDays = 3,
                growthProgress = 1.25f,
                consecutiveDryDays = 1,
                isWilted = true,
                wateredForGrowthToday = true,
                lastGrowthDayIndex = 42
            });

            FarmPlotSnapshot snap = plot.BuildSnapshot(1f, 2f);
            Assert.AreEqual(1.25f, snap.growthProgress, 1e-4f);
            Assert.AreEqual(1, snap.consecutiveDryDays);
            Assert.IsTrue(snap.isWilted);
            Assert.IsTrue(snap.wateredForGrowthToday);
            Assert.AreEqual(42, snap.lastGrowthDayIndex);
            Assert.AreEqual("TomatoSeed", snap.cropId);

            Object.DestroyImmediate(plot.gameObject);
        }

        [Test]
        public void RestoreFromSnapshot_HarvestedEmpty_DoesNotRestoreCrop()
        {
            FarmPlotWorldInteract plot = CreateBarePlot();
            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = "plot-b",
                state = FarmPlotWorldInteract.PlotState.Empty.ToString(),
                cropId = string.Empty,
                daysGrown = 0,
                totalGrowDays = 1
            });

            FarmPlotSnapshot snap = plot.BuildSnapshot(0f, 0f);
            Assert.AreEqual(FarmPlotWorldInteract.PlotState.Empty.ToString(), snap.state);
            Assert.AreEqual(string.Empty, snap.cropId);

            Object.DestroyImmediate(plot.gameObject);
        }

        [Test]
        public void AppendMissingPlotSnapshots_RestoresPlotWhenVisualCaptureMissed()
        {
            var list = new List<FarmPlotSnapshot>();
            var captured = new HashSet<string>(System.StringComparer.Ordinal);
            FarmPlotPersistenceBridge.RegisterPlotSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = "lost-plot",
                state = FarmPlotWorldInteract.PlotState.Growing.ToString(),
                cropId = "TomatoSeed",
                daysGrown = 1,
                totalGrowDays = 3,
                growthProgress = 1f,
                wateredForGrowthToday = true
            });

            var placements = new[]
            {
                new FarmPlotPlacementRef { instanceGuid = "lost-plot", worldX = 5f, worldY = 6f }
            };

            FarmPlotPersistenceBridge.AppendMissingPlotSnapshots(list, captured, placements);

            Assert.AreEqual(1, list.Count);
            Assert.AreEqual("lost-plot", list[0].instanceGuid);
            Assert.AreEqual(5f, list[0].worldX, 1e-4f);
            Assert.AreEqual("TomatoSeed", list[0].cropId);
        }

        [Test]
        public void GrowthTick_AppliesOncePerDayIndex()
        {
            var dailyGo = new GameObject("DailyCycle_FarmPlotPersist");
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            daily.Initialize();
            daily.ApplyLoadedTotalDaysElapsed(9);

            FarmPlotWorldInteract plot = CreateBarePlot();
            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = "plot-c",
                state = FarmPlotWorldInteract.PlotState.Growing.ToString(),
                cropId = "TomatoSeed",
                daysGrown = 0,
                totalGrowDays = 5,
                growthProgress = 0f,
                wateredForGrowthToday = true,
                lastGrowthDayIndex = 9
            });

            InjectPrivateField(plot, "dailyCycle", daily);

            int before = GetPrivateField<int>(plot, "elapsedGrowthDays");
            InvokeHandleDayAdvancedSeasonal(plot, 10);
            int afterFirst = GetPrivateField<int>(plot, "elapsedGrowthDays");
            InvokeHandleDayAdvancedSeasonal(plot, 10);
            int afterSecond = GetPrivateField<int>(plot, "elapsedGrowthDays");

            Assert.Greater(afterFirst, before);
            Assert.AreEqual(afterFirst, afterSecond);

            Object.DestroyImmediate(plot.gameObject);
            Object.DestroyImmediate(dailyGo);
        }

        [Test]
        public void SaveSystem_CaptureAndApply_RoundTripsSeasonalFarmPlotFields()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var invGo = new GameObject("inventory");
            var animalGo = new GameObject("animalFarm");
            var buildingGo = new GameObject("building");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.Initialize();
            ledger.RecordIncome("test", 100);
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });
            SetField(hero, "heroId", "HERO_A");
            roster.Initialize();

            playerGo.AddComponent<PlayerStats>().SetPlayerHeroId("HERO_A");
            var inventory = invGo.AddComponent<InventorySystem>();
            inventory.Initialize();
            animalGo.AddComponent<AnimalFarmSystem>();
            var building = buildingGo.AddComponent<BuildingSystem>();
            var save = saveGo.AddComponent<SaveSystem>();
            save.Initialize(ledger, roster, playerGo.GetComponent<PlayerStats>());

            FarmPlotWorldInteract plot = CreateBarePlot();
            string guid = "fp-save-roundtrip-test";
            plot.Configure(guid);
            var placed = new List<BuildingSystem.PlacedBuilding>
            {
                new BuildingSystem.PlacedBuilding
                {
                    instanceGuid = guid,
                    buildingId = FarmPlotWorldInteract.FarmPlotBuildingId,
                    worldX = 0f,
                    worldY = 0f
                }
            };
            SetField(building, "placed", placed);
            CropCatalog.EnsureLoaded();
            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = guid,
                state = FarmPlotWorldInteract.PlotState.Growing.ToString(),
                cropId = "TomatoSeed",
                daysGrown = 1,
                totalGrowDays = 4,
                growthProgress = 1.5f,
                consecutiveDryDays = 2,
                isWilted = true,
                wateredForGrowthToday = true,
                lastGrowthDayIndex = 15
            });

            GameSaveFile captured = save.CaptureCurrentState();
            Assert.AreEqual(1.5f, captured.farmPlots[0].growthProgress, 1e-4f);
            Assert.AreEqual(2, captured.farmPlots[0].consecutiveDryDays);
            Assert.IsTrue(captured.farmPlots[0].isWilted);
            Assert.IsTrue(captured.farmPlots[0].wateredForGrowthToday);
            Assert.AreEqual(15, captured.farmPlots[0].lastGrowthDayIndex);

            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = guid,
                state = FarmPlotWorldInteract.PlotState.Empty.ToString(),
                cropId = string.Empty,
                daysGrown = 0,
                totalGrowDays = 1
            });

            save.ApplySaveFile(captured);
            FarmPlotWorldInteract restored = Object.FindFirstObjectByType<FarmPlotWorldInteract>();
            FarmPlotSnapshot after = restored.BuildSnapshot(0f, 0f);
            Assert.AreEqual("Growing", after.state);
            Assert.AreEqual(1.5f, after.growthProgress, 1e-4f);
            Assert.AreEqual(2, after.consecutiveDryDays);
            Assert.IsTrue(after.isWilted);
            Assert.IsTrue(after.wateredForGrowthToday);
            Assert.AreEqual(15, after.lastGrowthDayIndex);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(animalGo);
            Object.DestroyImmediate(buildingGo);
            Object.DestroyImmediate(saveGo);
        }

        private static FarmPlotWorldInteract CreateBarePlot()
        {
            var go = new GameObject("FarmPlot_Test");
            go.AddComponent<BoxCollider2D>();
            return go.AddComponent<FarmPlotWorldInteract>();
        }

        private static void InvokeHandleDayAdvancedSeasonal(FarmPlotWorldInteract plot, int dayIndex)
        {
            MethodInfo method = typeof(FarmPlotWorldInteract).GetMethod(
                "HandleDayAdvancedSeasonal",
                BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(plot, new object[] { dayIndex });
        }

        private static T GetPrivateField<T>(object target, string fieldName)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            return (T)field.GetValue(target);
        }

        private static void InjectPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private static void DestroyAllRootsWithComponent<T>() where T : Component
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
