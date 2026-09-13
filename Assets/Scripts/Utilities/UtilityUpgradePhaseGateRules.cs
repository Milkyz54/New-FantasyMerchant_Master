using FantasyMerchant.Core;

namespace FantasyMerchant.Utilities
{
    public static class UtilityUpgradePhaseGateRules
    {
        public static bool CanUpgradeToTier(int targetTier, out string blockReason)
        {
            blockReason = string.Empty;
            if (targetTier <= 1)
            {
                return true;
            }

            if (targetTier == 2 && GamePhaseManager.Current < GamePhase.Phase2)
            {
                blockReason = "Requires Phase 2.";
                return false;
            }

            if (targetTier >= 3 && GamePhaseManager.Current < GamePhase.Phase3)
            {
                blockReason = "Requires Phase 3.";
                return false;
            }

            return true;
        }
    }
}
