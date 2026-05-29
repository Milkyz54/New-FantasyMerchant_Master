using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Restores equipped weapon/armor after main save load without merchant-inventory staging.</summary>
    public static class EquipmentEquippedRestoreBridge
    {
        public static bool TryRestore(string weaponId, string armorId)
        {
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (eq == null)
            {
                return false;
            }

            string weapon = Normalize(weaponId);
            string armor = Normalize(armorId);
            if (string.IsNullOrEmpty(weapon) && string.IsNullOrEmpty(armor))
            {
                return false;
            }

            ClearSlotBonuses(eq, EquipmentSlot.Weapon);
            ClearSlotBonuses(eq, EquipmentSlot.Armor);
            eq.ApplyPersistenceEquippedState(weapon, armor);
            EquipmentUpgradeCombatBonusBridge.EnsureSubscribed();
            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            return true;
        }

        private static void ClearSlotBonuses(EquipmentSystem eq, EquipmentSlot slot)
        {
            string equipped = eq.GetEquippedItemId(slot);
            if (string.IsNullOrWhiteSpace(equipped))
            {
                return;
            }

            if (eq.TryGetBonuses(equipped, out int atk, out int def))
            {
                PlayerStats.Instance?.RemoveEquipmentBonus(atk, def);
            }
        }

        private static string Normalize(string itemId)
        {
            return string.IsNullOrWhiteSpace(itemId) ? null : itemId.Trim();
        }
    }
}
