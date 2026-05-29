using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilitiesU5Tests
    {
        [SetUp]
        public void SetUp()
        {
            DestroyPlacedMarkers();
            ClearInventorySingletons();
            UtilityBlueprintRegistry.ResetForTests();
            UtilityPlacedBuildingSaveBridge.ClearForTests();
            UtilityPlacedBuildingRestoreBridge.SuppressRestoreForTests = true;
            UtilitiesManager.GetOrCreateForTests();
        }

        [TearDown]
        public void TearDown()
        {
            UtilityPlacedBuildingSaveBridge.ClearForTests();
            UtilityPlacedBuildingRestoreBridge.SuppressRestoreForTests = false;
            ClearInventorySingletons();
            HeroInventorySystem.ClearInstanceForTests();
            DestroyPlacedMarkers();
            if (UtilitiesManager.Instance != null)
            {
                Object.DestroyImmediate(UtilitiesManager.Instance.gameObject);
            }
        }

        [Test]
        public void U5_Save_CapturesBuiltRegistryAndMarker()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT001");
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            Assert.IsTrue(manager.TryBuildUtilityStructure("UT001", null));
            manager.Electricity.SetTierForTesting(2);
            UtilityBuildingPlacementVisualBridge.SpawnPlacedMarker("UT001", new Vector3(12f, 8f, 0f));

            UtilityPlacedBuildingSaveBridge.CaptureAndSave();
            UtilityBlueprintRegistry.ResetForTests();
            manager.Electricity.SetTierForTesting(0);
            DestroyPlacedMarkers();

            Assert.IsTrue(UtilityPlacedBuildingSaveBridge.TryLoad(out UtilityPlacedBuildingSaveBridge.SaveRootV1 root));
            Assert.IsTrue(System.Array.Exists(root.builtBlueprints, c => c == "UT001"));
            Assert.AreEqual(1, root.markers.Length);
            Assert.AreEqual("UT001", root.markers[0].buildingCode);
            UtilityPlacedBuildingSaveBridge.TierSnapshot ut001Tier = System.Array.Find(
                root.serviceTiers,
                entry => entry != null && entry.buildingCode == "UT001");
            Assert.IsNotNull(ut001Tier);
            Assert.AreEqual(2, ut001Tier.tier);
        }

        [Test]
        public void U5_Save_RestoreSnapshot_RebuildsRegistryAndTier()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT002");
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.TryBuildUtilityStructure("UT002", null);
            manager.Sanitation.SetTierForTesting(1);
            UtilityPlacedBuildingSaveBridge.CaptureAndSave();

            UtilityBlueprintRegistry.ResetForTests();
            manager.Sanitation.SetTierForTesting(0);

            Assert.IsTrue(UtilityPlacedBuildingSaveBridge.TryLoad(out UtilityPlacedBuildingSaveBridge.SaveRootV1 root));
            UtilityBlueprintRegistry.RestoreSnapshot(root.unlockedBlueprints, root.builtBlueprints);
            for (int i = 0; i < root.serviceTiers.Length; i++)
            {
                UtilityPlacedBuildingSaveBridge.TierSnapshot entry = root.serviceTiers[i];
                if (entry == null || entry.tier < 1)
                {
                    continue;
                }

                UtilityService service = manager.GetServiceByBuildingCode(entry.buildingCode);
                service?.SetTierForTesting(entry.tier);
            }

            Assert.IsTrue(UtilityBlueprintRegistry.IsBuilt("UT002"));
            Assert.AreEqual(1, manager.Sanitation.Tier);
        }

        [Test]
        public void U5_PlacedPanelBody_OmitsLongBlueprintCatalogWhenBuilt()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT001");
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.TryBuildUtilityStructure("UT001", null);
            string body = UtilityPlacedBuildingPanelBodyBridge.Format(manager.Electricity, "UT001");
            Assert.IsFalse(body.Contains("What: Main city power"));
            Assert.IsTrue(body.Contains("Tier 1"));
        }

        [Test]
        public void U5_StoreToBag_RemovesMarkerFromNextPersistCapture()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT001");
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.TryBuildUtilityStructure("UT001", null);
            UtilityBuildingPlacementVisualBridge.SpawnPlacedMarker("UT001", new Vector3(5f, 6f, 0f));
            UtilityPlacedBuildingSaveBridge.CaptureAndSave();

            GameObject marker = GameObject.Find("Placed_UT001");
            Assert.IsTrue(UtilityPlacedBuildingStoreToBagBridge.TryStoreToBag("UT001", marker));
            UtilityPlacedBuildingSaveBridge.CaptureAndSave();

            Assert.IsTrue(UtilityPlacedBuildingSaveBridge.TryLoad(out UtilityPlacedBuildingSaveBridge.SaveRootV1 root));
            Assert.IsFalse(UtilityBlueprintRegistry.IsBuilt("UT001"));
            Assert.IsFalse(System.Array.Exists(
                root.markers,
                m => m != null && m.buildingCode == "UT001"));
        }

        [Test]
        public void U5_StoreToBag_GrantsBlueprintTokenAndClearsBuilt()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT001");
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.TryBuildUtilityStructure("UT001", null);
            GameObject marker = new GameObject("Placed_UT001");
            marker.AddComponent<UtilityPlacedBuildingMarkerTag>().Configure("UT001");

            CreateInventory();
            HeroInventorySystem heroInv = CreateHeroInventory();
            Assert.IsTrue(UtilityPlacedBuildingStoreToBagBridge.TryStoreToBag("UT001", marker));

            Assert.IsFalse(UtilityBlueprintRegistry.IsBuilt("UT001"));
            Assert.AreEqual(1, heroInv.CountItem(HeroProgressionRules.MerchantHeroId, "UT001"));
            Assert.AreEqual(0, manager.Electricity.Tier);
        }

        [Test]
        public void U5_UpgradePanel_OpensForMarkerWithoutPrebuiltRegistry()
        {
            UtilityBlueprintRegistry.ResetForTests();
            Assert.IsTrue(UtilityPlacedBuildingUpgradeBridge.TryOpenUpgradePanel("UT001"));
            Assert.IsTrue(UtilityServicePanel.IsPanelOpen);
            UtilityServicePanel.EnsureInstance().Close();
        }

        private static InventorySystem CreateInventory()
        {
            GameObject host = new GameObject("InventorySystem_Test");
            InventorySystem inventory = host.AddComponent<InventorySystem>();
            inventory.Initialize();
            return inventory;
        }

        private static HeroInventorySystem CreateHeroInventory()
        {
            HeroInventorySystem.ClearInstanceForTests();
            GameObject host = new GameObject("HeroInventorySystem_Test");
            HeroInventorySystem heroInv = host.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();
            return heroInv;
        }

        private static void ClearInventorySingletons()
        {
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

            PropertyInfo property = typeof(InventorySystem).GetProperty(
                "Instance",
                BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }

        private static void DestroyPlacedMarkers()
        {
            UtilityPlacedBuildingMarkerTag[] tags = Object.FindObjectsByType<UtilityPlacedBuildingMarkerTag>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < tags.Length; i++)
            {
                if (tags[i] != null)
                {
                    Object.DestroyImmediate(tags[i].gameObject);
                }
            }
        }
    }
}
