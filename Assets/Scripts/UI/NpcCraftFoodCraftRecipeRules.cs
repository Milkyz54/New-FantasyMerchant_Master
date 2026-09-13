using System;

namespace FantasyMerchant.UI
{
    /// <summary>Food recipe ids for NPC workstation Food tab (§FC-B).</summary>
    public static class NpcCraftFoodCraftRecipeRules
    {
        public static bool IsFoodRecipeId(string recipeId)
        {
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                return false;
            }

            string t = recipeId.Trim();
            if (t.StartsWith("FD", StringComparison.OrdinalIgnoreCase) ||
                t.StartsWith("FC", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }
    }
}
