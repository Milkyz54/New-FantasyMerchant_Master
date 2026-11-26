using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Reads loan plan numbers through the read-only <see cref="CityFinanceSystem.TryGetLoanPlanTerms"/> API
    /// (V9 R7 Q26). Reflection removed: the old version searched NonPublic fields only, but LoanPlan's fields are
    /// public, so it always returned the 10,000 fallback.
    /// </summary>
    public static class LoanSharkLoanPlanReadBridge
    {
        public static int TryGetPrincipal(CityFinanceSystem finance, string planId, int fallback = 10000)
        {
            return TryGetPlanTerms(finance, planId, out CityFinanceSystem.LoanPlanTerms terms)
                ? Mathf.Max(0, terms.principal)
                : fallback;
        }

        public static bool TryGetPlanTerms(CityFinanceSystem finance, string planId, out CityFinanceSystem.LoanPlanTerms terms)
        {
            terms = default;
            return finance != null && finance.TryGetLoanPlanTerms(planId, out terms);
        }
    }
}
