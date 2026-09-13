using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Equipment upgrade rules schema v3 (WeaponCraft_ByHero v1.2).</summary>
    public static class EquipmentUpgradeDataV13Rules
    {
        public static bool UsesSchemaV3()
        {
            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            return data != null && data.schemaVersion >= 3;
        }

        public static int GetMaxTier()
        {
            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            return data != null && data.maxTier > 0 ? data.maxTier : 10;
        }

        public static bool CanUpgrade(int currentTier)
        {
            return currentTier >= 0 && currentTier < GetMaxTier();
        }

        public static int GetUpgradeCostGold(string itemId, int currentTier)
        {
            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            if (data == null || currentTier < 0)
            {
                return 0;
            }

            if (UsesSchemaV3() && data.upgradeCostByWeaponTier != null)
            {
                int[] tierCosts = ResolveCostRow(itemId);
                if (tierCosts != null && currentTier < tierCosts.Length)
                {
                    return Mathf.Max(0, tierCosts[currentTier]);
                }
            }

            if (data.upgradeCostGold != null && currentTier < data.upgradeCostGold.Length)
            {
                return Mathf.Max(0, data.upgradeCostGold[currentTier]);
            }

            return 0;
        }

        public static float GetSuccessRate(int currentTier)
        {
            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            if (data?.successRatePerTier == null || currentTier < 0 || currentTier >= data.successRatePerTier.Length)
            {
                return 1f;
            }

            return Mathf.Clamp01(data.successRatePerTier[currentTier]);
        }

        public static bool IsRiskTier(int currentTier)
        {
            return UsesSchemaV3() && currentTier >= 5;
        }

        public static int GetTierAfterFailure(int currentTier)
        {
            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            if (data == null || !data.tierRegressionOnFail || currentTier <= 0)
            {
                return currentTier;
            }

            int amount = Mathf.Max(1, data.tierRegressionAmount);
            return Mathf.Max(0, currentTier - amount);
        }

        private static int[] ResolveCostRow(string itemId)
        {
            EquipmentUpgradeRootJson data = HeroProgressionDataCatalog.EquipmentUpgrade;
            UpgradeCostByWeaponTierJson map = data?.upgradeCostByWeaponTier;
            if (map == null)
            {
                return null;
            }

            string rarity = ResolveWeaponRarity(itemId);
            switch (rarity)
            {
                case "Rare":
                    return map.Rare;
                case "Epic":
                    return map.Epic;
                case "Legendary":
                    return map.Legendary;
                default:
                    return map.Common;
            }
        }

        private static string ResolveWeaponRarity(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return "Common";
            }

            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) && entry != null
                && !string.IsNullOrWhiteSpace(entry.rarity))
            {
                return entry.rarity.Trim();
            }

            if (WeaponCraftByHeroCatalog.TryGetItem(itemId, out WeaponCraftByHeroItemJson wc) && wc != null
                && !string.IsNullOrWhiteSpace(wc.rarity))
            {
                return wc.rarity.Trim();
            }

            return "Common";
        }
    }
}
