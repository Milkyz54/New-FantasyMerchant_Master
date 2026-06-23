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
        // Upper-left of the equip zone, just above the Weapon slot (-210, -178).
        private static readonly Vector2 ToolSlotOffset = new Vector2(-210f, -64f);

        public static Text Build(RectTransform panel, Font uiFont)
        {
            if (panel == null)
            {
                return null;
            }

            GameObject go = new GameObject("ActiveFarmToolLine");
            go.transform.SetParent(panel, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(panel.sizeDelta.x - 40f, 22f);
            rt.anchoredPosition = new Vector2(0f, -46f);

            var t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = 13;
            t.fontStyle = FontStyle.Bold;
            t.color = new Color(0.85f, 0.95f, 0.7f, 1f);
            t.alignment = TextAnchor.MiddleCenter;
            t.text = FormatLine();
            return t;
        }

        public static EquipmentCharacterPanelToolSlotRefs BuildEquipSlot(
            RectTransform equipZone, Font uiFont, System.Action onUnequip)
        {
            if (equipZone == null)
            {
                return null;
            }

            var refs = new EquipmentCharacterPanelToolSlotRefs();

            GameObject go = new GameObject("ToolSlot");
            go.transform.SetParent(equipZone, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = EquipmentCharacterPanelHeroCenterLayoutRules.SlotSize;
            rt.anchoredPosition = ToolSlotOffset;
            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.28f, 0.2f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onUnequip?.Invoke());

            GameObject iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(go.transform, false);
            var iconRt = iconGo.AddComponent<RectTransform>();
            iconRt.anchorMin = iconRt.anchorMax = new Vector2(0.5f, 1f);
            iconRt.pivot = new Vector2(0.5f, 1f);
            iconRt.sizeDelta = EquipmentCharacterPanelHeroCenterLayoutRules.SlotIconSize;
            iconRt.anchoredPosition = new Vector2(0f, -4f);
            refs.icon = iconGo.AddComponent<Image>();
            refs.icon.color = new Color(0.35f, 0.42f, 0.35f, 1f);

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(go.transform, false);
            var lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(4f, 4f);
            lrt.offsetMax = new Vector2(-2f, -50f);
            refs.label = labelGo.AddComponent<Text>();
            refs.label.font = uiFont;
            refs.label.fontSize = 10;
            refs.label.color = new Color(0.9f, 0.95f, 0.85f, 1f);
            refs.label.alignment = TextAnchor.LowerCenter;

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

            if (!TryGetActiveSlot(out string id, out bool isSeed))
            {
                if (refs.label != null)
                {
                    refs.label.text = "Tool\n(none)";
                }

                if (refs.icon != null)
                {
                    refs.icon.sprite = null;
                    refs.icon.color = new Color(0.35f, 0.42f, 0.35f, 1f);
                }

                return;
            }

            if (refs.label != null)
            {
                string prefix = isSeed ? "Seed" : "Tool";
                refs.label.text = prefix + "\n" + ItemDatabase.GetItemDisplayName(id);
            }

            if (refs.icon == null)
            {
                return;
            }

            refs.icon.sprite = ShopPlaceholderSprites.GetOrCreate(id, 52);
            refs.icon.color = Color.white;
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
                return "Farm Tool/Seed: none — right-click in bag (I)";
            }

            string name = ItemDatabase.GetItemDisplayName(id);
            if (isSeed)
            {
                return $"Holding seed: {name}";
            }

            int dur = EquipmentDurabilityStore.GetCurrent(id);
            return dur > 0 ? $"Farm Tool: {name}  [{dur}]" : $"Farm Tool: {name}";
        }
    }
}
