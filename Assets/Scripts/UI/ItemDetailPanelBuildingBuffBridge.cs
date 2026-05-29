using System.Collections.Generic;
using FantasyMerchant.City;

namespace FantasyMerchant.UI
{
    /// <summary>Item detail — amusement city buff lines (P2).</summary>
    public static class ItemDetailPanelBuildingBuffBridge
    {
        public static void AppendCityBuffLines(string itemId, List<string> lines)
        {
            if (lines == null || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            BuildingDataCatalog.EnsureLoaded();
            if (!BuildingDataCatalog.TryGetBuilding(itemId.Trim(), out BuildingEntryJson building) ||
                building == null ||
                !IsAmusementCategory(building.category))
            {
                return;
            }

            BuildingCityBuffDetailRules.AppendDetailLines(itemId, lines);
        }

        private static bool IsAmusementCategory(string category)
        {
            return !string.IsNullOrWhiteSpace(category) &&
                category.Trim().Equals("Amusement", System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
