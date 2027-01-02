using UnityEngine;

namespace FantasyMerchant.City
{
    public static class CommercialPadBuildingSystemStoreToBagBridge
    {
        public static bool TryStoreToBag(string buildingId, string instanceGuid, GameObject markerRoot)
        {
            if (string.IsNullOrWhiteSpace(buildingId)
                || !CommercialPadPlacedBuildingPickRules.IsStorableCommercialPadBuilding(buildingId)
                || string.IsNullOrWhiteSpace(instanceGuid))
            {
                return false;
            }

            BuildingSystem bs = Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
            if (bs == null || PlacedBuildingDemolishBridge.Timed(buildingId)
                || bs.IsPlacedDamaged(instanceGuid) || !bs.TryReturnPlacedToInventory(instanceGuid))
            {
                return false;
            }

            PlacedBuildingMarkerDestroyBridge.DestroyMarker(markerRoot);
            FantasyMerchant.Utilities.UtilityPlacedBuildingSaveBridge.CaptureAndSave();

            return true;
        }
    }
}
