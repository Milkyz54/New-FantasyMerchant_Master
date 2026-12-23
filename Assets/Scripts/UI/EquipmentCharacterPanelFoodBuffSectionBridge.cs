using FantasyMerchant.Hero;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Q panel — dedicated food-buff block above durability rows (§FC-D).</summary>
    public static class EquipmentCharacterPanelFoodBuffSectionBridge
    {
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
