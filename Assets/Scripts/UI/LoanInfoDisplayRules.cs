using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// V9 round 6 A1 — loan page numbers (display only). Mirrors CityFinanceSystem.TryTakeLoan / TickDailyFinance:
    /// total = ceil(principal × (1 + interest)), installment = ceil(total / term), missed installment adds
    /// ceil(installment × missPenalty) and +1 overdue day; overdue &gt; 3 days → Ape damages 1 building per day.
    /// Coverage = whole installments the current gold can pay. CityFinanceSystem is not modified (locked).
    /// </summary>
    public static class LoanInfoDisplayRules
    {
        public static int ResolveTotalRepay(int principal, float interestRate)
        {
            return Mathf.CeilToInt(Mathf.Max(0, principal) * (1f + Mathf.Max(0f, interestRate)));
        }

        public static int ResolveInstallment(int totalRepay, int termDays)
        {
            return Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(0, totalRepay) / (float)Mathf.Max(1, termDays)));
        }

        public static int ResolveMissPenalty(int installment, float missPenaltyRate)
        {
            return Mathf.Max(0, Mathf.CeilToInt(Mathf.Max(0, installment) * Mathf.Max(0f, missPenaltyRate)));
        }

        /// <summary>How many daily installments the current balance covers (0 when no installment).</summary>
        public static int ResolveCoverageDays(int balance, int installment)
        {
            return installment <= 0 ? 0 : Mathf.Max(0, balance) / installment;
        }

        public static string FormatConsequences(int installment, float missPenaltyRate)
        {
            int penalty = ResolveMissPenalty(installment, missPenaltyRate);
            return $"Missed day: +{penalty:N0} G debt, +1 overdue day. " +
                $"Overdue > {LoanDelinquencyActionRules.SabotageThresholdDays} days: the Ape damages 1 building per day.";
        }

        public static string FormatOffer(int principal, float interestRate, int termDays, float missPenaltyRate)
        {
            int total = ResolveTotalRepay(principal, interestRate);
            int installment = ResolveInstallment(total, termDays);
            return $"Total repay {total:N0} G · {installment:N0} G/day for {Mathf.Max(1, termDays)} days\n" +
                FormatConsequences(installment, missPenaltyRate);
        }

        public static string FormatActive(int outstandingDebt, int installment, int overdueDays, int balance)
        {
            return $"Loan: debt {Mathf.Max(0, outstandingDebt):N0} G · {Mathf.Max(0, installment):N0} G/day · " +
                $"gold covers {ResolveCoverageDays(balance, installment):N0} day(s) · overdue {Mathf.Max(0, overdueDays)} day(s)";
        }
    }
}
