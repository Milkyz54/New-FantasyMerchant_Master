using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardHistoryDisplayRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            EconomyDashboardHistoryRules.Clear();

            // Today's figure now comes from LedgerOperatingIncomeTracker (§14.2), a static that
            // carries whatever earlier tests recorded. The assertions below are unchanged.
            LedgerOperatingIncomeTracker.ResetForNewDay();
        }

        [Test]
        public void BuildDisplayPnlSeries_IncludesTodayFromLedger()
        {
            GameObject go = new GameObject("Ledger_Display");
            LedgerSystem ledger = go.AddComponent<LedgerSystem>();
            ledger.Initialize();
            ledger.RecordIncome("Test", 100);
            ledger.TryRecordExpense("Test", 40);

            var buffer = new int[7];
            int written = EconomyDashboardHistoryDisplayRules.BuildDisplayPnlSeries(buffer, ledger);

            Assert.AreEqual(1, written);
            Assert.AreEqual(60, buffer[0]);

            Object.DestroyImmediate(go);
        }
    }
}
