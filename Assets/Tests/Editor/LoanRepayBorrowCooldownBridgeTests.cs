using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LoanRepayBorrowCooldownBridgeTests
    {
        [Test]
        public void BlocksBorrowUntilNextDay_AfterFullRepaySameDay()
        {
            LoanRepayBorrowCooldownBridge.ResetForTests();
            var dailyGo = new GameObject("daily");
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            daily.Initialize();

            LoanRepayBorrowCooldownBridge.NotifyFullDebtRepaid();

            Assert.IsTrue(LoanRepayBorrowCooldownBridge.BlocksBorrowUntilNextDay());

            daily.AdvanceDay();
            Assert.IsFalse(LoanRepayBorrowCooldownBridge.BlocksBorrowUntilNextDay());

            Object.DestroyImmediate(dailyGo);
            LoanRepayBorrowCooldownBridge.ResetForTests();
        }

        [Test]
        public void TryRequestLoan_SecondBorrowAfterRepayAndNextDay_AddsGold()
        {
            LoanRepayBorrowCooldownBridge.ResetForTests();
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

            ledger.SetStartingGold(2000);
            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            daily.ApplyLoadedTotalDaysElapsed(LoanBorrowEligibilityBridge.FirstLoanDay - 1);
            city.Initialize(ledger, inventory);
            SetLoanCsv(finance, "plan_id,principal,interest_rate,term_days,miss_penalty_rate\nSTARTER_LOAN,500,0.1,7,0.1\n");
            finance.Initialize(ledger, city, daily);

            Assert.IsTrue(LoanSharkLoanRequestBridge.TryRequestLoan(finance, "STARTER_LOAN", out _));
            int afterFirstBorrow = ledger.Gold;
            Assert.AreEqual(2500, afterFirstBorrow);

            int debt = finance.OutstandingLoanDebt;
            Assert.Greater(debt, 500);
            Assert.IsTrue(finance.TryRepayOutstandingDebt(debt));
            int afterRepay = ledger.Gold;
            Assert.Less(afterRepay, afterFirstBorrow);
            LoanRepayBorrowCooldownBridge.NotifyFullDebtRepaid();
            Assert.IsFalse(LoanBorrowEligibilityBridge.CanRequestNewLoan(finance, out _));

            daily.AdvanceDay();
            Assert.IsTrue(LoanBorrowEligibilityBridge.CanRequestNewLoan(finance, out _));
            Assert.IsTrue(LoanSharkLoanRequestBridge.TryRequestLoan(finance, "STARTER_LOAN", out _));
            Assert.Greater(ledger.Gold, afterRepay);
            Assert.AreEqual(afterRepay + 500, ledger.Gold);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
            LoanRepayBorrowCooldownBridge.ResetForTests();
        }

        [Test]
        public void TryPayFullOutstandingDebt_InsufficientGold_DoesNotUnlockTomorrowBorrow()
        {
            LoanRepayBorrowCooldownBridge.ResetForTests();
            var ledgerGo = new GameObject("ledger");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.SetStartingGold(0);
            ledger.Initialize();
            daily.Initialize();
            SetLoanCsv(finance, "plan_id,principal,interest_rate,term_days,miss_penalty_rate\nSTARTER_LOAN,500,0.1,7,0.1\n");
            finance.Initialize(ledger, null, daily);
            finance.TryTakeLoanFromApeNpc("STARTER_LOAN");
            Assert.Less(ledger.Gold, finance.OutstandingLoanDebt);

            Assert.IsFalse(LoanSharkDebtRepayBridge.TryPayFullOutstandingDebt(out _));
            Assert.IsFalse(LoanRepayBorrowCooldownBridge.BlocksBorrowUntilNextDay());
            Assert.IsTrue(LoanSharkBorrowerDebtGateBridge.RequiresRepayBeforeNewBorrow(finance));
            Assert.IsFalse(LoanBorrowEligibilityBridge.CanRequestNewLoan(finance, out _));

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
            LoanRepayBorrowCooldownBridge.ResetForTests();
        }

        [Test]
        public void CanRequestNewLoan_BlockedWhenDebtRemains()
        {
            LoanRepayBorrowCooldownBridge.ResetForTests();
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
            city.Initialize(ledger, inventory);
            SetLoanCsv(finance, "plan_id,principal,interest_rate,term_days,miss_penalty_rate\nSTARTER_LOAN,100,0.1,7,0.1\n");
            finance.Initialize(ledger, city, daily);
            finance.TryTakeLoanFromApeNpc("STARTER_LOAN");

            Assert.IsFalse(LoanBorrowEligibilityBridge.CanRequestNewLoan(finance, out string msg));
            Assert.IsTrue(msg.Contains("Pay your existing debt"));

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
