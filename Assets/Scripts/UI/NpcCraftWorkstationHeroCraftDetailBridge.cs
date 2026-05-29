using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Detail pane for hero weapon-craft recipes on <see cref="NpcCraftWorkstationPanel"/> (§WC-A).</summary>
    public static class NpcCraftWorkstationHeroCraftDetailBridge
    {
        public static bool TryShow(
            RectTransform root,
            Font font,
            string recipeId,
            System.Action onCraft,
            System.Action<string> setStatus)
        {
            if (!WeaponCraftByHeroCatalog.TryGetRecipe(recipeId, out WeaponCraftByHeroRecipeJson recipe)
                || recipe == null)
            {
                return false;
            }

            bool can = NpcCraftWeaponCraftByHeroCraftBridge.CanCraftRecipe(recipeId);
            string outId = recipe.outputItemId?.Trim() ?? recipeId;
            string title = ItemDatabase.GetItemDisplayName(outId);
            NpcCraftWorkstationDetailBridge.ShowHeroCraftRecipe(
                root, font, recipeId, title, BuildMaterialsLine(recipe), can, onCraft, setStatus);
            return true;
        }

        private static string BuildMaterialsLine(WeaponCraftByHeroRecipeJson recipe)
        {
            if (recipe?.inputs == null || recipe.inputs.Length == 0)
            {
                return "No materials";
            }

            var parts = new System.Collections.Generic.List<string>();
            for (int i = 0; i < recipe.inputs.Length; i++)
            {
                WeaponCraftByHeroInputJson row = recipe.inputs[i];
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
