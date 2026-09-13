namespace FantasyMerchant.City
{
    /// <summary>Maps runtime CityIndoor commerce ids to CityBuildingSystem data ids for loan Ape sabotage.</summary>
    public static class CommercialPadApeSabotageBuildingIdBridge
    {
        public const string RuntimeMarketHallId = "CITY_MARKET_HALL";
        public const string DataMarketHallId = "MARKET_HALL";
        public const string AmusementParkId = "AMUSEMENT_PARK";

        public static bool IsCommercialPadBuildingId(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            string id = buildingId.Trim();
            return id == AmusementParkId
                || id == DataMarketHallId
                || id == RuntimeMarketHallId;
        }

        public static string ToDataBuildingId(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return string.Empty;
            }

            string id = buildingId.Trim();
            if (id == RuntimeMarketHallId)
            {
                return DataMarketHallId;
            }

            return id;
        }

        public static bool IsAlwaysVisibleCommerceTarget(CityBuilding building)
        {
            if (building == null)
            {
                return false;
            }

            if (string.Equals(building.gameObject.name, "CityMarketHall", System.StringComparison.Ordinal))
            {
                return true;
            }

            return IsCommercialPadBuildingId(building.BuildingId);
        }
    }
}
