using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>[5a] §FE-6: loads Resources/Data/FarmEquipmentCraftRecipes.json.</summary>
    public static class FarmEquipmentCraftRecipeCatalog
    {
        private const string ResourcePath = "Data/FarmEquipmentCraftRecipes";

        private static bool loaded;
        private static readonly Dictionary<string, FoodCraftRecipeJson> ById =
            new Dictionary<string, FoodCraftRecipeJson>(StringComparer.OrdinalIgnoreCase);

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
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
                    FoodCraftRecipeJson row = list.recipes[i];
                    if (row == null || string.IsNullOrWhiteSpace(row.id))
                    {
                        continue;
                    }

                    ById[row.id.Trim()] = row;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[FarmEquipmentCraftRecipeCatalog] Parse failed: " + ex.Message);
            }
        }

        public static void ResetForTests()
        {
            loaded = false;
            ById.Clear();
        }

        public static IReadOnlyList<string> GetRecipeIds()
        {
            EnsureLoaded();
            return new List<string>(ById.Keys);
        }

        public static bool TryGetRecipe(string recipeId, out FoodCraftRecipeJson recipe)
        {
            EnsureLoaded();
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                recipe = null;
                return false;
            }

            return ById.TryGetValue(recipeId.Trim(), out recipe) && recipe != null;
        }
    }
}
