using System.Reflection;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Picks the CityFinanceSystem wired to the live ledger (fixes duplicate finance hosts).</summary>
    public static class LoanSharkFinanceCanonicalResolveBridge
    {
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;

        public static CityFinanceSystem Resolve()
        {
            CityFinanceSystem[] systems = Object.FindObjectsByType<CityFinanceSystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            if (systems == null || systems.Length == 0)
            {
                return null;
            }

            LedgerSystem ledgerInstance = LedgerSystem.Instance;
            CityFinanceSystem wiredToLedger = null;
            CityFinanceSystem withActiveLoan = null;
            CityFinanceSystem bestPlanCount = systems[0];
            int bestPlans = bestPlanCount != null ? bestPlanCount.GetAvailablePlanIds().Count : 0;

            for (int i = 0; i < systems.Length; i++)
            {
                CityFinanceSystem candidate = systems[i];
                if (candidate == null)
                {
                    continue;
                }

                if (ledgerInstance != null && ReferencesLedger(candidate, ledgerInstance))
                {
                    wiredToLedger = candidate;
                }

                if (candidate.HasActiveLoan)
                {
                    withActiveLoan = candidate;
                }

                int planCount = candidate.GetAvailablePlanIds().Count;
                if (planCount > bestPlans)
                {
                    bestPlans = planCount;
                    bestPlanCount = candidate;
                }
            }

            if (wiredToLedger != null)
            {
                return wiredToLedger;
            }

            if (withActiveLoan != null)
            {
                return withActiveLoan;
            }

            return bestPlanCount;
        }

        private static bool ReferencesLedger(CityFinanceSystem finance, LedgerSystem ledger)
        {
            FieldInfo ledgerField = typeof(CityFinanceSystem).GetField("ledger", InstanceFlags);
            if (ledgerField == null)
            {
                return false;
            }

            object value = ledgerField.GetValue(finance);
            return ReferenceEquals(value, ledger);
        }
    }
}
