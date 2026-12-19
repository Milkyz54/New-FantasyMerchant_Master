using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Applies tier bonus delta on top of base equipment stats without editing <see cref="EquipmentSystem"/>.</summary>
    public static class EquipmentUpgradeCombatBonusBridge
    {
        private static int appliedAttackExtra;
        private static int appliedDefenseExtra;
        private static PlayerStats appliedHero;
        private static bool subscribed;

        public static void EnsureSubscribed()
        {
            if (subscribed)
            {
                return;
            }

            subscribed = true;
            EquipmentSystem.OnEquipmentChanged += SyncEquippedTierBonuses;
            EquipmentUpgradeSystem.OnItemUpgraded += OnItemUpgraded;
        }

        private static void OnItemUpgraded(string itemId, int newTier)
        {
            SyncEquippedTierBonuses();
        }

        public static void SyncEquippedTierBonuses()
        {
            PlayerStats ps = PlayerStats.Instance;
            EquipmentSystem equip = EquipmentSystem.Instance;
            if (ps == null || equip == null)
            {
                return;
            }

            // Each scene has its own hero: what was added to the last one is not on this one to take back.
            if (!ReferenceEquals(appliedHero, ps))
            {
                appliedHero = ps;
                appliedAttackExtra = 0;
                appliedDefenseExtra = 0;
            }

            if (appliedAttackExtra != 0 || appliedDefenseExtra != 0)
            {
                ps.RemoveEquipmentBonus(appliedAttackExtra, appliedDefenseExtra);
                appliedAttackExtra = 0;
                appliedDefenseExtra = 0;
            }

            int atkExtra = 0;
            int defExtra = 0;
            AddEquippedDelta(equip.EquippedWeaponId, ref atkExtra, ref defExtra);
            AddEquippedDelta(equip.EquippedArmorId, ref atkExtra, ref defExtra);

            if (atkExtra != 0 || defExtra != 0)
            {
                ps.ApplyEquipmentBonus(atkExtra, defExtra);
                appliedAttackExtra = atkExtra;
                appliedDefenseExtra = defExtra;
            }
        }

        private static void AddEquippedDelta(string itemId, ref int atkExtra, ref int defExtra)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            EquipmentSystem equip = EquipmentSystem.Instance;
            if (equip == null || !equip.TryGetBonuses(itemId, out int baseAtk, out int baseDef))
            {
                return;
            }

            int tier = EquipmentUpgradeTierStore.GetTier(itemId);
            atkExtra += EquipmentUpgradeRules.ComputeBonusDelta(baseAtk, tier, useAttack: true);
            defExtra += EquipmentUpgradeRules.ComputeBonusDelta(baseDef, tier, useAttack: false);
        }

        public static void ResetForTests()
        {
            if (subscribed)
            {
                EquipmentSystem.OnEquipmentChanged -= SyncEquippedTierBonuses;
                EquipmentUpgradeSystem.OnItemUpgraded -= OnItemUpgraded;
                subscribed = false;
            }

            appliedHero = null;
            appliedAttackExtra = 0;
            appliedDefenseExtra = 0;
        }
    }
}
