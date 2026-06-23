using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-4 feed feedback — brief scale/color hit on the fed animal proxy.</summary>
    public static class AnimalFeedHitVisualBridge
    {
        private const float FlashSeconds = 0.12f;
        private const float ScalePulse = 1.14f;
        private static readonly Color FeedFlashColor = new Color(1f, 0.92f, 0.55f, 1f);

        public static void PlayFeedHit(string penInstanceGuid, int slotIndex)
        {
            if (string.IsNullOrWhiteSpace(penInstanceGuid))
            {
                return;
            }

            SpriteRenderer sr = AnimalPenSlotSpriteResolveBridge.ResolveSprite(penInstanceGuid, slotIndex);
            if (sr == null)
            {
                return;
            }

            AnimalFeedHitVisualRunner.EnsureHost().PlayHit(sr, FeedFlashColor, FlashSeconds, ScalePulse);
        }
    }
}
