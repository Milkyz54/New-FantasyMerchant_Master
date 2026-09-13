using UnityEngine;

namespace FantasyMerchant.Utilities
{
    public static class UtilityBlueprintPlacementGateBridge
    {
        public static bool IsUtilityBuildingId(string buildingId)
        {
            return UtilityBlueprintRegistry.IsUtilityBuildingCode(buildingId);
        }

        public static bool TryPlaceUtilityBuilding(string buildingId, Vector3? worldSpawnPosition)
        {
            if (!BuildingPlacementSystem.CanPlaceUtilityBuilding(buildingId, out _))
            {
                return false;
            }

            if (UtilityBlueprintRegistry.IsBuilt(buildingId))
            {
                return false;
            }

            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            bool built = manager != null && manager.TryBuildUtilityStructure(buildingId, worldSpawnPosition);
            if (!built)
            {
                built = UtilityUbServicesRuntimeBridge.TryBuildStructure(buildingId);
            }

            if (!built)
            {
                return false;
            }

            MikChangShopInventoryBridge.TryConsumeBlueprintToken(buildingId);
            if (worldSpawnPosition.HasValue)
            {
                UtilityBuildingPlacementVisualBridge.SpawnPlacedMarker(buildingId, worldSpawnPosition.Value);
            }

            UtilityPlacedBuildingPlacementPersistBridge.NotifyPlaced(buildingId);
            UtilitiesManager.NotifyServiceChanged(null);
            return true;
        }
    }
}
