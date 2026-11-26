using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 §3.4 #5 (J3) — retry returns the same result, lower sequence rejected, replay after markers are gone rejected, old saves load.</summary>
    public class TransactionReplayGuardV9Tests
    {
        [SetUp]
        public void SetUp()
        {
            TransactionReplayGuard.ResetForTests();
            MarketDemandState.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            TransactionReplayGuard.ResetForTests();
            MarketDemandState.ResetForTests();
        }

        [Test]
        public void Retry_SameId_ReturnsStoredResult_NoSecondCommit()
        {
            TransactionId id = TransactionReplayGuard.Next("Owner", 5);
            Assert.AreEqual(ReplayDecision.Accept, TransactionReplayGuard.Check("Owner", id, 5, out _));
            TransactionReplayGuard.Commit("Owner", id, new TransactionResult { success = true, amount = 77 });

            Assert.AreEqual(ReplayDecision.ReturnPrevious, TransactionReplayGuard.Check("Owner", id, 5, out TransactionResult prev));
            Assert.IsTrue(prev.success);
            Assert.AreEqual(77, prev.amount);
        }

        [Test]
        public void LowerOrEqualSequence_IsRejected()
        {
            TransactionId a = TransactionReplayGuard.Next("Owner", 1);
            TransactionId b = TransactionReplayGuard.Next("Owner", 1);
            TransactionReplayGuard.Commit("Owner", b, new TransactionResult { success = true, amount = 1 });

            Assert.AreEqual(ReplayDecision.Reject, TransactionReplayGuard.Check("Owner", a, 1, out _));
            Assert.AreEqual(ReplayDecision.Reject, TransactionReplayGuard.Check("Owner", new TransactionId(1, 0), 1, out _));
        }

        [Test]
        public void ReplayOfOldId_AfterLastResultMovedOn_IsRejected()
        {
            // "marker" of tx1 is gone (only one lastResult is kept); the permanent high-water mark still blocks it.
            TransactionId tx1 = TransactionReplayGuard.Next("Owner", 1);
            TransactionReplayGuard.Commit("Owner", tx1, new TransactionResult { success = true, amount = 10 });
            TransactionId tx2 = TransactionReplayGuard.Next("Owner", 2);
            TransactionReplayGuard.Commit("Owner", tx2, new TransactionResult { success = true, amount = 20 });

            Assert.AreEqual(ReplayDecision.Reject, TransactionReplayGuard.Check("Owner", tx1, 2, out _));
        }

        [Test]
        public void IdOlderThanThreeDays_IsRejected()
        {
            var stale = new TransactionId(1, 99);
            Assert.AreEqual(ReplayDecision.Reject, TransactionReplayGuard.Check("Owner", stale, 5, out _));
            Assert.AreEqual(ReplayDecision.Accept, TransactionReplayGuard.Check("Owner", new TransactionId(2, 99), 5, out _));
        }

        [Test]
        public void State_SurvivesSave_AndLegacySaveLoads()
        {
            TransactionId tx = TransactionReplayGuard.Next("Owner", 3);
            TransactionReplayGuard.Commit("Owner", tx, new TransactionResult { success = true, amount = 42 });
            GameSaveFile file = JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(CaptureFile()));

            TransactionReplayGuard.ResetForTests();
            EconomyV9SaveBridge.ApplyFromSaveFile(file);
            Assert.AreEqual(tx.Sequence, TransactionReplayGuard.GetLastAcceptedSequence("Owner"));
            Assert.AreEqual(ReplayDecision.ReturnPrevious, TransactionReplayGuard.Check("Owner", tx, 3, out TransactionResult prev));
            Assert.AreEqual(42, prev.amount);

            GameSaveFile legacy = JsonUtility.FromJson<GameSaveFile>("{\"saveDataVersion\":1,\"gold\":0}");
            EconomyV9SaveBridge.ApplyFromSaveFile(legacy);
            Assert.AreEqual(0, TransactionReplayGuard.GetLastAcceptedSequence("Owner"));
            Assert.AreEqual(ReplayDecision.Accept, TransactionReplayGuard.Check("Owner", TransactionReplayGuard.Next("Owner", 3), 3, out _));
        }

        [Test]
        public void MarketSell_RetrySameId_DoesNotSellTwice()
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

                FantasyMerchant.Environment.DailyCycleSystem cycle = FantasyMerchant.Environment.DailyCycleSystem.Instance;
                int today = cycle != null ? cycle.TotalDaysElapsed : 0; // same day source MarketSystem uses
                TransactionId id = TransactionReplayGuard.Next(MarketSystem.ReplayOwner, today);
                Assert.IsTrue(market.SellItem("Tomato", 2, 50, id, out int paid1));
                int goldAfterFirst = ledger.Gold;
                Assert.IsTrue(market.SellItem("Tomato", 2, 50, id, out int paid2), "retry returns the stored result");

                Assert.AreEqual(paid1, paid2);
                Assert.AreEqual(goldAfterFirst, ledger.Gold, "no second payout");
                Assert.AreEqual(3, inventory.GetCount("Tomato"), "no second removal");
            }
            finally
            {
                Object.DestroyImmediate(marketGo);
                Object.DestroyImmediate(invGo);
                Object.DestroyImmediate(ledgerGo);
            }
        }

        private static GameSaveFile CaptureFile()
        {
            var file = new GameSaveFile();
            EconomyV9SaveBridge.PopulateCaptureFields(file);
            return file;
        }
    }
}
