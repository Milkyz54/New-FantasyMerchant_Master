using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>§FC-A — loads FoodCraftRecipesBuff_v1.json and merges with base recipes.</summary>
    public static class FoodCraftBuffRecipeCatalog
    {
        private const string ResourcePath = "Data/FoodCraftRecipesBuff_v1";

        private static readonly Dictionary<string, FoodCraftRecipeJson> BuffById =
            new Dictionary<string, FoodCraftRecipeJson>(StringComparer.OrdinalIgnoreCase);

        private static bool loaded;

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            BuffById.Clear();
            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                Debug.LogWarning("[FoodCraftBuffRecipeCatalog] Missing Resources/" + ResourcePath);
                return;
            }

            try
            {
                FoodCraftRecipeListJson list = JsonUtility.FromJson<FoodCraftRecipeListJson>(ta.text);
                if (list?.recipes == null)
                {
                    return;
                }

                for (int i = 0; i < list.recipes.Length; i++)
                {
                    FoodCraftRecipeJson r = list.recipes[i];
                    if (r != null && !string.IsNullOrWhiteSpace(r.id))
                    {
                        BuffById[r.id.Trim()] = r;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[FoodCraftBuffRecipeCatalog] Parse error: " + ex.Message);
            }
        }

        public static void ClearForTests()
        {
            BuffById.Clear();
            loaded = false;
        }

        public static bool TryGetRecipe(string recipeId, out FoodCraftRecipeJson recipe)
        {
            EnsureLoaded();
            recipe = null;
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                return false;
            }

            return BuffById.TryGetValue(recipeId.Trim(), out recipe) && recipe != null;
        }

        public static IReadOnlyCollection<string> GetRecipeIds()
        {
            EnsureLoaded();
            return BuffById.Keys;
        }

        public static int Count => BuffById.Count;
    }
}
