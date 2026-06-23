using FantasyMerchant.Core;

namespace FantasyMerchant.UI
{
    public static class EconomyDashboardPhaseGateRules
    {
        public static bool IsDashboardAllowed(GamePhase phase)
        {
            return EconomyDashboardPhaseAccessBridge.IsDashboardAllowed(phase);
        }

        public static bool IsDashboardAllowedNow()
        {
            if (EconomyDashboardProgressiveDayGateBridge.AllowsDashboardByDayCurve())
            {
                return true;
            }

            return IsDashboardAllowed(GamePhaseManager.Current);
        }
    }
}
