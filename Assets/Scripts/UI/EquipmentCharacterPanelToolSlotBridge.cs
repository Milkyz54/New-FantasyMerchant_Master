using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public sealed class EquipmentCharacterPanelToolSlotRefs
    {
        public Image icon;
        public Text label;
    }

    /// <summary>
    /// FT-2b: shows the active farm tool (equipped via right-click in the hero bag) on Panel Q — both as
    /// a status line and as a real "Tool" equip slot placed next to the weapon slot. Clicking the slot
    /// unequips. Additive — does not alter the existing five equipment slots.
    /// </summary>
    public static class EquipmentCharacterPanelToolSlotBridge
    {
        public static EquipmentCharacterPanelToolSlotRefs BuildEquipSlot(RectTransform stage, System.Action onUnequip)
        {
            if (stage == null)
            {
                return null;
            }

            var refs = new EquipmentCharacterPanelToolSlotRefs();
            Button button = EquipmentCharacterPanelFiveSlotBridge.MakeSlot(stage, "ToolSlot", EquipmentCharacterPanelLayoutRules.SlotAt(true, 2), out refs.icon, out refs.label);
            button.onClick.AddListener(() => onUnequip?.Invoke());
            RefreshSlot(refs);
            return refs;
        }

        public static void Refresh(Text label)
        {
            if (label != null)
            {
                label.text = FormatLine();
            }
        }

        public static void RefreshSlot(EquipmentCharacterPanelToolSlotRefs refs)
        {
            if (refs == null)
            {
                return;
            }

            bool held = TryGetActiveSlot(out string id, out bool isSeed);
            EquipmentCharacterPanelFiveSlotBridge.Show(refs.label, refs.icon, held && isSeed ? "Seed" : "Tool", "ghost_tool", held ? id : null);
        }

        private static bool TryGetActiveSlot(out string id, out bool isSeed)
        {
            if (FarmToolSlotRules.TryResolveActiveSlot(out FarmToolSlotState state))
            {
                id = state.ItemId;
                isSeed = state.IsSeed;
                return true;
            }

            id = null;
            isSeed = false;
            return false;
        }

        private static string FormatLine()
        {
            if (!TryGetActiveSlot(out string id, out bool isSeed))
            {
                return "No tool in hand";
            }

            string name = ItemDatabase.GetItemDisplayName(id);
            if (isSeed)
            {
                return $"In hand: {name}";
            }

            int dur = EquipmentDurabilityStore.GetCurrent(id);
            return dur > 0 ? $"In hand: {name}  [{dur}]" : $"In hand: {name}";
        }
    }
}
