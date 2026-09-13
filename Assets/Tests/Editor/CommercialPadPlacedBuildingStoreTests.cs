using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CommercialPadPlacedBuildingStoreTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
            ClearInventoryAndBuildingSingletons();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySystem.ClearInstanceForTests();
            ClearInventoryAndBuildingSingletons();
        }

        [Test]
        public void IsStorableCommercialPadBuilding_IncludesServiceCategory()
        {
            Assert.IsTrue(CommercialPadPlacedBuildingPickRules.IsStorableCommercialPadBuilding("SV003"));
        }

        [Test]
        public void ReturnPlacedToInventory_RestoresItemCount()
        {
            InventorySystem inv = CreateInventory();
            BuildingSystem bs = CreateBuildingSystem();
            GameObject heroHost = new GameObject("HeroInventory_CommercialPadStoreTest");
            HeroInventorySystem heroInv = heroHost.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();

            Vector3 padPos = CityIndoorCommercialZoneLayoutRules.ZoneCenter
                + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            const string buildingId = "SV003";
            inv.AddItem(buildingId, 1);
            Assert.IsTrue(bs.TryPlaceFromInventory(buildingId, padPos));
            Assert.AreEqual(0, inv.GetCount(buildingId));

            string guid = bs.GetPlacedBuildings()[0].instanceGuid;
            Assert.IsTrue(bs.TryReturnPlacedToInventory(guid));
            Assert.AreEqual(1, heroInv.CountItem(HeroProgressionRules.MerchantHeroId, buildingId));
            Assert.AreEqual(0, inv.GetCount(buildingId));
            Assert.AreEqual(0, bs.GetPlacedBuildings().Count);

            Object.DestroyImmediate(heroHost);
        }

        private static InventorySystem CreateInventory()
        {
            GameObject go = new GameObject("InventorySystem_Test");
            InventorySystem inventory = go.AddComponent<InventorySystem>();
            inventory.Initialize();
            return inventory;
        }

        private static BuildingSystem CreateBuildingSystem()
        {
            GameObject go = new GameObject("BuildingSystem_Test");
            return go.AddComponent<BuildingSystem>();
        }

        private static void ClearInventoryAndBuildingSingletons()
        {
            BuildingSystem[] systems = Object.FindObjectsByType<BuildingSystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i] != null)
                {
                    Object.DestroyImmediate(systems[i].gameObject);
                }
            }

            InventorySystem[] inventories = Object.FindObjectsByType<InventorySystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < inventories.Length; i++)
            {
                if (inventories[i] != null)
                {
                    Object.DestroyImmediate(inventories[i].gameObject);
                }
            }

            ResetStaticInstance(typeof(BuildingSystem));
            ResetStaticInstance(typeof(InventorySystem));
        }

        private static void ResetStaticInstance(System.Type type)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
