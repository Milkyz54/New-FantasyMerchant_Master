using FantasyMerchant.Core;
using FantasyMerchant.Utilities;

namespace FantasyMerchant.UI
{
    /// <summary>§U4 — [L] dashboard allowed at Phase 3, or Phase 2+ when §U-A commercial utilities are built.</summary>
    public static class EconomyDashboardPhaseAccessBridge
    {
        public static bool IsDashboardAllowed(GamePhase phase)
        {
            if (phase >= GamePhase.Phase3)
            {
                return true;
            }

            return phase >= GamePhase.Phase2 && UtilityBlueprintRegistry.IsUaPhaseComplete();
        }
    }
}
