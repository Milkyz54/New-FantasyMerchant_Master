using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;

namespace FantasyMerchant.Economy
{
    /// <summary>§13 seasonal NPC purchase availability.</summary>
    public static class SeasonalNpcShopItemGate
    {
        public const string FungicideItemId = "TL002";

        public static bool IsAvailableForPurchase(string itemId, SeasonType season)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return true;
            }

            if (string.Equals(itemId.Trim(), FungicideItemId, System.StringComparison.OrdinalIgnoreCase))
            {
                return season == SeasonType.Rainy;
            }

            return true;
        }

        public static void FilterMerchantInventory(List<ItemDbEntry> entries)
        {
            if (entries == null || entries.Count == 0)
            {
                return;
            }

            SeasonType season = SeasonalPriceRules.ResolveCurrentSeason();
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                ItemDbEntry entry = entries[i];
                if (entry == null || !IsAvailableForPurchase(entry.id, season))
                {
                    entries.RemoveAt(i);
                }
            }
        }
    }
}
