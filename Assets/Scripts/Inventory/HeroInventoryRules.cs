using System;
using FantasyMerchant.City;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Inventory
{
    public static class HeroInventoryRules
    {
        public const int SlotsPerHero = 20;

        public static bool IsEquipmentCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return false;
            }

            string c = category.Trim();
            return string.Equals(c, "weapon", StringComparison.OrdinalIgnoreCase)
                || string.Equals(c, "armor", StringComparison.OrdinalIgnoreCase)
                || string.Equals(c, "head", StringComparison.OrdinalIgnoreCase)
                || string.Equals(c, "ring", StringComparison.OrdinalIgnoreCase);
        }

        public static bool CanAcceptInHeroBag(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) && entry != null)
            {
                return true;
            }

            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(itemId, out _);
        }
    }
}
