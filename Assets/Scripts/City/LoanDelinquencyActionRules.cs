using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Loan Ape warning from day 1; sabotage only when an active loan is MORE than 3 days delinquent (day 4, V9 §21.2); no loan = no smash.</summary>
    public static class LoanDelinquencyActionRules
    {
        public const int WarningThresholdDays = 1;
        public const int SabotageThresholdDays = 3;

        public static bool HasActiveLoan(CityFinanceSystem finance)
        {
            return finance != null && finance.HasActiveLoan;
        }

        public static bool ShouldShowWarning(CityFinanceSystem finance)
        {
            return HasActiveLoan(finance)
                && LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays >= WarningThresholdDays;
        }

        public static bool ShouldRunApeSabotage(CityFinanceSystem finance)
        {
            return HasActiveLoan(finance)
                && LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays > SabotageThresholdDays;
        }

        public static int GetDisplayOverdueDays(CityFinanceSystem finance)
        {
            if (!HasActiveLoan(finance))
            {
                return 0;
            }

            return Mathf.Max(
                LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays,
                finance.DelinquentDays);
        }
    }
}
