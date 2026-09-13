using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public sealed class EquipmentCharacterPanelFiveSlotRefs
    {
        public Image weaponIcon;
        public Image bodyIcon;
        public Image headIcon;
        public Image ringLeftIcon;
        public Image ringRightIcon;
        public Text weaponLabel;
        public Text bodyLabel;
        public Text headLabel;
        public Text ringLeftLabel;
        public Text ringRightLabel;
    }

    /// <summary>Builds and refreshes five equipment slots on Panel Q.</summary>
    public static class EquipmentCharacterPanelFiveSlotBridge
    {
        public static void BuildSlots(
            RectTransform panel,
            Font uiFont,
            EquipmentCharacterPanelFiveSlotRefs refs,
            System.Action<EquipmentFiveSlotKind> onUnequip)
        {
            if (panel == null || refs == null)
            {
                return;
            }

            CreateSlot(panel, uiFont, EquipmentCharacterPanelFiveSlotLayoutRules.HeadOffset, "Head",
                EquipmentFiveSlotKind.Head, onUnequip, out refs.headIcon, out refs.headLabel);
            CreateSlot(panel, uiFont, EquipmentCharacterPanelFiveSlotLayoutRules.WeaponOffset, "Weapon",
                EquipmentFiveSlotKind.Weapon, onUnequip, out refs.weaponIcon, out refs.weaponLabel);
            CreateSlot(panel, uiFont, EquipmentCharacterPanelFiveSlotLayoutRules.BodyOffset, "Body",
                EquipmentFiveSlotKind.Body, onUnequip, out refs.bodyIcon, out refs.bodyLabel);
            CreateSlot(panel, uiFont, EquipmentCharacterPanelFiveSlotLayoutRules.RingLeftOffset, "Ring L",
                EquipmentFiveSlotKind.RingLeft, onUnequip, out refs.ringLeftIcon, out refs.ringLeftLabel);
            CreateSlot(panel, uiFont, EquipmentCharacterPanelFiveSlotLayoutRules.RingRightOffset, "Ring R",
                EquipmentFiveSlotKind.RingRight, onUnequip, out refs.ringRightIcon, out refs.ringRightLabel);
        }

        public static void Refresh(EquipmentCharacterPanelFiveSlotRefs refs)
        {
            if (refs == null)
            {
                return;
            }

            EquipmentSystem eq = EquipmentSystem.Instance;
            string heroId = HeroFiveSlotEquipmentStore.ResolveActiveHeroId();
            string weapon = eq != null ? eq.EquippedWeaponId : null;
            string body = eq != null ? eq.EquippedArmorId : null;
            ApplySlotVisual(refs.weaponLabel, refs.weaponIcon, "Weapon", weapon);
            ApplySlotVisual(refs.bodyLabel, refs.bodyIcon, "Body", body);
            ApplySlotVisual(refs.headLabel, refs.headIcon, "Head",
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.Head));
            ApplySlotVisual(refs.ringLeftLabel, refs.ringLeftIcon, "Ring L",
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingLeft));
            ApplySlotVisual(refs.ringRightLabel, refs.ringRightIcon, "Ring R",
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingRight));
        }

        private static void CreateSlot(
            RectTransform parent,
            Font uiFont,
            Vector2 pos,
            string title,
            EquipmentFiveSlotKind slot,
            System.Action<EquipmentFiveSlotKind> onUnequip,
            out Image icon,
            out Text label)
        {
            GameObject go = new GameObject(title + "Slot");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = EquipmentCharacterPanelHeroCenterLayoutRules.SlotSize;
            rt.anchoredPosition = pos;
            var img = go.AddComponent<Image>();
            img.color = new Color(0.22f, 0.22f, 0.3f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            EquipmentFiveSlotKind captured = slot;
            btn.onClick.AddListener(() => onUnequip?.Invoke(captured));

            GameObject iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(go.transform, false);
            var iconRt = iconGo.AddComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 1f);
            iconRt.anchorMax = new Vector2(0.5f, 1f);
            iconRt.pivot = new Vector2(0.5f, 1f);
            Vector2 iconSize = EquipmentCharacterPanelHeroCenterLayoutRules.SlotIconSize;
            iconRt.sizeDelta = iconSize;
            iconRt.anchoredPosition = new Vector2(0f, -4f);
            icon = iconGo.AddComponent<Image>();
            icon.color = new Color(0.35f, 0.35f, 0.42f, 1f);

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(go.transform, false);
            var lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(4f, 4f);
            lrt.offsetMax = new Vector2(-2f, -50f);
            label = labelGo.AddComponent<Text>();
            label.font = uiFont;
            label.fontSize = 10;
            label.color = new Color(0.9f, 0.9f, 0.95f, 1f);
            label.alignment = TextAnchor.LowerCenter;
            label.text = title + "\n(empty)";
        }

        private static void ApplySlotVisual(Text label, Image icon, string slotName, string itemId)
        {
            if (label != null)
            {
                label.text = string.IsNullOrWhiteSpace(itemId)
                    ? slotName + "\n(empty)"
                    : slotName + "\n" + EquipmentCharacterPanelEnglishBridge.FormatItemWithTier(itemId);
            }

            if (icon == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(itemId))
            {
                icon.sprite = null;
                icon.color = new Color(0.35f, 0.35f, 0.42f, 1f);
                return;
            }

            icon.sprite = ShopPlaceholderSprites.GetOrCreate(itemId, 52);
            icon.color = Color.white;
        }
    }
}
