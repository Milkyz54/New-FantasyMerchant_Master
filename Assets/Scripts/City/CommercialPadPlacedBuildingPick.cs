using UnityEngine;

namespace FantasyMerchant.City
{
    public sealed class CommercialPadPlacedBuildingPick
    {
        public bool IsUtility { get; private set; }
        public string BuildingId { get; private set; } = string.Empty;
        public string InstanceGuid { get; private set; } = string.Empty;
        public GameObject MarkerRoot { get; private set; }

        public static CommercialPadPlacedBuildingPick Utility(string buildingCode, GameObject marker)
        {
            return new CommercialPadPlacedBuildingPick
            {
                IsUtility = true,
                BuildingId = buildingCode ?? string.Empty,
                MarkerRoot = marker
            };
        }

        public static CommercialPadPlacedBuildingPick Commercial(string buildingId, string instanceGuid, GameObject marker)
        {
            return new CommercialPadPlacedBuildingPick
            {
                IsUtility = false,
                BuildingId = buildingId ?? string.Empty,
                InstanceGuid = instanceGuid ?? string.Empty,
                MarkerRoot = marker
            };
        }
    }
}
