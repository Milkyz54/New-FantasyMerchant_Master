using System;

namespace FantasyMerchant.Economy
{
    /// <summary>[5a] §FE-4 farm fishing rod ItemDB ids (TL-FR01/02 — data layer).</summary>
    public static class FarmFishingRodItemDbRules
    {
        public const string CommonRodId = "FishingRod";
        public const string RareRodId = "RareFishingRod";

        public static bool IsFarmFishingRodItemId(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            return string.Equals(id, CommonRodId, StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, RareRodId, StringComparison.OrdinalIgnoreCase);
        }

        public static bool HasFarmToolMetadata(ItemDbEntry entry)
        {
            if (entry == null || !IsFarmFishingRodItemId(entry.id))
            {
                return false;
            }

            return string.Equals(entry.itemType, "FarmTool", StringComparison.OrdinalIgnoreCase)
                && string.Equals(entry.subType, "FishingRod", StringComparison.OrdinalIgnoreCase)
                && entry.maxDurability > 0
                && entry.repairCost > 0;
        }
    }
}
