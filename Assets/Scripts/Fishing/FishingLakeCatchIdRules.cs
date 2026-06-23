using System;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Fishing
{
    /// <summary>B-8b: map legacy Lake roll ids (fish_*) to [5a] FE-2 catch ids (FI-CM01/RA01/LE01).</summary>
    public static class FishingLakeCatchIdRules
    {
        public static string MapLakeRollToFarmCatchId(string lakeFishItemId)
        {
            if (string.IsNullOrWhiteSpace(lakeFishItemId))
            {
                return FarmCatchFishItemRules.CommonFishId;
            }

            string id = lakeFishItemId.Trim();
            if (string.Equals(id, "fish_red", StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, "fish_carp", StringComparison.OrdinalIgnoreCase))
            {
                return FarmCatchFishItemRules.CommonFishId;
            }

            if (string.Equals(id, "fish_gold", StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, "fish_marlin", StringComparison.OrdinalIgnoreCase))
            {
                return FarmCatchFishItemRules.RareFishId;
            }

            if (string.Equals(id, "fish_dragon", StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, "fish_sword", StringComparison.OrdinalIgnoreCase))
            {
                return FarmCatchFishItemRules.LegendaryFishId;
            }

            if (FarmCatchFishItemRules.IsFarmCatchFishItemId(id))
            {
                return id;
            }

            return FarmCatchFishItemRules.CommonFishId;
        }
    }
}
