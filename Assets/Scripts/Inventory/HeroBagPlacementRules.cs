using System;
using FantasyMerchant.City;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Inventory
{
    /// <summary>Whether a hero-bag item can enter free-place building mode (plots, structures, amusement).</summary>
    public static class HeroBagPlacementRules
    {
        public static bool IsPlaceEligible(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId, out ItemDbEntry e) && e != null
                && string.Equals(e.category, "building", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(itemId, out _);
        }
    }
}
