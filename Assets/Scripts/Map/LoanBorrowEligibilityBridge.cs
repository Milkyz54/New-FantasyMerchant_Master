using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Whether Ape may approve a new loan (not in the first days + debt cleared + not same day as repayment).</summary>
    public static class LoanBorrowEligibilityBridge
    {
        /// <summary>
        /// The first day on which Ape lends at all: Master Plan V9 §24.5 offers the first loan on day 7, and the days before (§16.3) are
        /// meant to be played without one. An ordinary day then brings in about 300 gold, and he comes for 550 every night.
        /// </summary>
        public const int FirstLoanDay = 7;

        public static bool IsBeforeFirstLoanDay()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            return cycle != null && cycle.TotalDaysElapsed + 1 < FirstLoanDay; // the first day ends with nothing elapsed yet
        }

        public static bool CanRequestNewLoan(CityFinanceSystem finance, out string message)
        {
            if (finance == null)
            {
                message = "Finance system not ready.";
                return false;
            }

            LoanSharkFinanceEnsureBridge.EnsureInitialized(finance);

            if (finance.HasActiveLoan || finance.OutstandingLoanDebt > 0)
            {
                message = "Pay your existing debt before borrowing again.";
                return false;
            }

            if (IsBeforeFirstLoanDay())
            {
                message = $"Too early for a loan. Come back on day {FirstLoanDay}.";
                return false;
            }

            if (LoanRepayBorrowCooldownBridge.BlocksBorrowUntilNextDay())
            {
                message = "Debt cleared. You may borrow again tomorrow.";
                return false;
            }

            message = string.Empty;
            return true;
        }
    }
}
