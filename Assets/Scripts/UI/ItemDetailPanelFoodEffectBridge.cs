using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;

namespace FantasyMerchant.UI
{
    /// <summary>Item detail popup — food craft effect / buff lines (§FC).</summary>
    public static class ItemDetailPanelFoodEffectBridge
    {
        public static void AppendEffectLines(string itemId, List<string> lines)
        {
            if (lines == null || !IsFoodItem(itemId))
            {
                return;
            }

            if (FoodBuffRuntimeBridge.TryFormatEffectSummaryEnglish(itemId, out string buffBlock))
            {
                lines.Add("Effect:");
                AppendSplitLines(buffBlock, lines);
            }
            else if (FoodCraftBuffEffectEnglishBridge.TryBuildFromOutputItem(itemId, out string instant))
            {
                lines.Add("Effect:");
                AppendSplitLines(instant, lines);
            }
        }

        private static bool IsFoodItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) ||
                !ItemDatabase.TryGetItem(itemId.Trim(), out ItemDbEntry entry) ||
                entry == null)
            {
                return false;
            }

            string cat = entry.category ?? string.Empty;
            return cat.StartsWith("food", System.StringComparison.OrdinalIgnoreCase);
        }

        private static void AppendSplitLines(string block, List<string> lines)
        {
            if (string.IsNullOrWhiteSpace(block))
            {
                return;
            }

            string[] rows = block.Replace(" · ", "\n").Split('\n');
            for (int i = 0; i < rows.Length; i++)
            {
                string row = rows[i]?.Trim();
                if (!string.IsNullOrEmpty(row))
                {
                    lines.Add("  " + row);
                }
            }
        }
    }
}
