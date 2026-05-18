using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.House;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Post-v1 Phase 2B–2E: house tier persistence, layout, upgrade service, migration.</summary>
    public sealed class HouseTierSystemTests
    {
        private GameObject tierGo;
        private HouseTierSystem tierSys;

        [SetUp]
        public void SetUp()
        {
            DestroyAllRootsWithComponent<HouseTierSystem>();
            DestroyAllRootsWithComponent<HouseTierSaveBridge>();
            ResetStaticSingletonProperty(typeof(HouseTierSystem), "Instance");
            PlayerPrefs.DeleteKey(HouseTierSaveBridge.PlayerPrefsKey);
            PlayerPrefs.Save();

            tierGo = new GameObject("HouseTierSystemTestHost");
            tierSys = tierGo.AddComponent<HouseTierSystem>();
            AssignStaticSingleton(typeof(HouseTierSystem), "Instance", tierSys);
        }

        [TearDown]
        public void TearDown()
        {
            if (tierGo != null)
            {
                Object.DestroyImmediate(tierGo);
            }

            DestroyAllRootsWithComponent<HouseTierSystem>();
            DestroyAllRootsWithComponent<HouseTierSaveBridge>();
            ResetStaticSingletonProperty(typeof(HouseTierSystem), "Instance");
            PlayerPrefs.DeleteKey(HouseTierSaveBridge.PlayerPrefsKey);
            PlayerPrefs.Save();
        }

        [Test]
        public void HouseTierSave_PlayerPrefsKey_IsDistinct_FromDecorationSave()
        {
            Assert.AreNotEqual(HouseDecorationSaveBridge.PlayerPrefsKey, HouseTierSaveBridge.PlayerPrefsKey);
        }

        [Test]
        public void HouseTierSaveBridge_TryLoad_RestoresTier_FromPlayerPrefs()
        {
            const string json = "{\"schemaVersion\":1,\"houseTier\":3}";
            PlayerPrefs.SetString(HouseTierSaveBridge.PlayerPrefsKey, json);
            PlayerPrefs.Save();

            GameObject bridgeGo = new GameObject("tierBridge");
            HouseTierSaveBridge bridge = bridgeGo.AddComponent<HouseTierSaveBridge>();
            MethodInfo tryLoad = typeof(HouseTierSaveBridge).GetMethod("TryLoad",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(tryLoad);
            tryLoad.Invoke(bridge, new object[] { tierSys });

            Assert.AreEqual(3, tierSys.CurrentTier);

            Object.DestroyImmediate(bridgeGo);
        }

        [Test]
        public void HouseTierSaveBridge_Save_WritesCurrentTier()
        {
            tierSys.DebugSetTier(2);

            GameObject bridgeGo = new GameObject("tierBridgeSave");
            HouseTierSaveBridge bridge = bridgeGo.AddComponent<HouseTierSaveBridge>();
            MethodInfo save = typeof(HouseTierSaveBridge).GetMethod("Save",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(save);
            save.Invoke(bridge, null);

            string stored = PlayerPrefs.GetString(HouseTierSaveBridge.PlayerPrefsKey, string.Empty);
            Assert.IsTrue(stored.Contains("\"houseTier\":2"));

            Object.DestroyImmediate(bridgeGo);
        }

        [Test]
        public void HouseLayoutResolver_Tier1_Matches_LegacyFloorDimensions()
        {
            HouseInteriorLayoutEntry e = HouseLayoutResolver.GetLayoutEntry(1);
            Assert.AreEqual(12f, e.floorScaleX, 0.001f);
            Assert.AreEqual(8f, e.floorScaleY, 0.001f);
            Assert.AreEqual(3f, e.bedLocalX, 0.001f);
            Assert.AreEqual(-4.5f, e.exitLocalX, 0.001f);
        }

        [Test]
        public void HouseUpgradeCostTable_ReturnsCosts_ForTier1And2()
        {
            Assert.AreEqual(100000, HouseUpgradeCostTable.GetGoldCostToAdvanceFrom(1));
            Assert.AreEqual(300000, HouseUpgradeCostTable.GetGoldCostToAdvanceFrom(2));
            Assert.AreEqual(-1, HouseUpgradeCostTable.GetGoldCostToAdvanceFrom(3));
        }

        [Test]
        public void HouseUpgradeService_TryPurchase_AdvancesTier_AndDeductsGold()
        {
            DestroyAllRootsWithComponent<HouseDecorationSystem>();
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");

            GameObject decoGo = new GameObject("decoForUpgrade");
            HouseDecorationSystem deco = decoGo.AddComponent<HouseDecorationSystem>();
            AssignStaticSingleton(typeof(HouseDecorationSystem), "Instance", deco);

            GameObject ledgerGo = new GameObject("ledgerUp");
            LedgerSystem ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(450000);
            ledger.Initialize();
            AssignStaticSingleton(typeof(LedgerSystem), "Instance", ledger);

            tierSys.DebugSetTier(1);
            Assert.IsTrue(HouseUpgradeService.TryPurchaseNextTier(out string msg1));
            Assert.IsNotEmpty(msg1);
            Assert.AreEqual(2, tierSys.CurrentTier);
            Assert.AreEqual(350000, ledger.Gold);

            Assert.IsTrue(HouseUpgradeService.TryPurchaseNextTier(out string msg2));
            Assert.IsNotEmpty(msg2);
            Assert.AreEqual(3, tierSys.CurrentTier);
            Assert.AreEqual(50000, ledger.Gold);

            Assert.IsFalse(HouseUpgradeService.TryPurchaseNextTier(out string msg3));
            Assert.AreEqual(3, tierSys.CurrentTier);
            Assert.AreEqual(50000, ledger.Gold);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(decoGo);
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
        }

        [Test]
        public void HousePlacementTierMigration_Reclaims_OutOfBounds()
        {
            DestroyAllRootsWithComponent<HouseDecorationSystem>();
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");

            GameObject decoGo = new GameObject("decoMigration");
            HouseDecorationSystem deco = decoGo.AddComponent<HouseDecorationSystem>();
            AssignStaticSingleton(typeof(HouseDecorationSystem), "Instance", deco);

            FurnitureItem[] sample =
            {
                new FurnitureItem
                {
                    instanceGuid = "m1",
                    itemId = "TV_01",
                    posX = 500f,
                    posY = 500f,
                    rotation = 0
                }
            };

            deco.ReplacePlacementsFromSave(sample);
            Assert.AreEqual(1, deco.GetPlacedItems().Count);
            Assert.AreEqual(0, deco.GetVirtualCount("TV_01"));

            Rect tiny = Rect.MinMaxRect(0f, 0f, 1f, 1f);
            HousePlacementTierMigration.ReclaimPlacementsOutsideBounds(deco, tiny);

            Assert.AreEqual(0, deco.GetPlacedItems().Count);
            Assert.AreEqual(1, deco.GetVirtualCount("TV_01"));

            Object.DestroyImmediate(decoGo);
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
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

        private static void AssignStaticSingleton(System.Type type, string propertyName, object value)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { value });
        }
    }
}
