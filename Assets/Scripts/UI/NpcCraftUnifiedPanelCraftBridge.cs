using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Craft using hero bag (I) or merchant stash; deliver equipment to wardrobe (§HS9).
    /// Does not modify <see cref="FoodCraftRecipeSystem"/> / frozen inventory cores.
    /// </summary>
    public static class NpcCraftUnifiedPanelCraftBridge
    {
        public static bool CanCraftRecipe(string recipeId)
        {
            if (!TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe))
            {
                return false;
            }

            return HasAllInputs(recipe);
        }

        public static bool TryCraftRecipe(string recipeId, out string message)
        {
            message = string.Empty;
            if (!TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe))
            {
                message = "Recipe not found.";
                return false;
            }

            if (!HasAllInputs(recipe))
            {
                message = "Missing materials — check hero bag (I). Shift+W adds mats to hero + merchant.";
                return false;
            }

            // Only gear has the wardrobe to fall back on. Food and tools are used from the bag, so they need room there.
            if (!WardrobeRules.CanAccept(recipe.outputItemId) &&
                !NpcCraftFoodCraftHeroBagDeliverBridge.CanDeliverFoodOutput(recipe))
            {
                message = "Hero bag (I) is full — free a slot first.";
                return false;
            }

            if (!ConsumeInputs(recipe))
            {
                message = "Could not consume materials.";
                return false;
            }

            return DeliverOutput(recipe, out message);
        }

        private static bool TryGetRecipe(string recipeId, out FoodCraftRecipeJson recipe)
        {
            recipe = null;
            return FoodCraftRecipeLookupBridge.TryGetRecipe(recipeId, out recipe) && recipe != null;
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

                int need = Mathf.Max(1, row.qty);
                if (CountItem(row.itemId) < need)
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

                int need = Mathf.Max(1, row.qty);
                if (!TryRemoveItem(row.itemId, need))
                {
                    return false;
                }
            }

            return true;
        }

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

            if (NpcCraftFoodCraftRecipeRules.IsFoodRecipeId(recipe.id))
            {
                return NpcCraftFoodCraftHeroBagDeliverBridge.TryDeliverFoodOutput(recipe, out message);
            }

            string display = ItemDatabase.GetItemDisplayName(outId);
            if (WardrobeRules.CanAccept(outId))
            {
                if (TryAddToHeroBag(outId, outQty))
                {
                    FantasyMerchant.Equipment.EquipmentDurabilityStore.RegisterFresh(outId, outQty);
                    FantasyMerchant.Equipment.EquipmentDurabilitySaveBridge.CaptureAndSave();
                    message = $"Crafted {display} x{outQty} → hero bag (I). Press Q to equip.";
                    return true;
                }

                WardrobeSystem wardrobe = WardrobeSystem.Instance;
                if (wardrobe != null && wardrobe.TryDeposit(outId, outQty))
                {
                    FantasyMerchant.Equipment.EquipmentDurabilityStore.RegisterFresh(outId, outQty, wardrobe: true);
                    FantasyMerchant.Equipment.EquipmentDurabilitySaveBridge.CaptureAndSave();
                    message = $"Crafted {display} x{outQty} → home wardrobe (bag full).";
                    return true;
                }

                message = "Crafted but hero bag and home wardrobe are full.";
                return false;
            }

            if (TryAddToHeroBag(outId, outQty))
            {
                message = $"Crafted {display} x{outQty} → hero bag (I).";
                return true;
            }

            InventorySystem merchant = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
            if (merchant != null)
            {
                merchant.AddItem(outId, outQty);
                message = $"Crafted {display} x{outQty} → merchant stash.";
                return true;
            }

            message = "Crafted output could not be stored.";
            return false;
        }

        private static int CountItem(string itemId)
        {
            int total = 0;
            string id = itemId.Trim();
            InventorySystem merchant = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
            if (BossHeartItemRules.IsAnyHeartToken(id))
            {
                // V9 §26 H1: "BossHeart" in a recipe means a heart of any tier; bosses give HEART_T1–3.
                return BossHeartItemRules.CountAll(merchant)
                    + BossHeartItemRules.CountAllInHeroBag(HeroInventorySystem.Instance, HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId());
            }

            total += CountInHeroBag(id);
            if (merchant != null)
            {
                total += merchant.GetCount(id);
            }

            return total;
        }

        private static int CountInHeroBag(string itemId)
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null)
            {
                return 0;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            return hero.CountItem(heroId, itemId);
        }

        private static bool TryRemoveItem(string itemId, int quantity)
        {
            int remaining = quantity;
            string id = itemId.Trim();
            if (BossHeartItemRules.IsAnyHeartToken(id))
            {
                return TryRemoveHearts(quantity);
            }

            remaining -= TryRemoveFromHeroBag(id, remaining);
            if (remaining <= 0)
            {
                return true;
            }

            InventorySystem merchant = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
            if (merchant != null && merchant.RemoveItem(id, remaining))
            {
                return true;
            }

            return remaining <= 0;
        }

        // Lowest tier first, so a rare heart is never spent while a common one is there.
        private static bool TryRemoveHearts(int quantity)
        {
            if (CountItem(BossHeartItemRules.LegacyBossHeart) < quantity)
            {
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            InventorySystem merchant = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
            for (int i = 0; i < quantity; i++)
            {
                if (!BossHeartItemRules.TryConsumeOneLowest(HeroInventorySystem.Instance, heroId, merchant, out _))
                {
                    return false;
                }
            }

            return true;
        }

        private static int TryRemoveFromHeroBag(string itemId, int quantity)
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null || quantity <= 0)
            {
                return 0;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            int have = hero.CountItem(heroId, itemId);
            int take = Mathf.Min(have, quantity);
            if (take <= 0)
            {
                return 0;
            }

            return hero.TryRemoveItem(heroId, itemId, take) ? take : 0;
        }

        private static bool TryAddToHeroBag(string itemId, int quantity)
        {
            return HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(itemId, quantity);
        }

        public static int CountItemForExternalCraft(string itemId)
        {
            return CountItem(itemId);
        }

        public static bool TryRemoveItemForExternalCraft(string itemId, int quantity)
        {
            return TryRemoveItem(itemId, quantity);
        }
    }
}
