using FantasyMerchant.City;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Q panel — city amusement hero buff block (P2).</summary>
    public static class EquipmentCharacterPanelCityBuffSectionBridge
    {
        public static Text Create(RectTransform panel, Font font)
        {
            if (panel == null)
            {
                return null;
            }

            GameObject go = new GameObject("CityBuffStatus");
            go.transform.SetParent(panel, false);
            Text text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = 13;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.UpperCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.color = new Color(0.95f, 0.82f, 0.45f, 1f);
            text.raycastTarget = false;
            EquipmentCharacterPanelSectionLayoutBridge.PlaceCityBuffLabel(text);
            Refresh(text);
            return text;
        }

        public static void Refresh(Text cityBuffText)
        {
            if (cityBuffText == null)
            {
                return;
            }

            string block = BuildingCityBuffActiveDisplayRules.BuildHeroSpecialBuffBlock();
            cityBuffText.text = block;
        }
    }
}
