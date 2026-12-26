using FantasyMerchant.City;
using FantasyMerchant.Environment;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LoanSharkLoanRequestBridgeTests
    {
        // Owner 2026-12-26: 9 gold in the purse and 9,405 owed on day 5. Master Plan V9 §24.5 offers the first loan on day 7.
        [Test]
        public void TryRequestLoan_WaitsForTheFirstLoanDay()
        {
            LoanRepayBorrowCooldownBridge.ResetForTests();
            var ledgerGo = new GameObject("ledger");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");
            try
            {
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                var daily = dailyGo.AddComponent<DailyCycleSystem>();
                var finance = financeGo.AddComponent<CityFinanceSystem>();
                ledger.SetStartingGold(300);
                ledger.Initialize();
                daily.Initialize();
                SetLoanCsv(finance,
                    "plan_id,principal,interest_rate,term_days,miss_penalty_rate\n" +
                    "STARTER_LOAN,10000,0.1,20,0.1\n");
                finance.Initialize(ledger, null, daily);

                Assert.AreEqual(7, LoanBorrowEligibilityBridge.FirstLoanDay);
                for (int day = 1; day < LoanBorrowEligibilityBridge.FirstLoanDay; day++)
                {
                    daily.ApplyLoadedTotalDaysElapsed(day - 1);
                    Assert.IsTrue(LoanBorrowEligibilityBridge.IsBeforeFirstLoanDay(), "day " + day);
                    Assert.IsFalse(LoanSharkLoanRequestBridge.TryRequestLoan(finance, "STARTER_LOAN", out string no), "Ape lent on day " + day);
                    StringAssert.Contains("day 7", no);
                    Assert.IsFalse(finance.HasActiveLoan);
                    Assert.AreEqual(300, ledger.Gold, "day " + day);
                }

                daily.ApplyLoadedTotalDaysElapsed(LoanBorrowEligibilityBridge.FirstLoanDay - 1);
                Assert.IsFalse(LoanBorrowEligibilityBridge.IsBeforeFirstLoanDay());
                Assert.IsTrue(LoanSharkLoanRequestBridge.TryRequestLoan(finance, "STARTER_LOAN", out string yes), yes);
                Assert.AreEqual(10300, ledger.Gold);
                Assert.AreEqual(11000, finance.OutstandingLoanDebt);
            }
            finally
            {
                Object.DestroyImmediate(ledgerGo);
                Object.DestroyImmediate(dailyGo);
                Object.DestroyImmediate(financeGo);
            }
        }

        [Test]
        public void ADebtFromAnEarlierDay_StaysAndIsPaidAsBefore()
        {
            LoanRepayBorrowCooldownBridge.ResetForTests();
            var ledgerGo = new GameObject("ledger");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");
            try
            {
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                var daily = dailyGo.AddComponent<DailyCycleSystem>();
                var finance = financeGo.AddComponent<CityFinanceSystem>();
                ledger.SetStartingGold(1000);
                ledger.Initialize();
                daily.Initialize();
                SetLoanCsv(finance,
                    "plan_id,principal,interest_rate,term_days,miss_penalty_rate\n" +
                    "STARTER_LOAN,10000,0.1,20,0.1\n");
                finance.Initialize(ledger, null, daily);
                Assert.IsTrue(finance.TryTakeLoan("STARTER_LOAN"), "a save from before the change");
                daily.ApplyLoadedTotalDaysElapsed(4);

                Assert.IsFalse(LoanBorrowEligibilityBridge.CanRequestNewLoan(finance, out string message));
                StringAssert.Contains("Pay your existing debt", message, "the debt comes before the calendar");
                int debt = finance.OutstandingLoanDebt;
                Assert.Greater(debt, 0);
                Assert.IsTrue(finance.TryRepayOutstandingDebt(500));
                Assert.AreEqual(debt - 500, finance.OutstandingLoanDebt);
            }
            finally
            {
                Object.DestroyImmediate(ledgerGo);
                Object.DestroyImmediate(dailyGo);
                Object.DestroyImmediate(financeGo);
            }
        }

        [Test]
        public void TryRequestLoan_WithValidPlan_Approves()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            daily.ApplyLoadedTotalDaysElapsed(LoanBorrowEligibilityBridge.FirstLoanDay - 1);
            city.Initialize(ledger, inventory);
            SetLoanCsv(finance,
                "plan_id,principal,interest_rate,term_days,miss_penalty_rate\n" +
                "STARTER_LOAN,100,0.1,7,0.1\n");
            finance.Initialize(ledger, city, daily);

            bool ok = LoanSharkLoanRequestBridge.TryRequestLoan(finance, "STARTER_LOAN", out string message);

            Assert.IsTrue(ok, message);
            Assert.IsTrue(finance.HasActiveLoan);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
        }

        private static void SetLoanCsv(CityFinanceSystem finance, string csv)
        {
            var field = typeof(CityFinanceSystem).GetField(
                "loanPlansCsv",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field?.SetValue(finance, new TextAsset(csv));
        }
    }
}
