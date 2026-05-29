using FantasyMerchant.Hero;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Q panel — dedicated food-buff block above durability rows (§FC-D).</summary>
    public static class EquipmentCharacterPanelFoodBuffSectionBridge
    {
        public static Text Create(RectTransform panel, Font font)
        {
            if (panel == null)
            {
                return null;
            }

            GameObject go = new GameObject("FoodBuffStatus");
            go.transform.SetParent(panel, false);
            Text text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = 13;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.UpperCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.color = new Color(0.55f, 0.92f, 0.72f, 1f);
            text.raycastTarget = false;
            EquipmentCharacterPanelSectionLayoutBridge.PlaceFoodBuffLabel(text);
            Refresh(text);
            return text;
        }

        public static void Refresh(Text foodBuffText)
        {
            if (foodBuffText == null)
            {
                return;
            }

            string block = FoodBuffRuntimeBridge.BuildStatusLineEnglish();
            if (block.StartsWith("Food buffs: none", System.StringComparison.Ordinal))
            {
                foodBuffText.text = string.Empty;
                return;
            }

            foodBuffText.text = block;
        }
    }
}
