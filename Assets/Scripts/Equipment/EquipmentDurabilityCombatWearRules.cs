using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Wear amounts from DurabilityRepairData durabilityLossPerAction (§WC-D).</summary>
    public static class EquipmentDurabilityCombatWearRules
    {
        public static int GetWeaponAttackWear() => ResolveLoss(data => data == null ? 0 : data.weapon_attack, 1);

        public static int GetArmorHitWear() => ResolveLoss(data => data == null ? 0 : data.armor_hit, 1);

        public static int GetRingPassiveWear() => ResolveLoss(data => data == null ? 0 : data.ring_passive, 1);

        public static int GetRingDecayIntervalSeconds()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            DurabilityRepairRootJson root = HeroProgressionDataCatalog.DurabilityRepair;
            return root != null && root.ringDecayIntervalSeconds > 0
                ? root.ringDecayIntervalSeconds
                : 600;
        }

        private static int ResolveLoss(System.Func<DurabilityLossPerActionJson, int> pick, int fallback)
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            DurabilityLossPerActionJson loss = HeroProgressionDataCatalog.DurabilityRepair?.durabilityLossPerAction;
            int value = pick(loss);
            return Mathf.Max(0, value > 0 ? value : fallback);
        }
    }
}
