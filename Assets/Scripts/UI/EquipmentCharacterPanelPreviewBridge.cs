using FantasyMerchant.Hero;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Hero portrait preview for <see cref="EquipmentCharacterPanel"/>.</summary>
    public static class EquipmentCharacterPanelPreviewBridge
    {
        public static void Refresh(Image previewImage)
        {
            Refresh(previewImage, 128);
        }

        public static void Refresh(Image previewImage, int spriteSize)
        {
            if (previewImage == null)
            {
                return;
            }

            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            int size = spriteSize > 0 ? spriteSize : 128;
            previewImage.sprite = HeroSwapPortraitSprites.GetPortrait(heroId, size);
            previewImage.preserveAspect = true;
            previewImage.enabled = previewImage.sprite;
        }
    }
}
