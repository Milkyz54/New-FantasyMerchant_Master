using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardMetricsSnapshotRulesTests
    {
        /// <summary>
        /// "Income today" now comes from LedgerOperatingIncomeTracker (§14.2), which is static and
        /// carries whatever the tests before this one recorded. Only the starting point moves; the
        /// assertions below are the ones that were already here.
        /// </summary>
        [SetUp]
        public void ClearOperatingIncomeTally()
        {
            LedgerOperatingIncomeTracker.ResetForNewDay();
        }

        [Test]
        public void BuildSnapshot_ComputesPnlFromLedgerToday()
        {
            GameObject go = new GameObject("Ledger_Test");
            LedgerSystem ledger = go.AddComponent<LedgerSystem>();
            ledger.Initialize();
            ledger.RecordIncome("Test", 100);
            ledger.TryRecordExpense("Test", 30);

            EconomyDashboardMetricsSnapshot snapshot = EconomyDashboardMetricsSnapshotRules.BuildSnapshot(
                ledger,
                null,
                null,
                false);

            Assert.AreEqual(100, snapshot.IncomeToday);
            Assert.AreEqual(30, snapshot.ExpenseToday);
            Assert.AreEqual(70, snapshot.PnlToday);
            Assert.AreEqual(30, snapshot.ConsumptionGold);
            Assert.AreEqual(100, snapshot.ProductionGold);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void BuildSnapshot_NightZeroesTourismVisitors()
        {
            GameObject go = new GameObject("Ledger_Test2");
            LedgerSystem ledger = go.AddComponent<LedgerSystem>();
            ledger.Initialize();

            EconomyDashboardMetricsSnapshot day = EconomyDashboardMetricsSnapshotRules.BuildSnapshot(
                ledger, null, null, false);
            EconomyDashboardMetricsSnapshot night = EconomyDashboardMetricsSnapshotRules.BuildSnapshot(
                ledger, null, null, true);

            Assert.Greater(day.TourismVisitors, 0);
            Assert.AreEqual(0, night.TourismVisitors);

            Object.DestroyImmediate(go);
        }
    }
}
