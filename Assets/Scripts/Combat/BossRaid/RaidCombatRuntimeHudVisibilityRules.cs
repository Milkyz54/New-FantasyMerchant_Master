using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Suppress raid-only HP/STA overlay when another vitals HUD is already visible.</summary>
    public static class RaidCombatRuntimeHudVisibilityRules
    {
        public static bool ShouldShowRaidOverlay(bool cityCombatHudRequested)
        {
            if (!cityCombatHudRequested)
            {
                return false;
            }

            return !PlayerVitalsHudPresenceRules.HasActiveVitalsHud();
        }
    }
}
