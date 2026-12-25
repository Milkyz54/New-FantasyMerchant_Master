using System;
using FantasyMerchant.Economy;

namespace FantasyMerchant.UI
{
    /// <summary>Populates Gear tab with §FE-6 farm equipment craft recipes.</summary>
    public static class NpcCraftWorkstationFarmEquipmentListBridge
    {
        public static int AppendGearRecipeRows(Action<string, string> addListRow)
        {
            if (addListRow == null)
            {
                return 0;
            }

            FarmEquipmentCraftRecipeCatalog.EnsureLoaded();
            var ids = FarmEquipmentCraftRecipeCatalog.GetRecipeIds();
            int added = AppendSharedTools(addListRow);
            for (int i = 0; i < ids.Count; i++)
            {
                string recipeId = ids[i];
                if (!FarmEquipmentCraftRecipeCatalog.TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe)
                    || recipe == null)
                {
                    continue;
                }

                string outId = recipe.outputItemId?.Trim() ?? recipeId;
                addListRow(recipeId, ItemDatabase.GetItemDisplayName(outId));
                added++;
            }

            return added;
        }

        // The Golden Scissors stand in the shared recipe file, not in the farm catalog.
        private static int AppendSharedTools(Action<string, string> addListRow)
        {
            int added = 0;
            foreach (string recipeId in FoodCraftRecipeLookupBridge.GetAllRecipeIds())
            {
                if (!NpcCraftUnifiedPanelRecipeRules.IsToolRecipeId(recipeId)
                    || !FoodCraftRecipeLookupBridge.TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe)
                    || recipe == null)
                {
                    continue;
                }

                addListRow(recipeId, ItemDatabase.GetItemDisplayName(recipe.outputItemId));
                added++;
            }

            return added;
        }
    }
}
