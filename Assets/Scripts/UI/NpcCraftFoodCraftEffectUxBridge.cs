using FantasyMerchant.Economy;
using System.Text;

namespace FantasyMerchant.UI
{
    /// <summary>Food craft detail — effect / buff summary line (§FC).</summary>
    public static class NpcCraftFoodCraftEffectUxBridge
    {
        public static string BuildEffectSummaryEnglish(string recipeId, string outputItemId)
        {
            if (FoodCraftBuffEffectEnglishBridge.TryBuildFromOutputItem(outputItemId, out string fromItem))
            {
                return fromItem;
            }

            if (FoodCraftBuffEffectCatalog.TryGetSummaryForRecipe(recipeId, out string fromCatalog))
            {
                return fromCatalog;
            }

            return "See details after eating.";
        }

        public static string BuildEffectSummary(string recipeId, string outputItemId)
        {
            if (FoodCraftBuffEffectCatalog.TryGetSummaryForRecipe(recipeId, out string fromCatalog))
            {
                return fromCatalog;
            }

            if (!string.IsNullOrWhiteSpace(outputItemId) &&
                ItemDatabase.TryGetItem(outputItemId.Trim(), out ItemDbEntry entry) &&
                entry != null)
            {
                return BuildInstantFromItemDb(entry);
            }

            return "ผลลัพธ์: ดูรายละเอียดหลังกิน";
        }

        private static string BuildInstantFromItemDb(ItemDbEntry entry)
        {
            var parts = new StringBuilder();
            if (entry.hpBonus > 0)
            {
                parts.Append("ฟื้น HP +").Append(entry.hpBonus).Append(" ทันที");
            }

            if (entry.staminaBonus > 0)
            {
                if (parts.Length > 0)
                {
                    parts.Append(" · ");
                }

                parts.Append("ฟื้น Stamina +").Append(entry.staminaBonus).Append(" ทันที");
            }

            if (parts.Length == 0)
            {
                string cat = entry.category ?? string.Empty;
                if (cat.StartsWith("food", System.StringComparison.OrdinalIgnoreCase))
                {
                    return "บัฟชั่วคราวเมื่อกิน (§FC-D runtime)";
                }

                return string.Empty;
            }

            return parts.ToString();
        }
    }
}
