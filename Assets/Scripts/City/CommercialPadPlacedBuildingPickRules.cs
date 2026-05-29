using FantasyMerchant.Utilities;

namespace FantasyMerchant.City
{
    public static class CommercialPadPlacedBuildingPickRules
    {
        public const string PlacedPrefix = "Placed_";

        public static bool TryParseMarkerName(string objectName, out string buildingId, out string instanceGuidSuffix)
        {
            buildingId = string.Empty;
            instanceGuidSuffix = string.Empty;
            if (string.IsNullOrWhiteSpace(objectName) || !objectName.StartsWith(PlacedPrefix, System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (UtilityBlueprintRegistry.IsUtilityBuildingCode(objectName.Substring(PlacedPrefix.Length)))
            {
                buildingId = objectName.Substring(PlacedPrefix.Length);
                return true;
            }

            string rest = objectName.Substring(PlacedPrefix.Length);
            int lastUnderscore = rest.LastIndexOf('_');
            if (lastUnderscore <= 0)
            {
                return false;
            }

            buildingId = rest.Substring(0, lastUnderscore);
            instanceGuidSuffix = rest.Substring(lastUnderscore + 1);
            return !string.IsNullOrWhiteSpace(buildingId);
        }

        public static bool IsStorableCommercialPadBuilding(string buildingId)
        {
            if (UtilityBlueprintRegistry.IsUtilityBuildingCode(buildingId))
            {
                return true;
            }

            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def)
                && CommercialPadPlacedBuildingVisualRules.IsCommercialPadBuffBuilding(def);
        }
    }
}
