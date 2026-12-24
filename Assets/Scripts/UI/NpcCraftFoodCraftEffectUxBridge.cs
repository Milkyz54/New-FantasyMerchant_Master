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

            return "Eat it to see what it does";
        }

        private static string BuildInstantFromItemDb(ItemDbEntry entry)
        {
            var parts = new StringBuilder();
            if (entry.hpBonus > 0)
            {
                parts.Append("Restores HP +").Append(entry.hpBonus);
            }

            if (entry.staminaBonus > 0)
            {
                if (parts.Length > 0)
                {
                    parts.Append(" · ");
                }

                parts.Append("Restores Stamina +").Append(entry.staminaBonus);
            }

            if (parts.Length == 0)
            {
                string cat = entry.category ?? string.Empty;
                if (cat.StartsWith("food", System.StringComparison.OrdinalIgnoreCase))
                {
                    return "A short boost when eaten";
                }

                return string.Empty;
            }

            return parts.ToString();
        }
    }
}
