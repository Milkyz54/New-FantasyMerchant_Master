using System;

namespace FantasyMerchant.Economy
{
    /// <summary>[5a] §FE-2 farm catch fish ids (TL-FR01/02 drop table — data layer).</summary>
    public static class FarmCatchFishItemRules
    {
        public const string CommonFishId = "CatchFishCommon";
        public const string RareFishId = "CatchFishRare";
        public const string LegendaryFishId = "CatchFishLegendary";

        public static bool IsFarmCatchFishItemId(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            return string.Equals(id, CommonFishId, StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, RareFishId, StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, LegendaryFishId, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>FI-CM01: category fish + edible (+20 HP) — dual Fish/Consumable for craft/eat paths.</summary>
        public static bool IsEdibleCatchFish(ItemDbEntry entry)
        {
            if (entry == null || !IsFarmCatchFishItemId(entry.id))
            {
                return false;
            }

            return string.Equals(entry.category, "fish", StringComparison.OrdinalIgnoreCase)
                && entry.hpBonus > 0;
        }

        /// <summary>FI-LE01: sell-only legendary catch (no HP/stamina bonus).</summary>
        public static bool IsSellOnlyCatchFish(ItemDbEntry entry)
        {
            if (entry == null || !string.Equals(entry.docId, "FI-LE01", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return entry.hpBonus <= 0 && entry.staminaBonus <= 0;
        }
    }
}
