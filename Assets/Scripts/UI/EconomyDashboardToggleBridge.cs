using UnityEngine;

namespace FantasyMerchant.UI
{
    public static class EconomyDashboardToggleBridge
    {
        public static bool TryHandleHotkeyThisFrame()
        {
            if (!EconomyDashboardToggleRules.TryConsumeToggleKeyDown())
            {
                return false;
            }

            if (!ProgressiveUIGatekeeperPanelOpenBridge.TryOpenOrShowLocked(
                    ProgressiveUIGatekeeperRules.EconomyDashboardKey))
            {
                return false;
            }

            if (!EconomyDashboardPhaseGateRules.IsDashboardAllowedNow())
            {
                EconomyDashboardToggleBlockedNoticeBridge.NotifyBlocked();
                return false;
            }

            if (EconomyDashboardToggleRules.ShouldSuppressToggle())
            {
                return false;
            }

            EconomyDashboardRuntimeHost.EnsureDashboardExists();
            EconomyDashboardProgressionBridge.EnsureDashboardActive();

            EconomyDashboard dashboard = Object.FindFirstObjectByType<EconomyDashboard>(
                FindObjectsInactive.Include);
            if (dashboard == null)
            {
                return false;
            }

            dashboard.PrepareAndToggle();
            return true;
        }
    }
}
