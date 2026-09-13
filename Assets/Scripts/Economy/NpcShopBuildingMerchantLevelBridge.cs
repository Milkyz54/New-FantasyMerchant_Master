using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Building shop dual-gate — merchant shop level (not hero combat level).</summary>
    public static class NpcShopBuildingMerchantLevelBridge
    {
        public static int ResolveForBuildingShopGate()
        {
            MerchantProgressionRuntimeBootstrap.EnsureReady();
            MerchantProgressionDataCatalog.EnsureLoaded();

            MerchantProgressionSystem progression = MerchantProgressionSystem.Instance;
            if (progression != null)
            {
                int totalExp = progression.GetTotalExp();
                if (totalExp <= 0
                    && MerchantProgressionSaveBridge.TryPeekSavedTotalExp(out int savedExp)
                    && savedExp > 0)
                {
                    progression.SetTotalExp(savedExp);
                    totalExp = savedExp;
                }

                return MerchantProgressionRules.GetLevelFromTotalExp(totalExp);
            }

            if (MerchantProgressionSaveBridge.TryPeekSavedTotalExp(out int savedOnly))
            {
                return MerchantProgressionRules.GetLevelFromTotalExp(savedOnly);
            }

            PlayerStats stats = PlayerStats.Instance;
            return stats != null ? stats.Level : 1;
        }
    }
}
