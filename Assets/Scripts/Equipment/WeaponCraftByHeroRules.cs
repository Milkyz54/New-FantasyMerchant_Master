using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Equipment
{
    /// <summary>Hero-lock and slot rules for WeaponCraft_ByHero v1.3.</summary>
    public static class WeaponCraftByHeroRules
    {
        public static bool IsWeaponCraftRecipeId(string recipeId)
        {
            return !string.IsNullOrWhiteSpace(recipeId)
                && recipeId.Trim().StartsWith("WC_", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsFiveSlotCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return false;
            }

            string c = category.Trim();
            return string.Equals(c, "weapon", StringComparison.OrdinalIgnoreCase)
                || string.Equals(c, "armor", StringComparison.OrdinalIgnoreCase)
                || string.Equals(c, "head", StringComparison.OrdinalIgnoreCase)
                || string.Equals(c, "ring", StringComparison.OrdinalIgnoreCase);
        }

        public static bool TryResolveFiveSlotKind(string itemId, out EquipmentFiveSlotKind slot)
        {
            slot = EquipmentFiveSlotKind.Weapon;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) && entry != null
                && TryCategoryToSlot(entry.category, null, out slot))
            {
                return true;
            }

            WeaponCraftByHeroCatalog.EnsureLoaded();
            if (!WeaponCraftByHeroCatalog.TryGetItem(itemId, out WeaponCraftByHeroItemJson wc) || wc == null)
            {
                return false;
            }

            return TryCategoryToSlot(wc.category, wc.equipSlot, out slot);
        }

        public static bool CanHeroEquip(string itemId, string heroId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            if (!TryResolveFiveSlotKind(id, out EquipmentFiveSlotKind slot))
            {
                return false;
            }

            string[] locks = WeaponCraftByHeroEquipLockRules.ResolveHeroLockList(id);
            if (locks == null || locks.Length == 0)
            {
                return true;
            }

            string hid = string.IsNullOrWhiteSpace(heroId) ? HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId() : heroId.Trim();
            for (int i = 0; i < locks.Length; i++)
            {
                if (string.Equals(locks[i], hid, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryCategoryToSlot(string category, string equipSlot, out EquipmentFiveSlotKind slot)
        {
            slot = EquipmentFiveSlotKind.Weapon;
            if (string.IsNullOrWhiteSpace(category))
            {
                return false;
            }

            string c = category.Trim();
            if (string.Equals(c, "weapon", StringComparison.OrdinalIgnoreCase))
            {
                slot = EquipmentFiveSlotKind.Weapon;
                return true;
            }

            if (string.Equals(c, "head", StringComparison.OrdinalIgnoreCase)
                || string.Equals(equipSlot, "Head", StringComparison.OrdinalIgnoreCase))
            {
                slot = EquipmentFiveSlotKind.Head;
                return true;
            }

            if (string.Equals(c, "ring", StringComparison.OrdinalIgnoreCase))
            {
                slot = EquipmentFiveSlotKind.RingLeft;
                return true;
            }

            if (string.Equals(c, "armor", StringComparison.OrdinalIgnoreCase))
            {
                slot = EquipmentFiveSlotKind.Body;
                return true;
            }

            return false;
        }
    }
}
