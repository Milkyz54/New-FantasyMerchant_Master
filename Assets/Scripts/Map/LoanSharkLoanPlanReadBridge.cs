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
    }
}
