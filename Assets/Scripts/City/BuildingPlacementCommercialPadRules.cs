using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Commercial buildings should be placed on the right-hand CityIndoor pad only.</summary>
    public static class BuildingPlacementCommercialPadRules
    {
        public static bool IsAllowedPlacementPosition(Vector3 worldPosition)
        {
            return CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(worldPosition);
        }
    }
}
