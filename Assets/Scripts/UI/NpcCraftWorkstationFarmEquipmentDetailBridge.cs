using FantasyMerchant.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Detail pane for §FE-6 farm equipment recipes on <see cref="NpcCraftWorkstationPanel"/>.</summary>
    public static class NpcCraftWorkstationFarmEquipmentDetailBridge
    {
        public static bool TryShow(
            RectTransform root,
            Font font,
            string recipeId,
            System.Action onCraft,
            System.Action<string> setStatus)
        {
            if (!FarmEquipmentCraftRecipeCatalog.TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe)
                || recipe == null)
            {
                return false;
            }

            bool can = NpcCraftFarmEquipmentCraftBridge.CanCraftRecipe(recipeId);
            string outId = recipe.outputItemId?.Trim() ?? recipeId;
            string title = ItemDatabase.GetItemDisplayName(outId);
            NpcCraftWorkstationDetailBridge.ShowFarmEquipmentCraftRecipe(
                root, font, recipeId, title, BuildMaterialsLine(recipe), can, onCraft, setStatus);
            return true;
        }

        private static string BuildMaterialsLine(FoodCraftRecipeJson recipe)
        {
            if (recipe?.inputs == null || recipe.inputs.Length == 0)
            {
                return "No materials";
            }

            var parts = new System.Collections.Generic.List<string>();
            for (int i = 0; i < recipe.inputs.Length; i++)
            {
                FoodCraftInputJson row = recipe.inputs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    continue;
                }

                parts.Add(ItemDatabase.GetItemDisplayName(row.itemId) + " x" + Mathf.Max(1, row.qty));
            }

            return string.Join("\n", parts);
        }
    }
}
