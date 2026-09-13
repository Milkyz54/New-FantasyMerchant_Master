using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Resolves the live tagged player stats for raid combat (Main ↔ CityIndoor).</summary>
    public static class RaidCombatPlayerStatsAuthority
    {
        public static PlayerStats ResolveAuthoritative()
        {
            GameObject tagged = GameObject.FindWithTag("Player");
            if (tagged != null)
            {
                PlayerStats onTag = tagged.GetComponent<PlayerStats>()
                    ?? tagged.GetComponentInParent<PlayerStats>();
                if (onTag != null && onTag.isActiveAndEnabled)
                {
                    return onTag;
                }
            }

            if (PlayerStats.Instance != null && PlayerStats.Instance.isActiveAndEnabled)
            {
                return PlayerStats.Instance;
            }

            return Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
        }

        public static void SyncRuntimeInstance()
        {
            PlayerStats stats = ResolveAuthoritative();
            if (stats != null)
            {
                PlayerStats.SetRuntimeInstance(stats);
            }
        }
    }
}
