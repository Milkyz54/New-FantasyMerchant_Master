using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Counts consecutive Sleep days without manual Ape debt payment (auto ledger deductions do not reset).</summary>
    public static class LoanDelinquencyStreakBridge
    {
        public static int ConsecutiveInstallmentMissDays { get; private set; }

        private static int lastProcessedDayIndex = -1;

        public static void RefreshAfterFinanceDayTick(CityFinanceSystem finance, int dayIndex)
        {
            if (dayIndex >= 0 && dayIndex == lastProcessedDayIndex)
            {
                return;
            }

            lastProcessedDayIndex = dayIndex;

            if (finance == null || !finance.HasActiveLoan)
            {
                ConsecutiveInstallmentMissDays = 0;
                Debug.Log("[DelinquencyLoan] No active loan — streak reset.");
                return;
            }

            ConsecutiveInstallmentMissDays++;

            bool autoInstallmentPaid = false;
            if (CityFinanceLoanTickReadBridge.TryReadLastLoanInstallmentPaid(finance, out bool paid))
            {
                autoInstallmentPaid = paid;
            }

            Debug.Log(
                $"[DelinquencyLoan] day={dayIndex} streak={ConsecutiveInstallmentMissDays} " +
                $"financeDelinquent={finance.DelinquentDays} autoInstallmentPaid={autoInstallmentPaid} " +
                $"debt={finance.OutstandingLoanDebt} daily={finance.ActiveLoanDailyInstallment} " +
                "(auto Sleep payment does not reset streak; use Ape Repay or clear loan)");
        }

        public static void ResetStreakForManualPayment()
        {
            ConsecutiveInstallmentMissDays = 0;
            Debug.Log("[DelinquencyLoan] Manual debt payment — streak reset.");
        }

        public static void ResetForTests()
        {
            ConsecutiveInstallmentMissDays = 0;
            lastProcessedDayIndex = -1;
        }
    }
}
