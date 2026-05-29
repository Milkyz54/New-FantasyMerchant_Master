using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Top-anchored sections for Panel Q — prevents bag/slots/footer overlap (§WC-B).</summary>
    public static class EquipmentCharacterPanelSectionLayoutBridge
    {
        public static RectTransform CreateEquipZone(RectTransform panel)
        {
            GameObject go = new GameObject("EquipZone");
            go.transform.SetParent(panel, false);
            go.transform.SetSiblingIndex(1);
            RectTransform rt = go.AddComponent<RectTransform>();
            PlaceTopStretch(rt, EquipmentCharacterPanelSectionLayoutRules.EquipZoneTopInset,
                EquipmentCharacterPanelSectionLayoutRules.EquipZoneHeight);
            return rt;
        }

        public static void PlaceBagHeader(Text label)
        {
            if (label == null)
            {
                return;
            }

            PlaceTopCenter(label.rectTransform, EquipmentCharacterPanelSectionLayoutRules.BagHeaderTopInset,
                EquipmentCharacterPanelSectionLayoutRules.BagHeaderSize);
        }

        public static void PlaceBagScroll(RectTransform scrollRt)
        {
            if (scrollRt == null)
            {
                return;
            }

            PlaceTopStretch(scrollRt, EquipmentCharacterPanelSectionLayoutRules.BagScrollTopInset,
                EquipmentCharacterPanelSectionLayoutRules.BagScrollHeight);
        }

        public static void PlaceDurabilitySection(RectTransform sectionRt)
        {
            if (sectionRt == null)
            {
                return;
            }

            Transform parent = sectionRt.parent;
            if (parent == null)
            {
                return;
            }

            RectTransform host = parent as RectTransform;
            if (host == null)
            {
                return;
            }

            PlaceTopStretch(host, EquipmentCharacterPanelSectionLayoutRules.DurabilityTopInset,
                EquipmentCharacterPanelSectionLayoutRules.DurabilityHeight);
        }

        public static void PlaceStatsLabel(Text label)
        {
            if (label == null)
            {
                return;
            }

            PlaceTopCenter(label.rectTransform, EquipmentCharacterPanelSectionLayoutRules.StatsTopInset,
                EquipmentCharacterPanelSectionLayoutRules.StatsLabelSize);
        }

        public static void PlaceFoodBuffLabel(Text label)
        {
            if (label == null)
            {
                return;
            }

            PlaceTopCenter(label.rectTransform, EquipmentCharacterPanelSectionLayoutRules.FoodBuffTopInset,
                EquipmentCharacterPanelSectionLayoutRules.FoodBuffLabelSize);
        }

        public static void PlaceCityBuffLabel(Text label)
        {
            if (label == null)
            {
                return;
            }

            PlaceTopCenter(label.rectTransform, EquipmentCharacterPanelSectionLayoutRules.CityBuffTopInset,
                EquipmentCharacterPanelSectionLayoutRules.CityBuffLabelSize);
        }

        public static void PlaceEquipHintLabel(Text label)
        {
            if (label == null)
            {
                return;
            }

            PlaceTopCenter(label.rectTransform, EquipmentCharacterPanelSectionLayoutRules.EquipHintTopInset,
                EquipmentCharacterPanelSectionLayoutRules.EquipHintSize);
        }

        public static void PlaceStatusLabel(Text label)
        {
            if (label == null)
            {
                return;
            }

            PlaceTopCenter(label.rectTransform, EquipmentCharacterPanelSectionLayoutRules.StatusTopInset,
                EquipmentCharacterPanelSectionLayoutRules.StatusLabelSize);
        }

        private static void PlaceTopStretch(RectTransform rt, float topInset, float height)
        {
            rt.anchorMin = new Vector2(0.04f, 1f);
            rt.anchorMax = new Vector2(0.96f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, height);
            rt.anchoredPosition = new Vector2(0f, -topInset);
        }

        private static void PlaceTopCenter(RectTransform rt, float topInset, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = size;
            rt.anchoredPosition = new Vector2(0f, -topInset);
        }
    }
}
