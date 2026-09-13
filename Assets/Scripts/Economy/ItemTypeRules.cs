using System;

namespace FantasyMerchant.Economy
{
    /// <summary>Maps ItemDB categories and known farm tool ids to <see cref="ItemType"/> / <see cref="FarmToolSubType"/>.</summary>
    public static class ItemTypeRules
    {
        public static ItemType ResolveItemType(ItemDbEntry entry)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.category))
            {
                return ItemType.Unknown;
            }

            string category = entry.category.Trim();
            if (string.Equals(category, "seed", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(category, "special_seed", StringComparison.OrdinalIgnoreCase))
            {
                return ItemType.Seed;
            }

            if (string.Equals(category, "tool", StringComparison.OrdinalIgnoreCase))
            {
                return ItemType.FarmTool;
            }

            if (string.Equals(category, "weapon", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(category, "armor", StringComparison.OrdinalIgnoreCase))
            {
                return ItemType.Equipment;
            }

            if (string.Equals(category, "consumable", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(category, "food", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(category, "meat", StringComparison.OrdinalIgnoreCase))
            {
                return ItemType.Consumable;
            }

            if (string.Equals(category, "mineral", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(category, "natural", StringComparison.OrdinalIgnoreCase))
            {
                return ItemType.Material;
            }

            return ItemType.Unknown;
        }

        public static bool TryGetFarmToolSubType(string itemId, out FarmToolSubType subType)
        {
            subType = FarmToolSubType.None;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            switch (itemId.Trim())
            {
                case "WateringCan":
                case "AutoWateringCan":
                case "RareWateringCan":
                    subType = FarmToolSubType.WateringCan;
                    return true;
                case "Shovel":
                case "RareShovel":
                    subType = FarmToolSubType.Shovel;
                    return true;
                case "Axe":
                case "RareAxe":
                    subType = FarmToolSubType.Axe;
                    return true;
                case "Sickle":
                case "RareSickle":
                    subType = FarmToolSubType.Sickle;
                    return true;
                case "Hoe":
                case "RareHoe":
                    subType = FarmToolSubType.Hoe;
                    return true;
                case "FishingRod":
                case "RareFishingRod":
                    subType = FarmToolSubType.FishingRod;
                    return true;
                default:
                    return false;
            }
        }
    }
}
