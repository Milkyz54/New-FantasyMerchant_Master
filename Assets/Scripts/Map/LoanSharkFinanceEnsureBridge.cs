using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Ensures loan plans are loaded before Ape NPC borrow (Initialize may not have run yet).</summary>
    public static class LoanSharkFinanceEnsureBridge
    {
        public static void EnsureInitialized(CityFinanceSystem finance)
        {
            if (finance == null || finance.GetAvailablePlanIds().Count > 0)
            {
                return;
            }

            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            CityBuildingSystem city = Object.FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
            DailyCycleSystem daily = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);

            if (ledger == null || city == null || daily == null)
            {
                return;
            }

            finance.Initialize(ledger, city, daily);
            finance.SetLoansEnabled(true);
        }
    }
}
