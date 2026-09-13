using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Resolves <see cref="CityFinanceSystem"/> after scene changes (Main → CityIndoor).</summary>
    public static class LoanSharkFinanceResolveBridge
    {
        public static CityFinanceSystem ResolveFinance()
        {
            return LoanSharkFinanceCanonicalResolveBridge.Resolve();
        }
    }
}
