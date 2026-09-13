using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Re-activates EconomyDashboard when phase advances (bootstrap only locks once at load).</summary>
    public static class EconomyDashboardProgressionBridge
    {
        private static bool subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            Subscribe();
            ApplyPhase(GamePhaseManager.Current);
        }

        public static void Subscribe()
        {
            if (subscribed)
            {
                return;
            }

            GamePhaseManager.OnPhaseChanged -= ApplyPhase;
            GamePhaseManager.OnPhaseChanged += ApplyPhase;
            subscribed = true;
        }

        public static void EnsureDashboardActive()
        {
            if (!EconomyDashboardPhaseGateRules.IsDashboardAllowedNow())
            {
                return;
            }

            ApplyPhase(GamePhase.Phase3);
        }

        private static void ApplyPhase(GamePhase phase)
        {
            bool active = EconomyDashboardPhaseGateRules.IsDashboardAllowed(phase);
            EconomyDashboard[] dashboards = Object.FindObjectsByType<EconomyDashboard>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < dashboards.Length; i++)
            {
                EconomyDashboard dashboard = dashboards[i];
                if (dashboard == null)
                {
                    continue;
                }

                dashboard.gameObject.SetActive(active);
            }
        }
    }
}
