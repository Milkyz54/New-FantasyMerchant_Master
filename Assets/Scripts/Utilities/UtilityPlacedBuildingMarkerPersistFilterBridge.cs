using System;
using System.Collections.Generic;

namespace FantasyMerchant.Utilities
{
    /// <summary>Drops utility marker snapshots when the blueprint was stored back to bag (not built on pad).</summary>
    public static class UtilityPlacedBuildingMarkerPersistFilterBridge
    {
        public static UtilityPlacedBuildingSaveBridge.MarkerSnapshot[] FilterForPersist(
            UtilityPlacedBuildingSaveBridge.MarkerSnapshot[] markers)
        {
            if (markers == null || markers.Length == 0)
            {
                return Array.Empty<UtilityPlacedBuildingSaveBridge.MarkerSnapshot>();
            }

            List<UtilityPlacedBuildingSaveBridge.MarkerSnapshot> kept =
                new List<UtilityPlacedBuildingSaveBridge.MarkerSnapshot>(markers.Length);
            for (int i = 0; i < markers.Length; i++)
            {
                UtilityPlacedBuildingSaveBridge.MarkerSnapshot marker = markers[i];
                if (marker == null || string.IsNullOrWhiteSpace(marker.buildingCode))
                {
                    continue;
                }

                string code = marker.buildingCode.Trim();
                if (UtilityBlueprintRegistry.IsUtilityBuildingCode(code)
                    && !UtilityBlueprintRegistry.IsBuilt(code))
                {
                    continue;
                }

                kept.Add(marker);
            }

            return kept.ToArray();
        }

        public static bool ShouldRestoreMarker(UtilityPlacedBuildingSaveBridge.MarkerSnapshot marker)
        {
            if (marker == null || string.IsNullOrWhiteSpace(marker.buildingCode))
            {
                return false;
            }

            string code = marker.buildingCode.Trim();
            if (UtilityBlueprintRegistry.IsUtilityBuildingCode(code))
            {
                return UtilityBlueprintRegistry.IsBuilt(code);
            }

            return true;
        }
    }
}
