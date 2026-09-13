using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-B — speech bubble above hero from HeroSpeechPool triggers (Design §19.2).</summary>
    public static class HeroSpeechBubble
    {
        public static float DefaultDurationSeconds => HeroSpeechBubbleVisualRules.DefaultDurationSeconds;

        public static void ShowTrigger(string triggerId, float durationSeconds = -1f)
        {
            if (string.IsNullOrWhiteSpace(triggerId) || !Application.isPlaying)
            {
                return;
            }

            string heroClass = HeroSpeechBubbleHeroClassResolveRules.ResolveActiveHeroClass();
            string line = HeroSpeechPoolCatalog.PickLine(triggerId.Trim(), heroClass, null);
            if (string.IsNullOrWhiteSpace(line))
            {
                return;
            }

            Transform follow = ResolveFollowTarget();
            if (follow == null)
            {
                return;
            }

            float duration = durationSeconds > 0f
                ? durationSeconds
                : HeroSpeechBubbleVisualRules.DefaultDurationSeconds;
            HeroSpeechBubbleVisualRules.Spawn(follow, line, duration);
        }

        private static Transform ResolveFollowTarget()
        {
            if (PlayerStats.Instance != null)
            {
                return PlayerStats.Instance.transform;
            }

            PlayerStats stats = Object.FindFirstObjectByType<PlayerStats>();
            return stats != null ? stats.transform : null;
        }
    }
}
