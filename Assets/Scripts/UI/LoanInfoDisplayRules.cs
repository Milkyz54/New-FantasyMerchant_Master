using FantasyMerchant.City;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// V9 R6 A1 / R7 Q26 — loan page text (display only). Every number comes from
    /// <see cref="CityFinanceSystem.TryGetLoanPlanTerms"/> or the existing read-only properties; no loan formula is
    /// copied here. Coverage = whole installments the current gold can pay.
    /// </summary>
    public static class LoanInfoDisplayRules
    {
        /// <summary>How many daily installments the current balance covers (0 when no installment).</summary>
        public static int ResolveCoverageDays(int balance, int installment)
        {
            return installment <= 0 ? 0 : Mathf.Max(0, balance) / installment;
        }

        public static string FormatConsequences(int missPenaltyPerInstallment)
        {
            return $"Missed day: +{Mathf.Max(0, missPenaltyPerInstallment):N0} G debt, +1 overdue day. " +
                $"Overdue > {LoanDelinquencyActionRules.SabotageThresholdDays} days: the Ape damages 1 building per day.";
        }

        public static string FormatOffer(CityFinanceSystem.LoanPlanTerms terms)
        {
            return $"Total repay {terms.totalRepayment:N0} G · {terms.dailyInstallment:N0} G/day for {terms.termDays} days\n" +
                FormatConsequences(terms.missPenaltyPerInstallment);
        }

        public static string FormatActive(int outstandingDebt, int installment, int overdueDays, int balance)
        {
            return $"Loan: debt {Mathf.Max(0, outstandingDebt):N0} G · {Mathf.Max(0, installment):N0} G/day · " +
                $"gold covers {ResolveCoverageDays(balance, installment):N0} day(s) · overdue {Mathf.Max(0, overdueDays)} day(s)";
        }
    }
}
