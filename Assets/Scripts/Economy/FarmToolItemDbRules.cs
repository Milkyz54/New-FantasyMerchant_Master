using System;

namespace FantasyMerchant.Economy
{
    /// <summary>[5a] §FE-3 farm tool ItemDB ids, docIds, and metadata validation.</summary>
    public static class FarmToolItemDbRules
    {
        public const string WateringCanCommonId = "WateringCan";
        public const string WateringCanRareId = "RareWateringCan";
        public const string ShovelCommonId = "Shovel";
        public const string ShovelRareId = "RareShovel";
        public const string AxeCommonId = "Axe";
        public const string AxeRareId = "RareAxe";
        public const string SickleCommonId = "Sickle";
        public const string SickleRareId = "RareSickle";
        public const string HoeCommonId = "Hoe";
        public const string HoeRareId = "RareHoe";

        public static bool HasFarmToolMetadata(ItemDbEntry entry)
        {
            if (entry == null)
            {
                return false;
            }

            return string.Equals(entry.itemType, "FarmTool", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(entry.subType)
                && entry.maxDurability > 0
                && entry.repairCost > 0;
        }

        public static int ResolveMaxDurability(ItemDbEntry entry, int fallback = 100)
        {
            if (entry != null && entry.maxDurability > 0)
            {
                return entry.maxDurability;
            }

            return fallback;
        }
    }
}
