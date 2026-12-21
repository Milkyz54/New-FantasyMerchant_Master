using FantasyMerchant.Economy;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-2b: pure rule for which items count as an equippable farm tool. Derived from the gather
    /// specs so a tool is equippable exactly when some node kind requires it (Axe / Shovel / Sickle /
    /// Hoe). WateringCan is equippable for the active world-tile watering loop (C-2).
    /// </summary>
    public static class FarmToolEquipRules
    {
        public const string WateringCanToolId = "WateringCan";

        public static bool IsEquippableFarmTool(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string trimmed = itemId.Trim();
            if (WateringCanToolRules.IsWateringCanItemId(trimmed))
            {
                return true;
            }

            if (FarmFishingRodItemDbRules.IsFarmFishingRodItemId(trimmed))
            {
                return true;
            }

            foreach (FarmGatherKind kind in System.Enum.GetValues(typeof(FarmGatherKind)))
            {
                if (IsSameTool(trimmed, FarmGatherRules.GetSpec(kind).RequiredToolId))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>A rare axe is an axe: the work asks for the common tool, and the subtype says what counts as one.</summary>
        public static bool IsSameTool(string itemId, string requiredToolId)
        {
            if (string.IsNullOrWhiteSpace(itemId) || string.IsNullOrWhiteSpace(requiredToolId))
            {
                return false;
            }

            return ItemTypeRules.TryGetFarmToolSubType(itemId, out FarmToolSubType held)
                && ItemTypeRules.TryGetFarmToolSubType(requiredToolId, out FarmToolSubType asked)
                    ? held == asked
                    : string.Equals(itemId.Trim(), requiredToolId.Trim(), System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
