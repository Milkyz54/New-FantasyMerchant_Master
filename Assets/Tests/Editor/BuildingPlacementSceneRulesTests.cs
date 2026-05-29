using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BuildingPlacementSceneRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            ClearPlacementTestSingletons();
        }

        [TearDown]
        public void TearDown()
        {
            ClearPlacementTestSingletons();
        }

        [Test]
        public void IsPlacementAllowed_FarmPlot_MainOnly()
        {
            Assert.IsTrue(BuildingPlacementSceneRules.IsPlacementAllowed(
                CityNavContext.MainSceneName, FarmPlotWorldInteract.FarmPlotBuildingId));
            Assert.IsFalse(BuildingPlacementSceneRules.IsPlacementAllowed(
                CityNavContext.CityIndoorSceneName, FarmPlotWorldInteract.FarmPlotBuildingId));
        }

        [Test]
        public void IsPlacementAllowed_LivestockPen_MainOnly()
        {
            Assert.IsTrue(BuildingPlacementSceneRules.IsPlacementAllowed(
                CityNavContext.MainSceneName, AnimalFarmSystem.LivestockPenBuildingId));
            Assert.IsFalse(BuildingPlacementSceneRules.IsPlacementAllowed(
                CityNavContext.CityIndoorSceneName, AnimalFarmSystem.LivestockPenBuildingId));
        }

        [Test]
        public void IsPlacementAllowed_CommercialBuilding_CityIndoorOnly()
        {
            Assert.IsFalse(BuildingPlacementSceneRules.IsPlacementAllowed(
                CityNavContext.MainSceneName, "EC003"));
            Assert.IsTrue(BuildingPlacementSceneRules.IsPlacementAllowed(
                CityNavContext.CityIndoorSceneName, "EC003"));
        }

        [Test]
        public void IsPlacementAllowed_ShopInterior_False()
        {
            Assert.IsFalse(BuildingPlacementSceneRules.IsPlacementAllowed("ShopInterior_Seed", "EC003"));
            Assert.IsFalse(BuildingPlacementSceneRules.IsPlacementAllowed("ForestZone", FarmPlotWorldInteract.FarmPlotBuildingId));
        }

        [Test]
        public void TryPlace_FP001_And_AF001_Succeed_InEditModeHarness()
        {
            BuildingDataCatalog.EnsureLoaded();

            var invGo = new GameObject("inventory");
            var buildingGo = new GameObject("building");
            var inventory = invGo.AddComponent<InventorySystem>();
            var building = buildingGo.AddComponent<BuildingSystem>();
            inventory.Initialize();

            inventory.AddItem(FarmPlotWorldInteract.FarmPlotBuildingId, 1);
            Assert.IsTrue(building.TryPlaceFromInventory(FarmPlotWorldInteract.FarmPlotBuildingId, Vector3.zero));
            Assert.AreEqual(1, building.GetPlacedBuildings().Count);

            inventory.AddItem(AnimalFarmSystem.LivestockPenBuildingId, 1);
            Assert.IsTrue(building.TryPlaceFromInventory(AnimalFarmSystem.LivestockPenBuildingId, new Vector3(2f, 0f, 0f)));
            Assert.AreEqual(2, building.GetPlacedBuildings().Count);

            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(buildingGo);
        }

        private static void ClearPlacementTestSingletons()
        {
            ResetStaticInstance(typeof(BuildingSystem));
            ResetStaticInstance(typeof(InventorySystem));
            ResetStaticInstance(typeof(LedgerSystem));
            ResetStaticInstance(typeof(AnimalFarmSystem));

            DestroyAll<BuildingSystem>();
            DestroyAll<InventorySystem>();
            DestroyAll<AnimalFarmSystem>();
        }

        private static void ResetStaticInstance(System.Type type)
        {
            PropertyInfo inst = type.GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, null);
        }

        private static void DestroyAll<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null)
                {
                    Object.DestroyImmediate(found[i].gameObject);
                }
            }
        }
    }
}
