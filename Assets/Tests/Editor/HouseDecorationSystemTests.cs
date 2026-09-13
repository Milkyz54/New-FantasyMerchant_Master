using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.House;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Phase 1A integration tests for <see cref="HouseDecorationSystem"/>,
    /// <see cref="DecorationShopPanel"/> buy path, and PlayerPrefs bridge round-trip.
    /// </summary>
    public class HouseDecorationSystemTests
    {
        private GameObject sysGo;
        private HouseDecorationSystem sys;

        [SetUp]
        public void SetUp()
        {
            DestroyAllRootsWithComponent<HouseDecorationSystem>();
            DestroyAllRootsWithComponent<HouseDecorationSaveBridge>();
            DestroyAllRootsWithComponent<ConstructionShopNpc>();
            DestroyAllRootsWithComponent<LedgerSystem>();
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
            PlayerPrefs.DeleteKey(HouseDecorationSaveBridge.PlayerPrefsKey);
            PlayerPrefs.Save();

            sysGo = new GameObject("HouseDecorationSystemTestHost");
            sys = sysGo.AddComponent<HouseDecorationSystem>();
            AssignStaticSingleton(typeof(HouseDecorationSystem), "Instance", sys);
        }

        [TearDown]
        public void TearDown()
        {
            if (sysGo != null)
            {
                UnityEngine.Object.DestroyImmediate(sysGo);
            }

            DestroyAllRootsWithComponent<HouseDecorationSystem>();
            DestroyAllRootsWithComponent<HouseDecorationSaveBridge>();
            DestroyAllRootsWithComponent<ConstructionShopNpc>();
            DestroyAllRootsWithComponent<LedgerSystem>();
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
            PlayerPrefs.DeleteKey(HouseDecorationSaveBridge.PlayerPrefsKey);
            PlayerPrefs.Save();
        }

        [Test]
        public void HouseDecorationSystem_LoadsFurnitureData_FromResources()
        {
            Assert.IsNotNull(sys);
            Assert.GreaterOrEqual(sys.DefinitionCount, 90,
                "Expected ~100 furniture definitions from HouseFurnitureData.json.");
        }

        [Test]
        public void HouseDecorationSystem_TryGetDefinition_ReturnsBed()
        {
            Assert.IsTrue(sys.TryGetDefinition("BED_01", out FurnitureDefinition def));
            Assert.IsNotNull(def);
            Assert.AreEqual("Simple Wooden Bed", def.nameEn);
            Assert.AreEqual(800, def.price);
        }

        [Test]
        public void HouseDecorationSystem_TryGetDefinition_FailsForUnknown()
        {
            Assert.IsFalse(sys.TryGetDefinition("NOT_REAL_ITEM_XYZ", out FurnitureDefinition def));
            Assert.IsNull(def);
        }

        [Test]
        public void HouseDecorationSystem_AddToVirtualInventory_StacksCount()
        {
            sys.AddToVirtualInventory("BED_01", 1);
            Assert.AreEqual(1, sys.GetVirtualCount("BED_01"));
            sys.AddToVirtualInventory("BED_01", 2);
            Assert.AreEqual(3, sys.GetVirtualCount("BED_01"));
        }

        [Test]
        public void HouseDecorationSystem_TryConsume_FailsIfMissing()
        {
            Assert.IsFalse(sys.TryConsumeFromVirtualInventory("BED_01", 1));
        }

        [Test]
        public void HouseDecorationSystem_TryConsume_DecrementsCount()
        {
            sys.AddToVirtualInventory("FLOOR_01", 2);
            Assert.IsTrue(sys.TryConsumeFromVirtualInventory("FLOOR_01", 1));
            Assert.AreEqual(1, sys.GetVirtualCount("FLOOR_01"));
            Assert.IsTrue(sys.TryConsumeFromVirtualInventory("FLOOR_01", 1));
            Assert.AreEqual(0, sys.GetVirtualCount("FLOOR_01"));
        }

        [Test]
        public void HouseDecorationSystem_GetDefinitionsInCategory_FiltersBed()
        {
            List<FurnitureDefinition> beds = sys.GetDefinitionsInCategory("bed");
            Assert.GreaterOrEqual(beds.Count, 6);
            bool hasBed01 = false;
            for (int i = 0; i < beds.Count; i++)
            {
                if (beds[i].id == "BED_01")
                {
                    hasBed01 = true;
                    break;
                }
            }

            Assert.IsTrue(hasBed01);
        }

        [Test]
        public void DecorationShopPanel_TryBuy_DeductsGoldAndAddsVirtualInventory()
        {
            GameObject ledgerGo = new GameObject("ledger");
            LedgerSystem ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(5000);
            ledger.Initialize();
            AssignStaticSingleton(typeof(LedgerSystem), "Instance", ledger);

            GameObject panelGo = new GameObject("panelHost");
            DecorationShopPanel panel = panelGo.AddComponent<DecorationShopPanel>();

            bool ok = panel.TryBuy("BED_01");
            Assert.IsTrue(ok);
            Assert.AreEqual(5000 - 800, ledger.Gold);
            Assert.AreEqual(1, sys.GetVirtualCount("BED_01"));

            UnityEngine.Object.DestroyImmediate(ledgerGo);
            UnityEngine.Object.DestroyImmediate(panelGo);
        }

        [Test]
        public void HouseDecorationSaveBridge_PlayerPrefs_RoundTripsVirtualInventory()
        {
            sys.AddToVirtualInventory("TV_01", 2);
            sys.AddToVirtualInventory("WARD_01", 1);

            GameObject bridgeGo = new GameObject("bridgeTest");
            HouseDecorationSaveBridge bridge = bridgeGo.AddComponent<HouseDecorationSaveBridge>();
            MethodInfo save = typeof(HouseDecorationSaveBridge).GetMethod("Save",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(save);
            save.Invoke(bridge, null);

            sys.ReplaceVirtualInventoryFromSave(new Dictionary<string, int>());

            MethodInfo tryLoad = typeof(HouseDecorationSaveBridge).GetMethod("TryLoad",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(tryLoad);
            tryLoad.Invoke(bridge, new object[] { sys });

            Assert.AreEqual(2, sys.GetVirtualCount("TV_01"));
            Assert.AreEqual(1, sys.GetVirtualCount("WARD_01"));

            UnityEngine.Object.DestroyImmediate(bridgeGo);
        }

        [Test]
        public void HouseDecoration_PlayerPrefsKey_IsDistinct_FromOtherKnownPrefixes()
        {
            Assert.AreNotEqual("FantasyMerchant.NPCRelationshipSave.v1", HouseDecorationSaveBridge.PlayerPrefsKey);
            Assert.AreNotEqual("FantasyMerchant.HeartEventSave.v1", HouseDecorationSaveBridge.PlayerPrefsKey);
        }

        [Test]
        public void HouseDecorationSaveBridge_PlayerPrefsKey_IsStableDocumentedValue()
        {
            Assert.AreEqual("FantasyMerchant.HouseDecorationSave.v1", HouseDecorationSaveBridge.PlayerPrefsKey);
        }

        [Test]
        public void HouseDecorationSaveBridge_Placements_RoundTrip_ViaPlayerPrefs()
        {
            FurnitureItem[] sample =
            {
                new FurnitureItem
                {
                    instanceGuid = "a1",
                    itemId = "TV_01",
                    posX = 1f,
                    posY = 420f,
                    rotation = 0
                }
            };

            sys.ReplacePlacementsFromSave(sample);
            Assert.AreEqual(1, sys.GetPlacedItems().Count);

            GameObject bridgeGo = new GameObject("bridgePlacements");
            HouseDecorationSaveBridge bridge = bridgeGo.AddComponent<HouseDecorationSaveBridge>();
            MethodInfo save = typeof(HouseDecorationSaveBridge).GetMethod("Save",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(save);
            save.Invoke(bridge, null);

            sys.ReplacePlacementsFromSave(System.Array.Empty<FurnitureItem>());
            Assert.AreEqual(0, sys.GetPlacedItems().Count);

            MethodInfo tryLoad = typeof(HouseDecorationSaveBridge).GetMethod("TryLoad",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(tryLoad);
            tryLoad.Invoke(bridge, new object[] { sys });

            Assert.AreEqual(1, sys.GetPlacedItems().Count);
            Assert.AreEqual("TV_01", sys.GetPlacedItems()[0].itemId);

            UnityEngine.Object.DestroyImmediate(bridgeGo);
        }

        private static void DestroyAllRootsWithComponent<T>() where T : Component
        {
            T[] found = UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                T c = found[i];
                if (c != null && c.gameObject != null)
                {
                    UnityEngine.Object.DestroyImmediate(c.gameObject);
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
