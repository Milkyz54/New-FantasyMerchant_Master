using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// V9 round 6 Q22 — HeroGradeExchangeSystem (locked) removes the exact heart id it is given. When the player picks
    /// HEART_T1 and still owns a legacy BossHeart, pass the legacy id instead so the legacy heart counts as T1 and is
    /// spent first (same order as <see cref="BossHeartItemRules.ConsumeOrder"/>). T2/T3 and every other id are unchanged.
    /// Legacy BossHeart resolves to tier 1 / grade B in the exchange, the same as HEART_T1.
    /// </summary>
    public static class HeroHeartSpendIdRules
    {
        public static string Resolve(IInventorySystem inventory, string heartId)
        {
            if (inventory == null
                || string.IsNullOrWhiteSpace(heartId)
                || !string.Equals(heartId.Trim(), BossHeartItemRules.HeartT1, System.StringComparison.OrdinalIgnoreCase))
            {
                return heartId;
            }

            return inventory.GetCount(BossHeartItemRules.LegacyBossHeart) > 0
                ? BossHeartItemRules.LegacyBossHeart
                : heartId;
        }

        /// <summary>Runtime inventory the exchange uses (InventorySystem.Instance, else the scene one).</summary>
        public static string ResolveRuntime(string heartId)
        {
            InventorySystem inv = InventorySystem.Instance;
            if (inv == null)
            {
                inv = UnityEngine.Object.FindFirstObjectByType<InventorySystem>(UnityEngine.FindObjectsInactive.Include);
            }

            return Resolve(inv, heartId);
        }
    }
}
