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
            EquipmentCharacterPanelFiveSlotRefs refs,
            System.Action<EquipmentFiveSlotKind> onUnequip)
        {
            if (panel == null || refs == null)
            {
                return;
            }

            CreateSlot(panel, false, 0, "Head", EquipmentFiveSlotKind.Head, onUnequip, out refs.headIcon, out refs.headLabel);
            CreateSlot(panel, false, 1, "Weapon", EquipmentFiveSlotKind.Weapon, onUnequip, out refs.weaponIcon, out refs.weaponLabel);
            CreateSlot(panel, false, 2, "Ring L", EquipmentFiveSlotKind.RingLeft, onUnequip, out refs.ringLeftIcon, out refs.ringLeftLabel);
            CreateSlot(panel, true, 0, "Body", EquipmentFiveSlotKind.Body, onUnequip, out refs.bodyIcon, out refs.bodyLabel);
            CreateSlot(panel, true, 1, "Ring R", EquipmentFiveSlotKind.RingRight, onUnequip, out refs.ringRightIcon, out refs.ringRightLabel);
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

        private static void CreateSlot(RectTransform stage, bool right, int row, string title, EquipmentFiveSlotKind slot,
            System.Action<EquipmentFiveSlotKind> onUnequip, out Image icon, out Text label)
        {
            Button button = MakeSlot(stage, title + "Slot", EquipmentCharacterPanelLayoutRules.SlotAt(right, row), out icon, out label);
            button.onClick.AddListener(() => onUnequip?.Invoke(slot));
            Show(label, icon, title, GhostOf(title), null);
        }

        /// <summary>A dark well with room for one thing and its name on a little board below.</summary>
        public static Button MakeSlot(RectTransform stage, string id, Vector2 at, out Image icon, out Text label)
        {
            const float Side = EquipmentCharacterPanelLayoutRules.SlotSide, Inner = EquipmentCharacterPanelLayoutRules.SlotIcon, Board = EquipmentCharacterPanelLayoutRules.SlotName;
            Image face = PixelUi.Frame(stage, id, PixelUi.Skin.Slot);
            PixelUi.At(face, at.x, at.y, Side, Side);
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            PixelUi.Relax(button);
            icon = PixelUi.Icon(face.transform, "Icon", null);
            PixelUi.At(icon, (Side - Inner) / 2f, (Side - Inner) / 2f, Inner, Inner);
            Image board = PixelUi.Frame(face.transform, "Board", PixelUi.Skin.Plaque);
            board.raycastTarget = false;
            PixelUi.At(board, -6f, Side - 2f, Side + 12f, Board + 2f);
            label = PixelUi.Label(board.transform, "Label", string.Empty, PixelUi.SmallText, PixelUi.Cream, TextAnchor.MiddleCenter);
            PixelUi.Stretch(label.rectTransform, 9f, 0f, 9f, 2f);                                      // between the gold corners
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            return button;
        }

        private static void ApplySlotVisual(Text label, Image icon, string slotName, string itemId) => Show(label, icon, slotName, GhostOf(slotName), itemId);

        private static string GhostOf(string slotName) => slotName switch { "Head" => "ghost_head", "Weapon" => "ghost_weapon", "Body" => "ghost_body", _ => "ghost_ring" };

        /// <summary>Puts the thing in the slot, or the pale shape of what belongs there.</summary>
        public static void Show(Text label, Image icon, string slotName, string ghost, string itemId)
        {
            bool empty = string.IsNullOrWhiteSpace(itemId);
            if (label)
            {
                label.text = slotName;
                label.color = empty ? PixelUi.CreamSoft : PixelUi.Cream;
            }

            if (!icon) return;
            icon.sprite = empty ? PixelUi.Picture(ghost) : ShopPlaceholderSprites.GetOrCreate(itemId, 52);
            icon.enabled = icon.sprite;
            if (icon.transform.parent.TryGetComponent(out PixelUiLook look)) look.Skin = empty ? PixelUi.Skin.Slot : PixelUi.Skin.SlotOn;
        }
    }
}
