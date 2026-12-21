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

            if (string.Equals(id, "fish_gold", StringComparison.OrdinalIgnoreCase))
            {
                return FarmCatchFishItemRules.RareFishId;
            }

            // FoodCraft_BuffSystem_v1_0: "เนื้อปลาแซลมอน | ตกปลา (Fishing) | Rare". Nothing gave it, so four foods
            // could never be made; the rarer of the two rare rolls (6% of catches) is the salmon.
            if (string.Equals(id, "fish_marlin", StringComparison.OrdinalIgnoreCase))
            {
                return "SalmonMeat";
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
