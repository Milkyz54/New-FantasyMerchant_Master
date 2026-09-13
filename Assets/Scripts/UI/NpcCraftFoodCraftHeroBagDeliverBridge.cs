using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Food craft output → active hero bag (I) only — no merchant fallback (§FC-B).</summary>
    public static class NpcCraftFoodCraftHeroBagDeliverBridge
    {
        public static bool CanDeliverFoodOutput(FoodCraftRecipeJson recipe)
        {
            if (recipe == null || string.IsNullOrWhiteSpace(recipe.outputItemId))
            {
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            return HeroInventoryBagSpaceRules.CanFit(
                heroId, recipe.outputItemId.Trim(), UnityEngine.Mathf.Max(1, recipe.outputQty));
        }

        public static bool TryDeliverFoodOutput(FoodCraftRecipeJson recipe, out string message)
        {
            message = string.Empty;
            if (recipe == null)
            {
                message = "Invalid recipe.";
                return false;
            }

            string outId = recipe.outputItemId?.Trim();
            int outQty = Mathf.Max(1, recipe.outputQty);
            if (string.IsNullOrWhiteSpace(outId))
            {
                message = "Invalid recipe output.";
                return false;
            }

            string display = ItemDatabase.GetItemDisplayName(outId);
            if (HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(outId, outQty))
            {
                message = $"Crafted {display} x{outQty} → hero bag (I).";
                return true;
            }

            message = "Hero bag (I) is full — free a slot first.";
            return false;
        }
    }
}
