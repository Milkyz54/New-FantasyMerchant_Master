using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-4 pet feedback — hearts rise from the petted animal once the hero's hand is on it.</summary>
    public static class AnimalPetHeartPopupBridge
    {
        public static void PlayPetHeart(string penInstanceGuid, int slotIndex, float wait = 0f)
        {
            SpriteRenderer sr = AnimalPenSlotSpriteResolveBridge.ResolveSprite(penInstanceGuid, slotIndex);
            if (sr == null)
            {
                return;
            }

            AnimalPetHeartPopupRunner.EnsureHost().PlayHeart(sr.transform, wait);
        }
    }
}
