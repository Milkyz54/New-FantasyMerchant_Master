using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FungusSaveRoundTripTests
    {
        [SetUp]
        public void SetUp()
        {
            PlayerPrefs.DeleteKey("FantasyMerchant.SaveFile");
            DestroyAllRootsWithComponent<FarmPlotWorldInteract>();
            DestroyAllRootsWithComponent<BuildingSystem>();
            DestroyAllRootsWithComponent<InventorySystem>();
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
            ResetStaticSingletonProperty(typeof(BuildingSystem), "Instance");
            WateringCanChargeRuntime.RefillToMax();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey("FantasyMerchant.SaveFile");
            DestroyAllRootsWithComponent<FarmPlotWorldInteract>();
            DestroyAllRootsWithComponent<BuildingSystem>();
            DestroyAllRootsWithComponent<InventorySystem>();
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
            ResetStaticSingletonProperty(typeof(BuildingSystem), "Instance");
            WateringCanChargeRuntime.RefillToMax();
        }

        [Test]
        public void FungusSnapshot_BuildAndRestore_PreservesSeverity()
        {
            FarmPlotWorldInteract plot = CreatePlacedFarmPlot(out string guid);
            CropCatalog.EnsureLoaded();

            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = guid,
                state = FarmPlotWorldInteract.PlotState.Growing.ToString(),
                cropId = "TomatoSeed",
                daysGrown = 1,
                totalGrowDays = 2,
                worldX = 0f,
                worldY = 0f,
                fungusSeverity = "Spreading",
                fungusDaysSinceInfection = 3
            });

            Assert.AreEqual(FungusSeverity.Spreading, plot.CurrentFungusSeverity);
            Assert.IsTrue(plot.HasActiveFungus);
        }

        [Test]
        public void FungusSnapshot_BuildSnapshot_WritesFungusFields()
        {
            FarmPlotWorldInteract plot = CreatePlacedFarmPlot(out string guid);
            CropCatalog.EnsureLoaded();

            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = guid,
                state = FarmPlotWorldInteract.PlotState.Growing.ToString(),
                cropId = "TomatoSeed",
                daysGrown = 1,
                totalGrowDays = 2,
                worldX = 0f,
                worldY = 0f,
                fungusSeverity = "Initial",
                fungusDaysSinceInfection = 1
            });

            FarmPlotSnapshot snapshot = plot.BuildSnapshot(0f, 0f);
            Assert.AreEqual("Initial", snapshot.fungusSeverity);
            Assert.AreEqual(1, snapshot.fungusDaysSinceInfection);
        }

        [Test]
        public void FungusSnapshot_EmptySeverity_RestoresAsNone()
        {
            FarmPlotWorldInteract plot = CreatePlacedFarmPlot(out string guid);
            CropCatalog.EnsureLoaded();

            plot.RestoreFromSnapshot(new FarmPlotSnapshot
            {
                instanceGuid = guid,
                state = FarmPlotWorldInteract.PlotState.Growing.ToString(),
                cropId = "TomatoSeed",
                daysGrown = 1,
                totalGrowDays = 2,
                worldX = 0f,
                worldY = 0f,
                fungusSeverity = string.Empty,
                fungusDaysSinceInfection = 0
            });

            Assert.IsFalse(plot.HasActiveFungus);
            Assert.AreEqual(FungusSeverity.None, plot.CurrentFungusSeverity);
        }

        private static FarmPlotWorldInteract CreatePlacedFarmPlot(out string instanceGuid)
        {
            var invGo = new GameObject("inventory");
            var buildingGo = new GameObject("building");

            var inventory = invGo.AddComponent<InventorySystem>();
            var building = buildingGo.AddComponent<BuildingSystem>();
            inventory.Initialize();

            inventory.AddItem(FarmPlotWorldInteract.FarmPlotBuildingId, 1);
            Assert.IsTrue(building.TryPlaceFromInventory(FarmPlotWorldInteract.FarmPlotBuildingId, Vector3.zero));

            instanceGuid = building.GetPlacedBuildings()[0].instanceGuid;
            FarmPlotWorldInteract plot = Object.FindFirstObjectByType<FarmPlotWorldInteract>();
            Assert.IsNotNull(plot);
            return plot;
        }

        private static void DestroyAllRootsWithComponent<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                T c = found[i];
                if (c != null && c.gameObject != null)
                {
                    Object.DestroyImmediate(c.gameObject);
                }
            }
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
