using FantasyMerchant.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Builds hero portrait center + ring of equip slots for Panel Q.</summary>
    public static class EquipmentCharacterPanelHeroCenterUiBridge
    {
        public static Image BuildHeroPortraitAndSlots(
            RectTransform panel,
            Font uiFont,
            EquipmentCharacterPanelFiveSlotRefs refs,
            System.Action<EquipmentFiveSlotKind> onUnequip)
        {
            Image preview = BuildHeroPortrait(panel);
            if (refs != null)
            {
                EquipmentCharacterPanelFiveSlotBridge.BuildSlots(panel, uiFont, refs, onUnequip);
            }

            return preview;
        }

        private static Image BuildHeroPortrait(RectTransform panel)
        {
            GameObject frameGo = new GameObject("HeroPortraitFrame");
            frameGo.transform.SetParent(panel, false);
            frameGo.transform.SetAsFirstSibling();
            var frameRt = frameGo.AddComponent<RectTransform>();
            frameRt.anchorMin = frameRt.anchorMax = new Vector2(0.5f, 1f);
            frameRt.pivot = new Vector2(0.5f, 1f);
            frameRt.sizeDelta = EquipmentCharacterPanelHeroCenterLayoutRules.HeroPortraitSize;
            frameRt.anchoredPosition = EquipmentCharacterPanelHeroCenterLayoutRules.HeroPortraitOffset;
            var frameImg = frameGo.AddComponent<Image>();
            frameImg.color = new Color(0.16f, 0.18f, 0.26f, 1f);
            frameImg.raycastTarget = false;

            GameObject imgGo = new GameObject("HeroPortrait");
            imgGo.transform.SetParent(frameGo.transform, false);
            var imgRt = imgGo.AddComponent<RectTransform>();
            imgRt.anchorMin = Vector2.zero;
            imgRt.anchorMax = Vector2.one;
            imgRt.offsetMin = new Vector2(8f, 8f);
            imgRt.offsetMax = new Vector2(-8f, -8f);
            var img = imgGo.AddComponent<Image>();
            img.color = Color.white;
            img.raycastTarget = false;
            EquipmentCharacterPanelPreviewBridge.Refresh(
                img, EquipmentCharacterPanelHeroCenterLayoutRules.HeroPortraitSpriteSize);
            return img;
        }
    }
}
