using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class NpcShopSellActionsTests
    {
        [Test]
        public void IsSellEligible_NullOrWhitespace_False()
        {
            Assert.IsFalse(NpcShopSellActions.IsSellEligible(null, NpcMerchantShopKind.SeedShop));
            Assert.IsFalse(NpcShopSellActions.IsSellEligible("", NpcMerchantShopKind.SeedShop));
            Assert.IsFalse(NpcShopSellActions.IsSellEligible("   ", NpcMerchantShopKind.SeedShop));
        }

        [Test]
        public void MatchesMerchantCatalog_LivestockAnimals_WithoutSellPrice_StillMatch()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem("AN001", out ItemDbEntry bee));
            Assert.IsTrue(ItemDatabase.TryGetItem("AN-NEW01", out ItemDbEntry cow));
            Assert.AreEqual(0, bee.sellPrice);
            Assert.AreEqual(0, cow.sellPrice);
            Assert.IsTrue(NpcShopSellActions.MatchesMerchantCatalog(bee, NpcMerchantShopKind.LivestockShop));
            Assert.IsTrue(NpcShopSellActions.MatchesMerchantCatalog(cow, NpcMerchantShopKind.LivestockShop));
            Assert.IsFalse(NpcShopSellActions.MatchesMerchantCatalog(bee, NpcMerchantShopKind.SeedShop));
        }

        [Test]
        public void GetDisplaySellUnitPrice_Livestock_UsesNpcBuyPriceWhenSellPriceZero()
        {
            ItemDatabase.EnsureLoaded();
            Assert.AreEqual(800, NpcShopSellActions.GetDisplaySellUnitPrice("AN001", NpcMerchantShopKind.LivestockShop));
            Assert.AreEqual(2000, NpcShopSellActions.GetDisplaySellUnitPrice("AN-NEW01", NpcMerchantShopKind.LivestockShop));
        }

        [Test]
        public void TrySellOneFromBag_MaterialShop_DeductsInventoryAndCreditsLedger()
        {
            ItemDatabase.EnsureLoaded();
            var invGo = new GameObject("inv_test");
            var ledGo = new GameObject("led_test");
            var inv = invGo.AddComponent<InventorySystem>();
            var led = ledGo.AddComponent<LedgerSystem>();
            inv.Initialize();
            led.Initialize();
            inv.AddItem("FlowerFeed", 2);

            Assert.IsTrue(NpcShopSellActions.TrySellOneFromBag("FlowerFeed", NpcMerchantShopKind.MaterialShop));
            Assert.AreEqual(1, inv.GetCount("FlowerFeed"));
            // V9 §4.3 — a shop-bought item sells back for at most floor(npcBuyPrice x 0.95),
            // so FlowerFeed at a buy price of 8 returns 7. Pre-rule this test expected 8.
            Assert.AreEqual(7, led.Gold);

            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(ledGo);
        }
    }
}
