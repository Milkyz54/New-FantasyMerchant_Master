using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>
    /// Makes the DEF of worn body armor and helmets lower the damage the hero takes.
    /// Owner decision 2026-12-19: damage × 100 / (100 + DEF), and broken gear (durability 0) protects nothing
    /// (WeaponCraft_ByHero §Durability). The Q panel reads <see cref="GetWornDefense"/> too, so the number on
    /// screen is the number that counts.
    /// </summary>
    public static class EquipmentDefenseDamageBridge
    {
        private const float DefaultHalfDamageAt = 100f;

        private static float carriedFraction;

        /// <summary>Tests that need an exact hit, whatever helmet this machine's save is wearing.</summary>
        public static bool IgnoreWornGearForTests { get; set; }

        /// <summary>
        /// Hits are whole numbers and a slime does only 5, so rounding each one would erase thin armor.
        /// The fraction is kept for the next hit instead.
        /// </summary>
        public static int ApplyReduction(int damage)
        {
            int defense = GetWornDefense();
            if (damage <= 0 || defense <= 0)
            {
                return damage;
            }

            float exact = ReduceDamage(damage, defense) + carriedFraction;
            int dealt = Mathf.FloorToInt(exact + 0.0001f);
            carriedFraction = Mathf.Max(0f, exact - dealt);
            return dealt;
        }

        /// <summary>Exact damage left after <paramref name="defense"/>; never reaches zero however high DEF goes.</summary>
        public static float ReduceDamage(float damage, int defense)
        {
            float halfDamageAt = ResolveHalfDamageAt();
            return damage * halfDamageAt / (halfDamageAt + Mathf.Max(0, defense));
        }

        /// <summary>Body armor plus the active hero's helmet, upgrades included, broken pieces left out.</summary>
        public static int GetWornDefense()
        {
            EquipmentSystem gear = EquipmentSystem.Instance;
            if (gear == null || IgnoreWornGearForTests)
            {
                return 0;
            }

            string helmet = HeroFiveSlotEquipmentStore.GetEquipped(
                HeroFiveSlotEquipmentStore.ResolveActiveHeroId(), EquipmentFiveSlotKind.Head);
            return GetPieceDefense(gear.EquippedArmorId) + GetPieceDefense(helmet);
        }

        /// <summary><see cref="EquipmentSystem"/> knows weapons and body armor only; this adds helmets.</summary>
        public static bool TryGetBonuses(string itemId, out int attack, out int defense)
        {
            attack = 0;
            defense = 0;
            EquipmentSystem gear = EquipmentSystem.Instance;
            if (gear == null)
            {
                return false;
            }

            if (gear.TryGetBonuses(itemId, out attack, out defense))
            {
                return true;
            }

            if (!WeaponCraftByHeroRules.TryResolveFiveSlotKind(itemId, out EquipmentFiveSlotKind slot)
                || slot != EquipmentFiveSlotKind.Head
                || !WeaponCraftByHeroCatalog.TryGetItem(itemId, out WeaponCraftByHeroItemJson helmet))
            {
                return false;
            }

            defense = Mathf.Max(0, helmet.defenseBonus);
            return true;
        }

        private static int GetPieceDefense(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId)
                || EquipmentDurabilityStore.GetCurrent(itemId) <= 0
                || !TryGetBonuses(itemId, out _, out int defense))
            {
                return 0;
            }

            return EquipmentUpgradeRules.ComputeDefenseBonus(defense, EquipmentUpgradeTierStore.GetTier(itemId));
        }

        private static float ResolveHalfDamageAt()
        {
            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            return data != null && data.defenseHalfDamageAt > 0 ? data.defenseHalfDamageAt : DefaultHalfDamageAt;
        }

        public static void ResetForTests()
        {
            carriedFraction = 0f;
            IgnoreWornGearForTests = false;
        }
    }
}
