using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-B — speech bubble above hero from HeroSpeechPool triggers (Design §19.2).</summary>
    public static class HeroSpeechBubble
    {
        public static float DefaultDurationSeconds => HeroSpeechBubbleVisualRules.DefaultDurationSeconds;

        /// <summary>Says a line for this occasion over the hero's head and returns it; null when there is nothing to say or nobody to say it.</summary>
        /// <param name="lift">How much higher than the head, when the hero holds something up.</param>
        public static string ShowTrigger(string triggerId, float durationSeconds = -1f, float lift = 0f)
        {
            if (string.IsNullOrWhiteSpace(triggerId) || !Application.isPlaying)
            {
                return null;
            }

            string heroClass = HeroSpeechBubbleHeroClassResolveRules.ResolveActiveHeroClass();
            string line = HeroSpeechPoolCatalog.PickLine(triggerId.Trim(), heroClass, null);
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }

            Transform follow = ResolveFollowTarget();
            if (follow == null)
            {
                return null;
            }

            float duration = durationSeconds > 0f
                ? durationSeconds
                : HeroSpeechBubbleVisualRules.DefaultDurationSeconds;
            HeroSpeechBubbleVisualRules.Spawn(follow, line, duration, lift);
            return line;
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
