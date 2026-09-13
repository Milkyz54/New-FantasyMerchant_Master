using FantasyMerchant.Hero;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Q panel — active food buff status line (§FC-D).</summary>
    public static class EquipmentCharacterPanelFoodBuffStatusBridge
    {
        public static void Refresh(Text statusText, Text statsText = null, Text foodBuffText = null)
        {
            if (statsText != null)
            {
                statsText.text = EquipmentCharacterPanelStatsFoodBuffBridge.BuildSummaryBlock();
            }

            EquipmentCharacterPanelFoodBuffSectionBridge.Refresh(foodBuffText);

            if (statusText == null)
            {
                return;
            }

            string buffLine = FoodBuffRuntimeBridge.BuildStatusLineEnglish();
            bool hasBuff = !buffLine.StartsWith("Food buffs: none", System.StringComparison.Ordinal);
            statusText.text = hasBuff ? "Food buff active · see green lines above durability" : "Press Q to close.";
        }
    }
}
