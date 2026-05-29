using System;
using System.Collections.Generic;
using System.Linq;

namespace FantasyMerchant.Economy
{
    /// <summary>Merged food-craft recipe lookup (base JSON + §FC-A buff extension).</summary>
    public static class FoodCraftRecipeLookupBridge
    {
        public static bool TryGetRecipe(string recipeId, out FoodCraftRecipeJson recipe)
        {
            recipe = null;
            FoodCraftRecipeSystem rs = FoodCraftRecipeSystem.Instance;
            if (rs != null && rs.TryGetRecipe(recipeId, out recipe) && recipe != null)
            {
                return true;
            }

            return FoodCraftBuffRecipeCatalog.TryGetRecipe(recipeId, out recipe);
        }

        public static IEnumerable<string> GetAllRecipeIds()
        {
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            FoodCraftRecipeSystem rs = FoodCraftRecipeSystem.Instance;
            if (rs != null)
            {
                foreach (string id in rs.GetRecipeIds())
                {
                    ids.Add(id);
                }
            }

            FoodCraftBuffRecipeCatalog.EnsureLoaded();
            foreach (string id in FoodCraftBuffRecipeCatalog.GetRecipeIds())
            {
                ids.Add(id);
            }

            return ids;
        }
    }
}
