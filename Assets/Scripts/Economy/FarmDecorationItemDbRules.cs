using System;

namespace FantasyMerchant.Economy
{
    /// <summary>[5a] §FE-5 farm decoration ItemDB ids (DC-* — data layer).</summary>
    public static class FarmDecorationItemDbRules
    {
        public const string Category = "farm_decoration";
        public const string RobinFarmDecorationShopTag = "RobinFarmDecorationShop";

        public static readonly string[] TierOneDocIds =
        {
            "DC-SP01", "DC-WP01", "DC-SF01", "DC-WF01", "DC-BW01", "DC-CW01", "DC-LT01"
        };

        public static bool IsFarmDecorationItemId(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return itemId.Trim().StartsWith("FarmDeco", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsTierOneBuyable(ItemDbEntry entry)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.docId))
            {
                return false;
            }

            string docId = entry.docId.Trim();
            for (int i = 0; i < TierOneDocIds.Length; i++)
            {
                if (string.Equals(TierOneDocIds[i], docId, StringComparison.OrdinalIgnoreCase))
                {
                    return entry.npcBuyPrice > 0
                        && string.Equals(entry.npcShopId?.Trim(), RobinFarmDecorationShopTag, StringComparison.OrdinalIgnoreCase);
                }
            }

            return false;
        }
    }
}
