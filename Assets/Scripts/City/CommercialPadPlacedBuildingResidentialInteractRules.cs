namespace FantasyMerchant.City
{
    /// <summary>Residential buildings on CityIndoor commercial pad — pick, store, detail panel.</summary>
    public static class CommercialPadPlacedBuildingResidentialInteractRules
    {
        public static bool IsResidentialPlacedBuilding(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def)
                && string.Equals(def.category, "Residential", System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsInteractiveOnCommercialPad(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            BuildingDataCatalog.EnsureLoaded();
            if (!BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def))
            {
                return false;
            }

            return string.Equals(def.category, "Residential", System.StringComparison.OrdinalIgnoreCase)
                || def.category is "Recovery" or "Production" or "Waste" or "RD"
                || CommercialPadPlacedBuildingVisualRules.IsCommercialPadBuffBuilding(def);
        }
    }
}
