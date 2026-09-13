using FantasyMerchant.Equipment;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Weapon durability −1 when a player attack connects (§WC-D).</summary>
    public static class PlayerCombatDurabilityWearBridge
    {
        public static void NotifyWeaponAttackConnected()
        {
            EquipmentDurabilityCombatWearBridge.ApplyWeaponAttackWear();
        }
    }
}
