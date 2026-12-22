using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Equip / unequip via shared wardrobe without modifying <see cref="EquipmentSystem"/> (§HS9).</summary>
    public static class EquipmentWardrobeEquipBridge
    {
        public static bool TryEquipFromWardrobe(string itemId, out string message)
        {
            message = string.Empty;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                message = "No item selected.";
                return false;
            }

            string id = itemId.Trim();
            EquipmentSystem eq = EquipmentSystem.Instance;
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            InventorySystem merchant = ResolveMerchantInventory();
            if (eq == null || wardrobe == null || merchant == null)
            {
                message = "Equipment or wardrobe unavailable.";
                return false;
            }

            if (!IsEquippableFromWardrobe(id, eq))
            {
                message = "Not equippable.";
                return false;
            }

            if (!wardrobe.TryWithdraw(id, 1))
            {
                message = "Not in shared wardrobe — craft (H) or deposit at home.";
                return false;
            }

            merchant.AddItem(id, 1);
            if (!eq.Equip(id))
            {
                merchant.RemoveItem(id, 1);
                wardrobe.TryDeposit(id, 1);
                message = "Could not equip.";
                return false;
            }

            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            message = "Equipped " + EquipmentPanelUiRules.FormatItemWithTier(id) + ".";
            FantasyMerchant.Equipment.EquipmentDurabilityStore.TransferWardrobe(id, false, true);
            return true;
        }

        public static bool TryUnequipToWardrobe(EquipmentSlot slot, out string message)
        {
            message = string.Empty;
            EquipmentSystem eq = EquipmentSystem.Instance;
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            InventorySystem merchant = ResolveMerchantInventory();
            if (eq == null || wardrobe == null || merchant == null)
            {
                message = "Equipment or wardrobe unavailable.";
                return false;
            }

            string equipped = eq.GetEquippedItemId(slot);
            if (string.IsNullOrWhiteSpace(equipped))
            {
                message = $"{slot} slot is empty.";
                return false;
            }

            string id = equipped.Trim();
            if (!eq.Unequip(slot))
            {
                message = "Could not unequip.";
                return false;
            }

            if (merchant.GetCount(id) > 0)
            {
                merchant.RemoveItem(id, 1);
            }

            if (!wardrobe.TryDeposit(id, 1))
            {
                merchant.AddItem(id, 1);
                message = "Wardrobe full — item returned to merchant stash.";
                return false;
            }

            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            message = "Unequipped → shared wardrobe.";
            FantasyMerchant.Equipment.EquipmentDurabilityStore.TransferWardrobe(id, true, true);
            return true;
        }

        private static bool IsEquippableFromWardrobe(string itemId, EquipmentSystem eq)
        {
            if (eq != null && eq.IsEquippable(itemId))
            {
                return true;
            }

            return WardrobeRules.CanAccept(itemId);
        }

        private static InventorySystem ResolveMerchantInventory()
        {
            return NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
        }
    }
}
