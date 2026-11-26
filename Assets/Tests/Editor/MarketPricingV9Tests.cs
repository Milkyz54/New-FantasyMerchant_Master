using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 §4 / §13 (J2) — price equation, per-piece demand Q, soft intro days 1–7, daily EXP cap, overflow safety.</summary>
    public class MarketPricingV9Tests
    {
        [SetUp]
        public void SetUp()
        {
            MarketDemandState.ResetForTests();
            MerchantExpSaleBridge.ResetForNewDay();
            TransactionReplayGuard.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            MarketDemandState.ResetForTests();
            MerchantExpSaleBridge.ResetForNewDay();
        }

        [TestCase(20.0, 1.00)]
        [TestCase(30.0, 0.85)]
        [TestCase(0.0, 1.30)]
        [TestCase(-50.0, 1.30)]
        [TestCase(40.0, 0.70)]
        [TestCase(50.0, 0.70)]
        public void Demand_FormulaAndClamp(double q, double expected)
        {
            Assert.AreEqual(expected, MarketPriceRules.Demand(q), 1e-9);
        }

        [TestCase(100, 20.0, 1.0, 1.0, 100)]
        [TestCase(100, 30.0, 1.0, 1.0, 85)]
        [TestCase(100, 0.0, 1.0, 1.0, 130)]
        [TestCase(100, 50.0, 1.0, 1.0, 70)]
        [TestCase(100, 20.0, 1.25, 1.0, 125)]  // Trader
        [TestCase(100, 20.0, 1.0, 0.95, 95)]   // NPC channel
        [TestCase(7, 30.0, 1.0, 1.0, 5)]       // 7 × 0.85 = 5.95 → 5
        public void QuoteUnit_MatchesSection44Table(int basePrice, double q, double hero, double channel, int expected)
        {
            Assert.AreEqual(expected, MarketPriceRules.QuoteUnit(basePrice, 1.0, MarketPriceRules.Demand(q), 1.0, hero, channel));
        }

        [Test]
        public void SoftIntro_ClampsOnlyDays1To7()
        {
            Assert.AreEqual(1.10, MarketPriceRules.MarketFactor(1.30f, 1f, 7), 1e-6);
            Assert.AreEqual(0.90, MarketPriceRules.MarketFactor(0.50f, 1f, 1), 1e-6);
            Assert.AreEqual(1.30, MarketPriceRules.MarketFactor(1.30f, 1f, 8), 1e-6);
            Assert.AreEqual(0.50, MarketPriceRules.MarketFactor(0.50f, 1f, 8), 1e-6);
        }

        [Test]
        public void SeasonMultipliers_StayInNormalRange()
        {
            var go = new GameObject("season");
            try
            {
                var season = go.AddComponent<FantasyMerchant.Environment.SeasonSystem>();
                foreach (int day in new[] { 1, 41, 81 }) // Summer / Rainy / Winter
                {
                    season.RefreshSeason(day);
                    float m = season.GetMarketMultiplier();
                    Assert.GreaterOrEqual(m, MarketPriceRules.SeasonMin, season.CurrentSeason.ToString());
                    Assert.LessOrEqual(m, MarketPriceRules.SeasonMax, season.CurrentSeason.ToString());
                }
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [TestCase(37, 20, 0.0)]
        [TestCase(100, 20, 15.0)]
        [TestCase(7, 60, 3.0)]
        public void BulkSale_EqualsSplitSales(int basePrice, int amount, double q0)
        {
            long bulk = MarketPriceRules.QuoteTotal(basePrice, amount, q0, 1.0, 1.0, 1.0, 1.0);
            long split = 0;
            for (int i = 0; i < amount; i++)
            {
                split += MarketPriceRules.QuoteTotal(basePrice, 1, q0 + i, 1.0, 1.0, 1.0, 1.0);
            }

            Assert.AreEqual(split, bulk);
        }

        [Test]
        public void MarketSystem_Sell20AtOnce_Equals20SingleSales()
        {
            long bulkGold = SellThroughMarket(20, 1);
            MarketDemandState.ResetForTests();
            long splitGold = SellThroughMarket(1, 20);
            Assert.AreEqual(splitGold, bulkGold);
            Assert.Greater(bulkGold, 0);
        }

        [Test]
        public void MarketSystem_OverflowRejected_ItemsNotLost()
        {
            var marketGo = new GameObject("market");
            var invGo = new GameObject("inventory");
            var ledgerGo = new GameObject("ledger");
            try
            {
                var market = marketGo.AddComponent<MarketSystem>();
                var inventory = invGo.AddComponent<InventorySystem>();
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                inventory.Initialize();
                ledger.Initialize();
                inventory.AddItem("Turnip", int.MaxValue);
                market.Initialize(ledger, inventory);
                int goldBefore = ledger.Gold;

                Assert.IsFalse(market.SellItem("Turnip", int.MaxValue, 2, NewTx(), out int paid, out _));
                Assert.AreEqual(0, paid);
                Assert.AreEqual(int.MaxValue, inventory.GetCount("Turnip"), "rejected sale must not remove items");
                Assert.AreEqual(goldBefore, ledger.Gold);
            }
            finally
            {
                Object.DestroyImmediate(marketGo);
                Object.DestroyImmediate(invGo);
                Object.DestroyImmediate(ledgerGo);
            }
        }

        [Test]
        public void QDecays_Times070_OncePerDay()
        {
            MarketDemandState.AddSold("Tomato", 20);
            MarketDemandState.ApplyDailyDecay(1);
            Assert.AreEqual(14.0, MarketDemandState.GetQ("Tomato"), 1e-6);
            MarketDemandState.ApplyDailyDecay(1);
            Assert.AreEqual(14.0, MarketDemandState.GetQ("Tomato"), 1e-6, "same day decays once");
        }

        [Test]
        public void QSurvivesSaveRoundTrip_LegacyIsZero()
        {
            MarketDemandState.AddSold("Tomato", 12);
            MarketDemandState.Capture(out string[] ids, out float[] qs, out int last);
            MarketDemandState.ResetForTests();
            MarketDemandState.Restore(ids, qs, last);
            Assert.AreEqual(12.0, MarketDemandState.GetQ("Tomato"), 1e-6);

            MarketDemandState.Restore(null, null, -1); // legacy save
            Assert.AreEqual(0.0, MarketDemandState.GetQ("Tomato"));
        }

        [TestCase(7450, 149)]
        [TestCase(7500, 150)]
        [TestCase(7550, 150)]
        public void DailyExp_149_150_151Boundary(int dayGold, int expectedExp)
        {
            Assert.AreEqual(expectedExp, MerchantExpRules.GetExpFromSaleGold(dayGold));
        }

        [Test]
        public void DailyExp_IsCumulative_NoPerTransactionCap()
        {
            Assert.AreEqual(100, MerchantExpRules.GetExpForSale(0, 5000), "no 20-per-sale cap any more");
            Assert.AreEqual(49, MerchantExpRules.GetExpForSale(5000, 2450));
            Assert.AreEqual(1, MerchantExpRules.GetExpForSale(7450, 50));
            Assert.AreEqual(0, MerchantExpRules.GetExpForSale(7500, 10000), "daily cap 150 reached");
            Assert.AreEqual(1, MerchantExpRules.GetExpForSale(25, 25), "small sales add up across the day");
        }

        private static TransactionId NewTx()
        {
            return TransactionReplayGuard.Next(MarketSystem.ReplayOwner, SellCommandIdCache.CurrentDayIndex());
        }

        private static long SellThroughMarket(int amountPerSale, int sales)
        {
            var marketGo = new GameObject("market");
            var invGo = new GameObject("inventory");
            var ledgerGo = new GameObject("ledger");
            try
            {
                var market = marketGo.AddComponent<MarketSystem>();
                var inventory = invGo.AddComponent<InventorySystem>();
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                inventory.Initialize();
                ledger.SetStartingGold(0);
                ledger.Initialize();
                inventory.AddItem("Tomato", 20);
                market.Initialize(ledger, inventory);
                for (int i = 0; i < sales; i++)
                {
                    Assert.IsTrue(market.SellItem("Tomato", amountPerSale, 50, NewTx(), out _, out bool retry));
                    Assert.IsFalse(retry);
                }

                return ledger.Gold;
            }
            finally
            {
                Object.DestroyImmediate(marketGo);
                Object.DestroyImmediate(invGo);
                Object.DestroyImmediate(ledgerGo);
            }
        }
    }
}
