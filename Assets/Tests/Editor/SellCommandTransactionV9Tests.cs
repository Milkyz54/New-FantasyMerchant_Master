using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 K3 (Q13) — one transaction id per sell command: double-click sells once, retry returns the same result, message = Ledger amount.</summary>
    public class SellCommandTransactionV9Tests
    {
        [SetUp]
        public void SetUp()
        {
            TransactionReplayGuard.ResetForTests();
            SellCommandIdCache.ResetForTests();
            MarketDemandState.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            TransactionReplayGuard.ResetForTests();
            SellCommandIdCache.ResetForTests();
            MarketDemandState.ResetForTests();
        }

        [Test]
        public void SameCommandWithinWindow_ReusesId_OtherwiseNewId()
        {
            TransactionId a = SellCommandIdCache.GetOrCreate("Owner", "Tomato|1|50", 3, 10.00f);
            TransactionId b = SellCommandIdCache.GetOrCreate("Owner", "Tomato|1|50", 3, 10.20f);
            TransactionId c = SellCommandIdCache.GetOrCreate("Owner", "Tomato|1|50", 3, 11.00f);
            TransactionId d = SellCommandIdCache.GetOrCreate("Owner", "Corn|1|50", 3, 11.05f);

            Assert.IsTrue(a.Equals(b), "double-click inside the window reuses the id");
            Assert.IsFalse(a.Equals(c), "after the window a new command gets a new id");
            Assert.IsFalse(c.Equals(d), "different item = different command");
            Assert.Greater(c.Sequence, a.Sequence);
        }

        [Test]
        public void DoubleClick_MarketSell_SellsOnce_RetryReturnsSameResult()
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
                inventory.AddItem("Tomato", 5);
                market.Initialize(ledger, inventory);
                int day = SellCommandIdCache.CurrentDayIndex();

                TransactionId click1 = SellCommandIdCache.GetOrCreate(MarketSystem.ReplayOwner, "Tomato|1|50", day, 1.00f);
                Assert.IsTrue(market.SellItem("Tomato", 1, 50, click1, out int paid1, out bool retry1));
                TransactionId click2 = SellCommandIdCache.GetOrCreate(MarketSystem.ReplayOwner, "Tomato|1|50", day, 1.10f);
                Assert.IsTrue(market.SellItem("Tomato", 1, 50, click2, out int paid2, out bool retry2));

                Assert.IsFalse(retry1);
                Assert.IsTrue(retry2, "second click is a retry of the same command");
                Assert.AreEqual(paid1, paid2);
                Assert.AreEqual(paid1, ledger.Gold, "paid once");
                Assert.AreEqual(4, inventory.GetCount("Tomato"), "removed once");
                StringAssert.Contains(paid1 + " gold", SellResultMessageRules.FormatSold("Tomato", 1, paid1),
                    "message shows the Ledger amount");
            }
            finally
            {
                Object.DestroyImmediate(marketGo);
                Object.DestroyImmediate(invGo);
                Object.DestroyImmediate(ledgerGo);
            }
        }

        [Test]
        public void GuardedSale_SameId_RemovesItemsAndPaysOnce()
        {
            var ledgerGo = new GameObject("ledger");
            try
            {
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                ledger.SetStartingGold(0);
                ledger.Initialize();
                int removals = 0;
                TransactionId id = TransactionReplayGuard.Next("HeroBagTest", 2);

                bool ok1 = GuardedSaleRules.TryCommit("HeroBagTest", id, 2, 45, () => { removals++; return true; },
                    ledger, "NpcShopHeroBagSell", "Herb", 1, out int paid1, out bool retry1);
                bool ok2 = GuardedSaleRules.TryCommit("HeroBagTest", id, 2, 45, () => { removals++; return true; },
                    ledger, "NpcShopHeroBagSell", "Herb", 1, out int paid2, out bool retry2);

                Assert.IsTrue(ok1);
                Assert.IsTrue(ok2);
                Assert.IsFalse(retry1);
                Assert.IsTrue(retry2);
                Assert.AreEqual(1, removals);
                Assert.AreEqual(45, paid1);
                Assert.AreEqual(45, paid2);
                Assert.AreEqual(45, ledger.Gold);
            }
            finally
            {
                Object.DestroyImmediate(ledgerGo);
            }
        }

        [Test]
        public void GuardedSale_OverflowQuote_RemovesNothing()
        {
            var ledgerGo = new GameObject("ledger");
            try
            {
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                ledger.Initialize();
                int removals = 0;
                bool ok = GuardedSaleRules.TryCommit("X", TransactionReplayGuard.Next("X", 0), 0, (long)int.MaxValue + 1,
                    () => { removals++; return true; }, ledger, "NpcShopSell", "Herb", 1, out int paid, out _);

                Assert.IsFalse(ok);
                Assert.AreEqual(0, removals);
                Assert.AreEqual(0, paid);
            }
            finally
            {
                Object.DestroyImmediate(ledgerGo);
            }
        }
    }
}
