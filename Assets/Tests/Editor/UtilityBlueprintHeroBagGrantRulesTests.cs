using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilityBlueprintHeroBagGrantRulesTests
    {

        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
            GamePhaseManager.SetPhase(GamePhase.Phase1);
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

            DestroyAllInventorySystems();
            HeroInventorySystem.ClearInstanceForTests();
        }

        [Test]
        public void PurchaseThenSync_OpenSimulation_GrantsExactlyOneToken()
        {
            CreateLedger(10000);
            CreateInventory();
            HeroInventorySystem heroInv = CreateHeroInventory();
            UtilityBlueprintData data = UtilityBlueprintData.CreateRuntimeDefaults();
            MikChangShop shop = new MikChangShop(data);
            const string code = "UT001";

            UtilityBlueprintInventorySyncBridge.SyncMissingTokens(data);
            Assert.IsTrue(shop.TryPurchaseBlueprint(code, out string msg), msg);
            UtilityBlueprintInventorySyncBridge.SyncMissingTokens(data);

            Assert.AreEqual(1, heroInv.CountItem(HeroProgressionRules.MerchantHeroId, code));
        }

        [Test]
        public void PurchaseUt003_BlockedUntilUaComplete()
        {
            CreateLedger(10000);
            CreateInventory();
            CreateHeroInventory();
            MikChangShop shop = new MikChangShop(UtilityBlueprintData.CreateRuntimeDefaults());
            Assert.IsFalse(shop.TryPurchaseBlueprint("UT003", out _));
        }

        [Test]
        public void Sell_RemovesTokenFromHeroBag()
        {
            CreateLedger(10000);
            CreateInventory();
            HeroInventorySystem heroInv = CreateHeroInventory();
            MikChangShop shop = new MikChangShop(UtilityBlueprintData.CreateRuntimeDefaults());
            Assert.IsTrue(shop.TryPurchaseBlueprint("UT001", out _));
            Assert.AreEqual(1, heroInv.CountItem(HeroProgressionRules.MerchantHeroId, "UT001"));

            Assert.IsTrue(MikChangShopBlueprintSellBridge.TrySellBlueprintFromBag("UT001", out _));
            Assert.AreEqual(0, heroInv.CountItem(HeroProgressionRules.MerchantHeroId, "UT001"));
        }

        private static LedgerSystem CreateLedger(int gold)
        {
            GameObject go = new GameObject("Ledger");
            LedgerSystem ledger = go.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(gold);
            ledger.Initialize();
            return ledger;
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

            PropertyInfo property = typeof(InventorySystem).GetProperty(
                "Instance",
                BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
