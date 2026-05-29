using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    public static class UtilityPlacedBuildingStoreToBagBridge
    {
        public static bool TryStoreToBag(string buildingCode, GameObject markerRoot)
        {
            if (string.IsNullOrWhiteSpace(buildingCode)
                || !UtilityBlueprintRegistry.IsUtilityBuildingCode(buildingCode))
            {
                return false;
            }

            string code = buildingCode.Trim();
            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            UtilityService service = manager != null ? manager.GetServiceByBuildingCode(code) : null;
            service ??= UtilityUbServicesRuntimeBridge.GetService(code);
            if (service != null && service.Tier >= 1)
            {
                service.SetTierForTesting(0);
            }

            UtilityBlueprintRegistry.UnmarkBuilt(code);
            MikChangShopInventoryBridge.GrantBlueprintToken(code);

            PlacedBuildingMarkerDestroyBridge.DestroyMarker(markerRoot);

            UtilityPlacedBuildingSaveBridge.CaptureAndSave();
            return true;
        }
    }
}
