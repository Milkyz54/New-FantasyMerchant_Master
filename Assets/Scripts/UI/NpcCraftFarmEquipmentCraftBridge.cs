using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>[5a] §FE-6 NPC craft for <see cref="FarmEquipmentCraftRecipeCatalog"/> recipes.</summary>
    public static class NpcCraftFarmEquipmentCraftBridge
    {
        public static bool CanCraftRecipe(string recipeId)
        {
            return FarmEquipmentCraftRecipeCatalog.TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe)
                && HasAllInputs(recipe);
        }

        public static bool TryCraftRecipe(string recipeId, out string message)
        {
            message = string.Empty;
            if (!FarmEquipmentCraftRecipeCatalog.TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe))
            {
                message = "Recipe not found.";
                return false;
            }

            if (!HasAllInputs(recipe))
            {
                message = "Missing materials — check hero bag (I).";
                return false;
            }

            if (!ConsumeInputs(recipe))
            {
                message = "Could not consume materials.";
                return false;
            }

            return DeliverOutput(recipe, out message);
        }

        private static bool HasAllInputs(FoodCraftRecipeJson recipe)
        {
            if (recipe?.inputs == null)
            {
                return false;
            }

            for (int i = 0; i < recipe.inputs.Length; i++)
            {
                FoodCraftInputJson row = recipe.inputs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    return false;
                }

                if (CountItem(row.itemId) < Mathf.Max(1, row.qty))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool ConsumeInputs(FoodCraftRecipeJson recipe)
        {
            for (int i = 0; i < recipe.inputs.Length; i++)
            {
                FoodCraftInputJson row = recipe.inputs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    return false;
                }

                if (!NpcCraftUnifiedPanelCraftBridge.TryRemoveItemForExternalCraft(
                        row.itemId, Mathf.Max(1, row.qty)))
                {
                    return false;
                }
            }

            return true;
        }

        private static int CountItem(string itemId) =>
            NpcCraftUnifiedPanelCraftBridge.CountItemForExternalCraft(itemId);

        private static bool DeliverOutput(FoodCraftRecipeJson recipe, out string message)
        {
            message = string.Empty;
            string outId = recipe.outputItemId?.Trim();
            int outQty = Mathf.Max(1, recipe.outputQty);
            if (string.IsNullOrWhiteSpace(outId))
            {
                message = "Invalid recipe output.";
                return false;
            }

            if (ItemDatabase.TryGetItem(outId, out ItemDbEntry entry))
            {
                int max = FarmToolItemDbRules.ResolveMaxDurability(entry);
                EquipmentDurabilityStore.SetCurrent(outId, max);
            }

            string display = ItemDatabase.GetItemDisplayName(outId);
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            if (hero != null && hero.TryAddItem(heroId, outId, outQty, 0))
            {
                message = $"Crafted {display} x{outQty} → hero bag (I).";
                return true;
            }

            message = "Crafted but hero bag is full.";
            return false;
        }
    }
}
