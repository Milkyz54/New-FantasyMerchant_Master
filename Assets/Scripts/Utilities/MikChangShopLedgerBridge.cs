using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>Resolves <see cref="LedgerSystem"/> for shop purchases (EditMode-safe when Instance is not set yet).</summary>
    public static class MikChangShopLedgerBridge
    {
        public static LedgerSystem ResolveLedger()
        {
            if (LedgerSystem.Instance != null)
            {
                return LedgerSystem.Instance;
            }

            return Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
        }
    }
}
