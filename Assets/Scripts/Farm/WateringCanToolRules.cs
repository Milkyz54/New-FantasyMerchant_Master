using System;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Farm
{
    /// <summary>B-1a: common + rare watering-can ids for equip, active water, and well refill.</summary>
    public static class WateringCanToolRules
    {
        public static bool IsWateringCanItemId(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            return string.Equals(id, FarmToolItemDbRules.WateringCanCommonId, StringComparison.OrdinalIgnoreCase)
                || string.Equals(id, FarmToolItemDbRules.WateringCanRareId, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsRareWateringCanItemId(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return string.Equals(itemId.Trim(), FarmToolItemDbRules.WateringCanRareId, StringComparison.OrdinalIgnoreCase);
        }

        public const int WaterDurabilityCost = 1;

        /// <summary>The can the hero waters with: the one in hand, or else the better one in the bag.</summary>
        public static string CanInUse()
        {
            string held = FarmToolSystem.ResolveEquippedToolId();
            if (IsWateringCanItemId(held)) return held.Trim();
            return FarmPlotHeroBagBridge.CountItem(FarmToolItemDbRules.WateringCanRareId) > 0 ? FarmToolItemDbRules.WateringCanRareId : FarmToolItemDbRules.WateringCanCommonId;
        }

        public static bool HeroBagOwnsAnyWateringCan()
        {
            return FarmPlotHeroBagBridge.CountItem(FarmToolItemDbRules.WateringCanCommonId) > 0
                || FarmPlotHeroBagBridge.CountItem(FarmToolItemDbRules.WateringCanRareId) > 0;
        }
    }
}
