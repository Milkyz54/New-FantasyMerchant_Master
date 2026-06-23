using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-4 pet feedback — floating heart popup above the petted animal.</summary>
    public static class AnimalPetHeartPopupBridge
    {
        public static void PlayPetHeart(string penInstanceGuid, int slotIndex)
        {
            SpriteRenderer sr = AnimalPenSlotSpriteResolveBridge.ResolveSprite(penInstanceGuid, slotIndex);
            if (sr == null)
            {
                return;
            }

            AnimalPetHeartPopupRunner.EnsureHost().PlayHeart(sr.transform);
        }
    }
}
