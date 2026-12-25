using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-B — world-space speech bubble above follow target.</summary>
    public static class HeroSpeechBubbleVisualRules
    {
        public const float DefaultDurationSeconds = 2.5f;
        public const float HeadOffsetY = 1.15f;
        public const float RiseSpeed = 0.35f;

        public static void Spawn(Transform followTarget, string message, float durationSeconds, float lift = 0f)
        {
            if (followTarget == null || string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            HeroSpeechBubbleRunner runner = HeroSpeechBubbleRunner.EnsureHost();
            runner.Play(followTarget, message.Trim(), durationSeconds, lift);
        }
    }
}
