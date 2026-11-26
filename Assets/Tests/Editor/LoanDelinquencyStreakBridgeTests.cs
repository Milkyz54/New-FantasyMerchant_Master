using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class LoanDelinquencyStreakBridgeTests
    {
        [Test]
        public void Refresh_IncrementsStreakWhenInstallmentNotPaid()
        {
            LoanDelinquencyStreakBridge.ResetForTests();

            var ledgerGo = new GameObject("ledger");
            var inventoryGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = inventoryGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.Initialize();
            inventory.Initialize();
            city.Initialize(ledger, inventory);
            daily.Initialize();
            finance.Initialize(ledger, city, daily);
            finance.SetLoansEnabled(true);
            Assert.IsTrue(finance.TryTakeLoan("STARTER_LOAN"));
            // V9 Q2/Q7 (owner-approved test change): the streak IS CityFinanceSystem.DelinquentDays — one counter.
            // Drain gold so automatic installments really fail (before, the streak counted days even when paid).
            Assert.IsTrue(ledger.TryRecordExpense("drain", ledger.Gold));

            finance.TickDailyFinance();
            LoanDelinquencyStreakBridge.RefreshAfterFinanceDayTick(finance, 1);
            Assert.AreEqual(1, LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays);
            Assert.AreEqual(finance.DelinquentDays, LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays);

            finance.TickDailyFinance();
            LoanDelinquencyStreakBridge.RefreshAfterFinanceDayTick(finance, 2);
            Assert.AreEqual(2, LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays);

            // Manual partial repayment lowers the single counter by 1 (no separate streak reset any more).
            ledger.RecordIncome("seed", 10);
            Assert.IsTrue(finance.TryRepayOutstandingDebt(10));
            LoanManualPaymentDayBridge.NotifyManualDebtPayment();
            Assert.AreEqual(1, LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays);
            Assert.AreEqual(0, ledger.Gold);

            finance.TickDailyFinance();
            LoanDelinquencyStreakBridge.RefreshAfterFinanceDayTick(finance, 3);
            Assert.AreEqual(2, LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays);

            finance.TickDailyFinance();
            LoanDelinquencyStreakBridge.RefreshAfterFinanceDayTick(finance, 4);
            Assert.AreEqual(3, LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays);
            // V9 §21.2: sabotage only when MORE than 3 days overdue (day 4).
            Assert.IsFalse(LoanDelinquencyActionRules.ShouldRunApeSabotage(finance));

            finance.TickDailyFinance();
            LoanDelinquencyStreakBridge.RefreshAfterFinanceDayTick(finance, 5);
            Assert.AreEqual(4, LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays);
            Assert.IsTrue(LoanDelinquencyActionRules.ShouldRunApeSabotage(finance));

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(inventoryGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
        }
    }
}
