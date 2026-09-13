using FantasyMerchant.Combat.BossRaid;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>HP/STA HUD visible during dungeon play or while a city boss raid is active.</summary>
    public static class PlayerVitalsBossRaidVisibilityRules
    {
        public static bool IsCityBossRaidInProgress()
        {
            BossRaidManager raid = Object.FindFirstObjectByType<BossRaidManager>(FindObjectsInactive.Include);
            if (raid == null)
            {
                return false;
            }

            return raid.State == BossRaidManager.RaidState.Warning
                || raid.State == BossRaidManager.RaidState.Active;
        }

        public static bool ShouldShowPlayerVitals(bool isDungeonScene)
        {
            if (isDungeonScene)
            {
                return true;
            }

            return IsCityBossRaidInProgress();
        }
    }
}
