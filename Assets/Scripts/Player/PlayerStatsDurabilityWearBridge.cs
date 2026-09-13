using FantasyMerchant.Equipment;

namespace FantasyMerchant.Player
{
    /// <summary>Body + head durability −1 when the player takes damage (§WC-D).</summary>
    public static class PlayerStatsDurabilityWearBridge
    {
        public static void NotifyPlayerDamaged()
        {
            EquipmentDurabilityCombatWearBridge.ApplyArmorHitWear();
            EquipmentDurabilityCombatWearBridge.ApplyHeadHitWear();
        }
    }
}
