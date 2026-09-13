using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>NPC craft for <see cref="WeaponCraftByHeroCatalog"/> recipes (WeaponCraft v1.3).</summary>
    public static class NpcCraftWeaponCraftByHeroCraftBridge
    {
        public static bool CanCraftRecipe(string recipeId)
        {
            if (!WeaponCraftByHeroCatalog.TryGetRecipe(recipeId, out WeaponCraftByHeroRecipeJson recipe))
            {
                return false;
            }

            return HasAllInputs(recipe);
        }

        public static bool TryCraftRecipe(string recipeId, out string message)
        {
            message = string.Empty;
            if (!WeaponCraftByHeroCatalog.TryGetRecipe(recipeId, out WeaponCraftByHeroRecipeJson recipe))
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

        private static bool HasAllInputs(WeaponCraftByHeroRecipeJson recipe)
        {
            if (recipe?.inputs == null)
            {
                return false;
            }

            for (int i = 0; i < recipe.inputs.Length; i++)
            {
                WeaponCraftByHeroInputJson row = recipe.inputs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    return false;
                }

                int need = Mathf.Max(1, row.qty);
                if (CountItem(row.itemId) < need)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool ConsumeInputs(WeaponCraftByHeroRecipeJson recipe)
        {
            for (int i = 0; i < recipe.inputs.Length; i++)
            {
                WeaponCraftByHeroInputJson row = recipe.inputs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    return false;
                }

                int need = Mathf.Max(1, row.qty);
                if (!NpcCraftUnifiedPanelCraftBridge.TryRemoveItemForExternalCraft(row.itemId, need))
                {
                    return false;
                }
            }

            return true;
        }

        private static int CountItem(string itemId)
        {
            return NpcCraftUnifiedPanelCraftBridge.CountItemForExternalCraft(itemId);
        }

        private static bool DeliverOutput(WeaponCraftByHeroRecipeJson recipe, out string message)
        {
            message = string.Empty;
            string outId = recipe.outputItemId?.Trim();
            int outQty = Mathf.Max(1, recipe.outputQty);
            if (string.IsNullOrWhiteSpace(outId))
            {
                message = "Invalid recipe output.";
                return false;
            }

            EquipmentDurabilityStore.SetCurrent(outId, EquipmentDurabilityRules.DefaultMaxDurability);
            EquipmentUpgradeTierStore.SetTier(outId, 0);

            string display = ItemDatabase.GetItemDisplayName(outId);
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            if (hero != null && hero.TryAddItem(heroId, outId, outQty, 0))
            {
                message = $"Crafted {display} x{outQty} → hero bag (I). Press Q to equip.";
                return true;
            }

            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (wardrobe != null && wardrobe.TryDeposit(outId, outQty))
            {
                message = $"Crafted {display} x{outQty} → home wardrobe.";
                return true;
            }

            message = "Crafted but storage is full.";
            return false;
        }
    }
}
