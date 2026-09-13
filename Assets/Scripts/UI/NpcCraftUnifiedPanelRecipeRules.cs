using System;

namespace FantasyMerchant.UI
{
    public static class NpcCraftUnifiedPanelRecipeRules
    {
        public static bool IsFoodRecipeId(string recipeId) =>
            NpcCraftFoodCraftRecipeRules.IsFoodRecipeId(recipeId);

        public static bool IsWeaponEquipmentRecipeId(string recipeId)
        {
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                return false;
            }

            string t = recipeId.Trim();
            return t.StartsWith("W", StringComparison.OrdinalIgnoreCase);
        }
    }
}
