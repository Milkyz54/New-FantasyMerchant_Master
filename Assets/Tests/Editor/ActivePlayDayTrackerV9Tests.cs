using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 §25 (I2) — real play day = active income ≥ 150 through LedgerSystem source names.</summary>
    public class ActivePlayDayTrackerV9Tests
    {
        private GameObject ledgerGo;
        private LedgerSystem ledger;

        [SetUp]
        public void SetUp()
        {
            ActivePlayDayTracker.ResetForNewDay();
            ledgerGo = new GameObject("ledger");
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(ledgerGo);
            ActivePlayDayTracker.ResetForNewDay();
        }

        [Test]
        public void Threshold_IsCodeConstant150()
        {
            Assert.AreEqual(150, ActivePlayDayTracker.ActiveDayIncomeThreshold);
        }

        [Test]
        public void Income149_IsNotRealPlayDay_150_Is()
        {
            ledger.RecordIncome("MarketSell", 149);
            Assert.IsFalse(ActivePlayDayTracker.IsActivePlayDay());
            ledger.RecordIncome("DungeonClear", 1);
            Assert.IsTrue(ActivePlayDayTracker.IsActivePlayDay());
            Assert.AreEqual(150, ActivePlayDayTracker.ActiveIncomeToday);
        }

        [TestCase("PassiveIncome")]
        [TestCase("Am007NightTheatre")]
        [TestCase("Am009FamilyTourism")]
        [TestCase("LoanDisbursement")]
        [TestCase("BuildingSellBack")]
        [TestCase("BuildingRepairRefund")]
        [TestCase("SaveLoadSync")]
        public void NonActiveSources_AreNotCounted(string source)
        {
            ledger.RecordIncome(source, 10000);
            Assert.AreEqual(0, ActivePlayDayTracker.ActiveIncomeToday);
            Assert.IsFalse(ActivePlayDayTracker.IsActivePlayDay());
        }

        [TestCase("MarketSell")]
        [TestCase("NpcShopSell")]
        [TestCase("NpcShopHeroBagSell")]
        [TestCase("DungeonClear")]
        [TestCase("RaidClear")]
        [TestCase("BossDrop")]
        public void ActiveSources_AreCounted(string source)
        {
            ledger.RecordIncome(source, 150);
            Assert.IsTrue(ActivePlayDayTracker.IsActivePlayDay(), source);
        }

        [Test]
        public void SplitSales_SumToThreshold_IsRealPlayDay()
        {
            ledger.RecordIncome("NpcShopSell", 50);
            ledger.RecordIncome("NpcShopHeroBagSell", 50);
            Assert.IsFalse(ActivePlayDayTracker.IsActivePlayDay());
            ledger.RecordIncome("MarketSell", 50);
            Assert.IsTrue(ActivePlayDayTracker.IsActivePlayDay());
        }

        [Test]
        public void ResetForNewDay_ClearsTally()
        {
            ledger.RecordIncome("MarketSell", 500);
            ActivePlayDayTracker.ResetForNewDay();
            Assert.AreEqual(0, ActivePlayDayTracker.ActiveIncomeToday);
        }
    }
}
