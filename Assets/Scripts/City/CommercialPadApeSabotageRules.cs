using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Loan-shark sabotage may only hit commercial-pad buildings (amusement + market hall).</summary>
    public static class CommercialPadApeSabotageRules
    {
        public static bool IsCommercialPadBuildingId(string buildingId)
        {
            return CommercialPadApeSabotageBuildingIdBridge.IsCommercialPadBuildingId(buildingId);
        }

        public static bool IsOnCommercialBuildingPad(Vector3 worldPosition)
        {
            return CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(worldPosition);
        }
    }
}
