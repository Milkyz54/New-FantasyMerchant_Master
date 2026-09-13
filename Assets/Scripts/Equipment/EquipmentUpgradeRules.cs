using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Pure upgrade rules from <see cref="HeroProgressionDataCatalog.EquipmentUpgrade"/> (§HS9).</summary>
    public static class EquipmentUpgradeRules
    {
        public static int GetMaxTier()
        {
            if (EquipmentUpgradeDataV13Rules.UsesSchemaV3())
            {
                return EquipmentUpgradeDataV13Rules.GetMaxTier();
            }

            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            return data != null && data.maxTier > 0 ? data.maxTier : 5;
        }

        public static bool CanUpgrade(int currentTier)
        {
            if (EquipmentUpgradeDataV13Rules.UsesSchemaV3())
            {
                return EquipmentUpgradeDataV13Rules.CanUpgrade(currentTier);
            }

            return currentTier >= 0 && currentTier < GetMaxTier();
        }

        /// <summary>Gold cost to advance from <paramref name="currentTier"/> to the next tier.</summary>
        public static int GetUpgradeCostGold(int currentTier)
        {
            return GetUpgradeCostGold(null, currentTier);
        }

        public static int GetUpgradeCostGold(string itemId, int currentTier)
        {
            if (EquipmentUpgradeDataV13Rules.UsesSchemaV3())
            {
                return EquipmentUpgradeDataV13Rules.GetUpgradeCostGold(itemId, currentTier);
            }

            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            if (data?.upgradeCostGold == null || currentTier < 0 || currentTier >= data.upgradeCostGold.Length)
            {
                return 0;
            }

            return Mathf.Max(0, data.upgradeCostGold[currentTier]);
        }

        public static int ComputeAttackBonus(int baseAttack, int tier)
        {
            return ScaleStat(baseAttack, tier, useAttack: true);
        }

        public static int ComputeDefenseBonus(int baseDefense, int tier)
        {
            return ScaleStat(baseDefense, tier, useAttack: false);
        }

        public static int ComputeBonusDelta(int baseStat, int tier, bool useAttack)
        {
            if (tier <= 0 || baseStat <= 0)
            {
                return 0;
            }

            int scaled = ScaleStat(baseStat, tier, useAttack);
            return Mathf.Max(0, scaled - baseStat);
        }

        public static string FormatTierSuffix(int tier)
        {
            return tier > 0 ? " +" + tier : string.Empty;
        }

        public static string FormatDisplayName(string baseName, int tier)
        {
            if (string.IsNullOrWhiteSpace(baseName))
            {
                return string.Empty;
            }

            return baseName.Trim() + FormatTierSuffix(tier);
        }

        private static int ScaleStat(int baseStat, int tier, bool useAttack)
        {
            if (baseStat <= 0 || tier <= 0)
            {
                return Mathf.Max(0, baseStat);
            }

            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            float[] mults = useAttack ? data?.atkMultPerTier : data?.defMultPerTier;
            if (mults == null || mults.Length == 0)
            {
                return Mathf.Max(0, baseStat);
            }

            float sum = 0f;
            int steps = Mathf.Min(tier, mults.Length);
            for (int i = 0; i < steps; i++)
            {
                sum += mults[i];
            }

            return Mathf.Max(0, Mathf.RoundToInt(baseStat * (1f + sum)));
        }
    }
}
