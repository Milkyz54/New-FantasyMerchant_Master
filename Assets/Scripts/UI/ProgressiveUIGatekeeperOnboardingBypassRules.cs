using System;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-B — coach step 2 needs trade shops on calendar day 1 before day-2 unlock curve.</summary>
    public static class ProgressiveUIGatekeeperOnboardingBypassRules
    {
        public static bool TryBypassDayGate(string panelKey, int currentDay, int activeCoachMarkStep)
        {
            if (currentDay >= 2
                || activeCoachMarkStep != 2
                || string.IsNullOrWhiteSpace(panelKey))
            {
                return false;
            }

            return string.Equals(
                panelKey.Trim(),
                ProgressiveUIGatekeeperRules.NpcShopPanelKey,
                StringComparison.Ordinal);
        }
    }
}
