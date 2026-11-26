using System.Reflection;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Reads loan plan principal from CityFinanceSystem without editing frozen finance.</summary>
    public static class LoanSharkLoanPlanReadBridge
    {
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;

        public static int TryGetPrincipal(CityFinanceSystem finance, string planId, int fallback = 10000)
        {
            if (finance == null || string.IsNullOrWhiteSpace(planId))
            {
                return fallback;
            }

            FieldInfo plansField = typeof(CityFinanceSystem).GetField("loanPlans", InstanceFlags);
            if (plansField == null)
            {
                return fallback;
            }

            object raw = plansField.GetValue(finance);
            if (raw is not System.Collections.IList list)
            {
                return fallback;
            }

            for (int i = 0; i < list.Count; i++)
            {
                object entry = list[i];
                if (entry == null)
                {
                    continue;
                }

                FieldInfo idField = entry.GetType().GetField("planId", InstanceFlags);
                FieldInfo principalField = entry.GetType().GetField("principal", InstanceFlags);
                if (idField == null || principalField == null)
                {
                    continue;
                }

                string id = idField.GetValue(entry) as string;
                if (!string.Equals(id, planId.Trim(), System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                return Mathf.Max(0, (int)principalField.GetValue(entry));
            }

            return fallback;
        }

        /// <summary>
        /// V9 round 6 A1 — read-only plan terms for the loan page (principal, interest, term, miss penalty).
        /// LoanPlan's fields are public on a private nested class, so Public | NonPublic is needed here.
        /// </summary>
        public static bool TryGetPlanTerms(
            CityFinanceSystem finance,
            string planId,
            out int principal,
            out float interestRate,
            out int termDays,
            out float missPenaltyRate)
        {
            principal = 0;
            interestRate = 0f;
            termDays = 0;
            missPenaltyRate = 0f;
            if (finance == null || string.IsNullOrWhiteSpace(planId))
            {
                return false;
            }

            const BindingFlags any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            if (typeof(CityFinanceSystem).GetField("loanPlans", any)?.GetValue(finance) is not System.Collections.IList list)
            {
                return false;
            }

            for (int i = 0; i < list.Count; i++)
            {
                object e = list[i];
                if (e == null)
                {
                    continue;
                }

                System.Type t = e.GetType();
                if (!string.Equals(t.GetField("planId", any)?.GetValue(e) as string, planId.Trim(), System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                principal = t.GetField("principal", any)?.GetValue(e) is int p ? p : 0;
                interestRate = t.GetField("interestRate", any)?.GetValue(e) is float r ? r : 0f;
                termDays = t.GetField("termDays", any)?.GetValue(e) is int d ? d : 0;
                missPenaltyRate = t.GetField("missPenaltyRate", any)?.GetValue(e) is float m ? m : 0f;
                return principal > 0 && termDays > 0;
            }

            return false;
        }
    }
}
