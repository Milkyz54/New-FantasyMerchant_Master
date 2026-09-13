using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilitiesU2Tests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            UtilitiesManager.GetOrCreateForTests();
        }

        [TearDown]
        public void TearDown()
        {
            LedgerSystem[] ledgers = Object.FindObjectsByType<LedgerSystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < ledgers.Length; i++)
            {
                if (ledgers[i] != null)
                {
                    Object.DestroyImmediate(ledgers[i].gameObject);
                }
            }

            if (UtilitiesManager.Instance != null)
            {
                Object.DestroyImmediate(UtilitiesManager.Instance.gameObject);
            }

            DestroyAllInventorySystems();
            HeroInventorySystem.ClearInstanceForTests();
        }

        [Test]
        public void U2_13_BlueprintData_PricesMatchSpec()
        {
            UtilityBlueprintData data = UtilityBlueprintData.CreateRuntimeDefaults();
            Assert.AreEqual(3000, data.Find("UT001").blueprintPriceGold);
            Assert.AreEqual(2000, data.Find("UT002").blueprintPriceGold);
            Assert.AreEqual(2500, data.Find("UT003").blueprintPriceGold);
            Assert.AreEqual(2800, data.Find("UT004").blueprintPriceGold);
        }

        [Test]
        public void U2_5_PurchaseUt001_Deducts3000Gold()
        {
            LedgerSystem ledger = CreateLedger(10000);
            CreateInventory();
            HeroInventorySystem heroInv = CreateHeroInventory();
            MikChangShop shop = new MikChangShop(UtilityBlueprintData.CreateRuntimeDefaults());
            bool ok = shop.TryPurchaseBlueprint("UT001", out _);
            Assert.IsTrue(ok);
            Assert.AreEqual(7000, ledger.Gold);
            Assert.IsTrue(UtilityBlueprintRegistry.IsUnlocked("UT001"));
            Assert.AreEqual(1, heroInv.CountItem(HeroProgressionRules.MerchantHeroId, "UT001"));
        }

        [Test]
        public void U2_16_PurchaseGrantsInventoryToken()
        {
            CreateInventory();
            HeroInventorySystem heroInv = CreateHeroInventory();
            MikChangShop shop = new MikChangShop(UtilityBlueprintData.CreateRuntimeDefaults());
            CreateLedger(10000);
            Assert.IsTrue(shop.TryPurchaseBlueprint("UT002", out _));
            Assert.AreEqual(1, heroInv.CountItem(HeroProgressionRules.MerchantHeroId, "UT002"));
        }

        [Test]
        public void U2_6_PurchaseUt002_Deducts2000Gold()
        {
            LedgerSystem ledger = CreateLedger(5000);
            MikChangShop shop = new MikChangShop(UtilityBlueprintData.CreateRuntimeDefaults());
            Assert.IsTrue(shop.TryPurchaseBlueprint("UT002", out _));
            Assert.AreEqual(3000, ledger.Gold);
        }

        [Test]
        public void U2_10_InsufficientGold_DoesNotDeduct()
        {
            LedgerSystem ledger = CreateLedger(100);
            MikChangShop shop = new MikChangShop(UtilityBlueprintData.CreateRuntimeDefaults());
            Assert.IsFalse(shop.TryPurchaseBlueprint("UT001", out _));
            Assert.AreEqual(100, ledger.Gold);
            Assert.IsFalse(UtilityBlueprintRegistry.IsUnlocked("UT001"));
        }

        [Test]
        public void U2_9_CannotRepurchaseBlueprint()
        {
            LedgerSystem ledger = CreateLedger(10000);
            MikChangShop shop = new MikChangShop(UtilityBlueprintData.CreateRuntimeDefaults());
            Assert.IsTrue(shop.TryPurchaseBlueprint("UT001", out _));
            Assert.IsFalse(shop.TryPurchaseBlueprint("UT001", out _));
            Assert.AreEqual(7000, ledger.Gold);
        }

        [Test]
        public void U2_4_UbLockedBeforeUaComplete()
        {
            UtilityBlueprintEntry ut003 = UtilityBlueprintData.CreateRuntimeDefaults().Find("UT003");
            UtilityBlueprintButtonState state = UtilityBlueprintShopRules.ResolveButtonState(ut003, 99999, false);
            Assert.AreEqual(UtilityBlueprintButtonState.Locked, state);
        }

        [Test]
        public void U2_3_UaBlueprintsAvailableAtStart()
        {
            UtilityBlueprintEntry ut001 = UtilityBlueprintData.CreateRuntimeDefaults().Find("UT001");
            UtilityBlueprintButtonState state = UtilityBlueprintShopRules.ResolveButtonState(ut001, 5000, false);
            Assert.AreEqual(UtilityBlueprintButtonState.Buy, state);
        }

        [Test]
        public void U2_12_PlacementRequiresBlueprint()
        {
            BuildingSystem bs = CreateBuildingSystem();
            InventorySystem inv = CreateInventory();
            Assert.IsFalse(UtilityBlueprintPlacementGateBridge.TryPlaceUtilityBuilding("UT001", Vector3.zero));
            UtilityBlueprintRegistry.UnlockBlueprint("UT001");
            inv.AddItem("UT001", 1);
            Assert.IsTrue(UtilityBlueprintPlacementGateBridge.TryPlaceUtilityBuilding("UT001", Vector3.zero));
            Assert.IsTrue(UtilitiesManager.Instance.Electricity.Tier >= 1);
            Assert.AreEqual(0, inv.GetCount("UT001"));
            Object.DestroyImmediate(bs.gameObject);
        }

        [Test]
        public void U2_11_UbUnlocksAfterUaBuilt()
        {
            UtilityBlueprintRegistry.UnlockBlueprint("UT001");
            UtilityBlueprintRegistry.UnlockBlueprint("UT002");
            UtilitiesManager.Instance.TryBuildUtilityStructure("UT001", null);
            UtilitiesManager.Instance.TryBuildUtilityStructure("UT002", null);
            UtilityBlueprintEntry ut003 = UtilityBlueprintData.CreateRuntimeDefaults().Find("UT003");
            UtilityBlueprintButtonState state = UtilityBlueprintShopRules.ResolveButtonState(ut003, 99999, false);
            Assert.AreEqual(UtilityBlueprintButtonState.Buy, state);
        }

        [Test]
        public void U2_15_NonUtilityBuilding_UnaffectedByGate()
        {
            Assert.IsTrue(BuildingPlacementSystem.CanPlaceUtilityBuilding("BLD001", out _));
        }

        private static LedgerSystem CreateLedger(int gold)
        {
            GameObject go = new GameObject("Ledger");
            LedgerSystem ledger = go.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(gold);
            ledger.Initialize();
            return ledger;
        }

        private static BuildingSystem CreateBuildingSystem()
        {
            GameObject go = new GameObject("BuildingSystem");
            return go.AddComponent<BuildingSystem>();
        }

        private static InventorySystem CreateInventory()
        {
            DestroyAllInventorySystems();
            GameObject go = new GameObject("Inventory");
            InventorySystem inv = go.AddComponent<InventorySystem>();
            inv.Initialize();
            return inv;
        }

        private static HeroInventorySystem CreateHeroInventory()
        {
            HeroInventorySystem.ClearInstanceForTests();
            GameObject go = new GameObject("HeroInventory");
            HeroInventorySystem heroInv = go.AddComponent<HeroInventorySystem>();
            heroInv.RegisterInstanceForEditModeTests();
            return heroInv;
        }

        private static void DestroyAllInventorySystems()
        {
            InventorySystem[] existing = Object.FindObjectsByType<InventorySystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] != null)
                {
                    Object.DestroyImmediate(existing[i].gameObject);
                }
            }

            ResetInventoryInstance();
        }

        private static void ResetInventoryInstance()
        {
            PropertyInfo property = typeof(InventorySystem).GetProperty(
                "Instance",
                BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
