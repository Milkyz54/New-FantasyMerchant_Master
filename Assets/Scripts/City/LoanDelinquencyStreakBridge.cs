using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// V9 Q2 (owner-approved round 3) — there is ONE overdue counter: <see cref="CityFinanceSystem.DelinquentDays"/>
    /// (saved). This bridge no longer keeps its own streak; it only reads the finance counter so warnings,
    /// the Ape walk-in and the data-side sabotage all use the same number.
    /// </summary>
    public static class LoanDelinquencyStreakBridge
    {
        /// <summary>Overdue days from the live <see cref="CityFinanceSystem"/> (0 when none is loaded).</summary>
        public static int ConsecutiveInstallmentMissDays => GetOverdueDays(ResolveFinance());

        private static int lastProcessedDayIndex = -1;

        public static int GetOverdueDays(CityFinanceSystem finance)
        {
            return finance != null ? Mathf.Max(0, finance.DelinquentDays) : 0;
        }

        /// <summary>Day-tick hook kept for callers; logs the single counter (no separate state).</summary>
        public static void RefreshAfterFinanceDayTick(CityFinanceSystem finance, int dayIndex)
        {
            if (dayIndex >= 0 && dayIndex == lastProcessedDayIndex)
            {
                return;
            }

            lastProcessedDayIndex = dayIndex;
            Debug.Log(
                $"[DelinquencyLoan] day={dayIndex} overdueDays={GetOverdueDays(finance)} " +
                $"hasLoan={(finance != null && finance.HasActiveLoan)} debt={(finance != null ? finance.OutstandingLoanDebt : 0)}");
        }

        /// <summary>Manual Ape repayment already updates <see cref="CityFinanceSystem.DelinquentDays"/>; nothing extra to reset.</summary>
        public static void ResetStreakForManualPayment()
        {
            Debug.Log("[DelinquencyLoan] Manual debt payment — overdue days come from CityFinanceSystem.DelinquentDays.");
        }

        public static void ResetForTests()
        {
            lastProcessedDayIndex = -1;
        }

        private static CityFinanceSystem ResolveFinance()
        {
            return Object.FindFirstObjectByType<CityFinanceSystem>(FindObjectsInactive.Include);
        }
    }
}
