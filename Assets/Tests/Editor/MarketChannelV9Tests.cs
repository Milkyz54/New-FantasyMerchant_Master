using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 K4 (Q16, §4.1 step 9, §4.3) — channel multiplier and no shop buy→sell profit.</summary>
    public class MarketChannelV9Tests
    {
        private GameObject marketGo, invGo, ledgerGo;
        private MarketSystem market;
        private InventorySystem inventory;
        private LedgerSystem ledger;

        [SetUp]
        public void SetUp()
        {
            MarketDemandState.ResetForTests();
            TransactionReplayGuard.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
            marketGo = new GameObject("market");
            invGo = new GameObject("inventory");
            ledgerGo = new GameObject("ledger");
            market = marketGo.AddComponent<MarketSystem>();
            inventory = invGo.AddComponent<InventorySystem>();
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            inventory.Initialize();
            ledger.SetStartingGold(0);
            ledger.Initialize();
            market.Initialize(ledger, inventory);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(marketGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(ledgerGo);
            MarketDemandState.ResetForTests();
            TransactionReplayGuard.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
        }

        [Test]
        public void SameItemQEvent_ThreeChannels_DifferOnlyByChannel()
        {
            MarketDemandState.AddSold("Tomato", 20); // Q = 20 → demand 1.00
            Assert.AreEqual(100, market.QuoteSellTotal("Tomato", 1, 100, MarketSellChannel.Market));
            Assert.AreEqual(95, market.QuoteSellTotal("Tomato", 1, 100, MarketSellChannel.NpcShop));
            Assert.AreEqual(100, market.QuoteSellTotal("Tomato", 1, 100, MarketSellChannel.WeddingShop));
            Assert.AreEqual(100, market.QuoteSellTotal("Tomato", 1, 100), "default = market");
        }

        [Test]
        public void NpcShopSale_Pays95_BooksNpcShopSell_CountsAsActive()
        {
            MarketDemandState.AddSold("Tomato", 20);
            inventory.AddItem("Tomato", 1);
            TransactionId tx = TransactionReplayGuard.Next(MarketSystem.ReplayOwner, SellCommandIdCache.CurrentDayIndex());

            Assert.IsTrue(market.SellItem("Tomato", 1, 100, tx, MarketSellChannel.NpcShop, out int paid, out bool retry));

            Assert.IsFalse(retry);
            Assert.AreEqual(95, paid);
            Assert.AreEqual(95, ledger.Gold);
            Assert.AreEqual(95, ActivePlayDayTracker.ActiveIncomeToday, "NpcShopSell is an active source");
        }

        [Test]
        public void ShopBoughtItem_NeverSellsAboveBuyPrice_AtMaxMultipliers()
        {
            ItemDatabase.EnsureLoaded();
            int checkedItems = 0;
            foreach (string id in new[] { "TomatoSeed", "GrassSeed", "AppleSeed", "Salt", "StrawFeed" })
            {
                if (!ItemDatabase.TryGetItem(id, out ItemDbEntry e) || e.npcBuyPrice <= 0)
                {
                    continue;
                }

                // Worst case: sellPrice 0 → UI falls back to npcBuyPrice as base; Q = 0 (demand 1.30); Trader 1.25; global 1.80; event 1.50; season 1.20.
                int basePrice = e.sellPrice > 0 ? e.sellPrice : e.npcBuyPrice;
                long quote = MarketPriceRules.QuoteTotal(basePrice, 1, 0.0, 1.20 * 1.50, 1.80, 1.25,
                    MarketChannelRules.MarketMultiplier, MarketPriceRules.ResolveShopBuyBackCap(id));
                Assert.LessOrEqual(quote, e.npcBuyPrice, id + " buy→sell profit");
                Assert.LessOrEqual(quote, (long)System.Math.Floor(e.npcBuyPrice * 0.95), id + " §4.3 cap");
                checkedItems++;
            }

            Assert.Greater(checkedItems, 0);
        }

        [Test]
        public void ShopBuyBackCap_AppliesThroughMarketSystemQuote()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem("TomatoSeed", out ItemDbEntry seed));
            Assert.Greater(seed.npcBuyPrice, 0);

            long quote = market.QuoteSellTotal("TomatoSeed", 1, seed.npcBuyPrice, MarketSellChannel.NpcShop); // Q 0 → ×1.30 before cap
            Assert.AreEqual((long)System.Math.Floor(seed.npcBuyPrice * 0.95), quote);
        }
    }
}
