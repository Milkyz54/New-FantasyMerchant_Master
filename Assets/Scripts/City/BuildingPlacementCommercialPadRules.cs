using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Commercial buildings should be placed on the right-hand CityIndoor pad only, with all of their ground and not just the middle.</summary>
    public static class BuildingPlacementCommercialPadRules
    {
        public static bool IsAllowedPlacementPosition(Vector3 worldPosition)
        {
            return CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(worldPosition);
        }

        public static bool HoldsWholePlot(Rect plot)
        {
            Rect pad = CityIndoorCommercialZoneLayoutRules.BuildingPad;
            return plot.xMin >= pad.xMin - BuildingRoom.Slack && plot.xMax <= pad.xMax + BuildingRoom.Slack
                && plot.yMin >= pad.yMin - BuildingRoom.Slack && plot.yMax <= pad.yMax + BuildingRoom.Slack;
        }
    }
}
