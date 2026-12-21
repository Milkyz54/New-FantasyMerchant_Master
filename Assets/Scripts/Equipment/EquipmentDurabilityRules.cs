using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Durability + repair tier rules from <see cref="HeroProgressionDataCatalog.DurabilityRepair"/> (§HS9b).</summary>
    public static class EquipmentDurabilityRules
    {
        public const int DefaultMaxDurability = 100;
        public const string IronOreItemId = "IronOre";
        public const string StoneOreItemId = "StoneOre";

        /// <summary>Everything worn lasts 100; a farm tool brings its own number (100 common, 200 rare).</summary>
        public static int GetMaxDurability(string itemId)
        {
            return TryGetFarmTool(itemId, out ItemDbEntry tool) ? tool.maxDurability : DefaultMaxDurability;
        }

        /// <summary>A hand tool of the farm or the lake. It is never worn, so the wardrobe knows nothing of it.</summary>
        public static bool TryGetFarmTool(string itemId, out ItemDbEntry tool)
        {
            tool = null;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            ItemDatabase.EnsureLoaded();
            return ItemDatabase.TryGetItem(itemId, out tool) && FarmToolItemDbRules.HasFarmToolMetadata(tool);
        }

        public static int ComputeDamagePercent(int current, int max)
        {
            if (max <= 0)
            {
                return 0;
            }

            int clamped = Mathf.Clamp(current, 0, max);
            if (clamped >= max)
            {
                return 0;
            }

            float missing = max - clamped;
            return Mathf.Clamp(Mathf.CeilToInt(missing / max * 100f), 1, 100);
        }

        public static bool TryGetRepairTier(int damagePercent, out DurabilityRepairTierJson tier)
        {
            tier = null;
            DurabilityRepairRootJson data = HeroProgressionDataCatalog.DurabilityRepair;
            if (data?.repairTiers == null || damagePercent <= 0)
            {
                return false;
            }

            for (int i = 0; i < data.repairTiers.Length; i++)
            {
                DurabilityRepairTierJson row = data.repairTiers[i];
                if (row == null)
                {
                    continue;
                }

                if (damagePercent >= row.damageMinPct && damagePercent <= row.damageMaxPct)
                {
                    tier = row;
                    return true;
                }
            }

            return false;
        }

        public static bool IsRepairableEquipment(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (!WardrobeRules.CanAccept(itemId))
            {
                return TryGetFarmTool(itemId, out _);
            }

            DurabilityRepairRootJson data = HeroProgressionDataCatalog.DurabilityRepair;
            if (data?.allowedItemTypes == null || data.allowedItemTypes.Length == 0)
            {
                return true;
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null)
            {
                return true;
            }

            string cat = (entry.category ?? string.Empty).Trim().ToLowerInvariant();
            for (int i = 0; i < data.allowedItemTypes.Length; i++)
            {
                string allowed = data.allowedItemTypes[i];
                if (string.IsNullOrWhiteSpace(allowed))
                {
                    continue;
                }

                if (cat == allowed.Trim().ToLowerInvariant())
                {
                    return true;
                }
            }

            return false;
        }
    }
}
