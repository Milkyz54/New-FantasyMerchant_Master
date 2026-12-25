using UnityEngine;

namespace FantasyMerchant.Fishing
{
    public enum FishRarity
    {
        Common,
        Rare,
        Legendary
    }

    /// <summary>Lake Zone fishing timing bar — green zone width by rarity (§L3).</summary>
    public class FishingMiniGameUI : MonoBehaviour
    {
        private int missCount;

        /// <summary>Set after <see cref="ShowHint"/> (e.g. three misses).</summary>
        public bool HintShouldShow { get; private set; }

        public float GetGreenZoneWidth(FishRarity rarity)
        {
            switch (rarity)
            {
                case FishRarity.Common:
                    return 0.35f;
                case FishRarity.Rare:
                    return 0.20f;
                case FishRarity.Legendary:
                    return 0.10f;
                default:
                    return 0.35f;
            }
        }

        /// <summary>Bar lengths the float runs in a second. PHASE1_LakeZone §2.2: ordinary for common water, faster for rare, very fast for legendary.</summary>
        public float GetIndicatorSpeed(FishRarity rarity) => rarity switch { FishRarity.Rare => 1.6f, FishRarity.Legendary => 1.85f, _ => 1.35f };

        /// <summary>Normalized positions 0–1. Hit when indicator lies in [greenZoneStart, greenZoneStart + greenZoneWidth] (inclusive).</summary>
        public bool IsHit(float indicatorPos, float greenZoneStart, float greenZoneWidth)
        {
            float start = Mathf.Clamp01(greenZoneStart);
            float width = Mathf.Max(0f, greenZoneWidth);
            float end = Mathf.Clamp01(start + width);
            float p = Mathf.Clamp01(indicatorPos);
            return p >= start && p <= end;
        }

        public void RegisterMiss()
        {
            missCount++;
            if (missCount >= 3)
            {
                ShowHint();
            }
        }

        public void ShowHint()
        {
            HintShouldShow = true;
        }

        public void ResetMissCount()
        {
            missCount = 0;
            HintShouldShow = false;
        }
    }
}
