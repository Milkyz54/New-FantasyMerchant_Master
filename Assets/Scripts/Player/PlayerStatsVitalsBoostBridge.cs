using UnityEngine;

namespace FantasyMerchant.Player
{
    public static class PlayerStatsVitalsBoostBridge
    {
        public static void ApplyRecommendedBaseVitals(PlayerStats stats, bool topUpToNewMax = true)
        {
            if (stats == null)
            {
                return;
            }

            stats.ApplyBaseVitals(
                HeroVitalsBalanceRules.RecommendedMaxHp,
                HeroVitalsBalanceRules.RecommendedMaxStamina,
                topUpToNewMax);
        }

        public static void ApplyRecommendedToScenePlayerIfLegacy()
        {
            PlayerStats stats = Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Exclude);
            if (stats == null)
            {
                return;
            }

            if (stats.MaxHp > HeroVitalsBalanceRules.LegacyMaxHp + 0.5f &&
                stats.PlainMaxStamina > HeroVitalsBalanceRules.LegacyMaxStamina + 0.5f)
            {
                return;
            }

            ApplyRecommendedBaseVitals(stats, topUpToNewMax: true);
        }
    }
}
