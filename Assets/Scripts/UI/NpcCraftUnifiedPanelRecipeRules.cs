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

        /// <summary>A tool that stands in the shared recipe file (Golden Scissors); the bench lists it with the farm tools.</summary>
        public static bool IsToolRecipeId(string recipeId) =>
            !string.IsNullOrWhiteSpace(recipeId) && recipeId.Trim().StartsWith("CRAFT_", StringComparison.OrdinalIgnoreCase);
    }
}
