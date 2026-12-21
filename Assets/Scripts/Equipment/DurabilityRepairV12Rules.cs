using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Gold-only durability repair by upgrade level (DurabilityRepairData schema v2).</summary>
    public static class DurabilityRepairV12Rules
    {
        public static bool UsesSchemaV2()
        {
            DurabilityRepairRootJson data = HeroProgressionDataCatalog.DurabilityRepair;
            return data != null && data.schemaVersion >= 2
                && data.repairCostByUpgradeLevel != null
                && data.repairCostByUpgradeLevel.Length > 0;
        }

        public static int GetRepairGoldCost(int upgradeTier)
        {
            DurabilityRepairRootJson data = HeroProgressionDataCatalog.DurabilityRepair;
            if (!UsesSchemaV2())
            {
                return 0;
            }

            int tier = Mathf.Clamp(upgradeTier, 0, data.repairCostByUpgradeLevel.Length - 1);
            return Mathf.Max(0, data.repairCostByUpgradeLevel[tier]);
        }

        /// <summary>A farm tool has no upgrade level: ItemDB holds its flat price, 20 common and 60 rare (FarmEnhancement §1.3).</summary>
        public static int GetRepairGoldCost(string itemId, int upgradeTier)
        {
            return EquipmentDurabilityRules.TryGetFarmTool(itemId, out FantasyMerchant.Economy.ItemDbEntry tool)
                ? tool.repairCost
                : GetRepairGoldCost(upgradeTier);
        }

        public static bool IsGoldOnlyRepair()
        {
            DurabilityRepairRootJson data = HeroProgressionDataCatalog.DurabilityRepair;
            if (!UsesSchemaV2())
            {
                return false;
            }

            return string.Equals(data.repairMaterial, "Gold", System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
