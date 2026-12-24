using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Safe <see cref="RaidAlertUI"/> calls when scene objects were destroyed.</summary>
    public static class BossRaidAlertUiGuard
    {
        public static bool TryShowWarning(RaidAlertUI alertUi, float seconds, out RaidAlertUI resolved)
        {
            resolved = Resolve(alertUi);
            if (resolved == null)
            {
                return false;
            }

            resolved.SetRaidPresentationActive(true);
            resolved.gameObject.SetActive(true);
            // In play BossRaidCommerceAlertPanel says it, in every scene; the plain yellow line over the middle of Main is not needed twice.
            if (!Application.isPlaying) resolved.ShowWarning(seconds);
            return true;
        }

        public static bool TryShowVictory(RaidAlertUI alertUi, out RaidAlertUI resolved)
        {
            resolved = Resolve(alertUi);
            if (resolved == null)
            {
                return false;
            }

            resolved.ShowVictory();
            return true;
        }

        public static bool TryShowSoftIntroResolved(RaidAlertUI alertUi, out RaidAlertUI resolved)
        {
            resolved = Resolve(alertUi);
            if (resolved == null)
            {
                return false;
            }

            resolved.ShowSoftIntroResolved();
            return true;
        }

        public static bool TryShowRaidStartFlash(RaidAlertUI alertUi, out RaidAlertUI resolved)
        {
            resolved = Resolve(alertUi);
            if (resolved == null)
            {
                return false;
            }

            resolved.ShowRaidStartFlash();
            return true;
        }

        public static void TrySetRaidPresentationActive(RaidAlertUI alertUi, bool active)
        {
            RaidAlertUI resolved = Resolve(alertUi);
            resolved?.SetRaidPresentationActive(active);
        }

        private static RaidAlertUI Resolve(RaidAlertUI current)
        {
            if (current != null && current)
            {
                return current;
            }

            RaidAlertUI[] found = Object.FindObjectsByType<RaidAlertUI>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            return found.Length > 0 ? found[0] : null;
        }
    }
}
