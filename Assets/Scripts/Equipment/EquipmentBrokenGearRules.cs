using FantasyMerchant.Economy;

namespace FantasyMerchant.Equipment
{
    /// <summary>
    /// "Durability = 0: the item cannot be used, it is not lost, repair it first" (WeaponCraft_ByHero §Durability).
    /// A worn weapon's attack is added to the hero once, when it is put on; this is the part of it that a
    /// broken weapon has to give back for as long as it is broken.
    /// </summary>
    public static class EquipmentBrokenGearRules
    {
        public static bool IsBroken(string itemId)
        {
            return !string.IsNullOrWhiteSpace(itemId) && EquipmentDurabilityStore.GetCurrent(itemId) <= 0;
        }

        public static int GetAttackOfBrokenWornGear()
        {
            EquipmentSystem gear = EquipmentSystem.Instance;
            return gear == null
                ? 0
                : AttackIfBroken(gear, gear.EquippedWeaponId) + AttackIfBroken(gear, gear.EquippedArmorId);
        }

        private static int AttackIfBroken(EquipmentSystem gear, string itemId)
        {
            return IsBroken(itemId) && gear.TryGetBonuses(itemId, out int attack, out _)
                ? EquipmentUpgradeRules.ComputeAttackBonus(attack, EquipmentUpgradeTierStore.GetTier(itemId))
                : 0;
        }
    }
}
