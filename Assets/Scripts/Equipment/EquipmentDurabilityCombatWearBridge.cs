using FantasyMerchant.Economy;

namespace FantasyMerchant.Equipment
{
    /// <summary>Apply combat durability wear to equipped five-slot gear (§WC-D).</summary>
    public static class EquipmentDurabilityCombatWearBridge
    {
        public static void ApplyWeaponAttackWear()
        {
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (eq == null)
            {
                return;
            }

            ApplyWearToItem(eq.EquippedWeaponId, EquipmentDurabilityCombatWearRules.GetWeaponAttackWear());
        }

        public static void ApplyArmorHitWear()
        {
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (eq == null)
            {
                return;
            }

            ApplyWearToItem(eq.EquippedArmorId, EquipmentDurabilityCombatWearRules.GetArmorHitWear());
        }

        public static void ApplyHeadHitWear()
        {
            string heroId = HeroFiveSlotEquipmentStore.ResolveActiveHeroId();
            ApplyWearToItem(
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.Head),
                EquipmentDurabilityCombatWearRules.GetArmorHitWear());
        }

        public static void ApplyRingPassiveWear()
        {
            string heroId = HeroFiveSlotEquipmentStore.ResolveActiveHeroId();
            int wear = EquipmentDurabilityCombatWearRules.GetRingPassiveWear();
            if (wear <= 0)
            {
                return;
            }

            ApplyWearToItem(
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingLeft), wear);
            ApplyWearToItem(
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingRight), wear);
        }

        private static void ApplyWearToItem(string itemId, int amount)
        {
            if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            {
                return;
            }

            string id = itemId.Trim();
            if (!EquipmentDurabilityRules.IsRepairableEquipment(id))
            {
                return;
            }

            EquipmentDurabilityStore.ApplyWear(id, amount);
            EquipmentDurabilitySaveBridge.CaptureAndSave();
        }
    }
}
