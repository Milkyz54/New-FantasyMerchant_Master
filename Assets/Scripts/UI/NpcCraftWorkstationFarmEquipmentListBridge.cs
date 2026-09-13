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
            int added = 0;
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
    }
}
