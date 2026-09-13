using System;
using System.Collections.Generic;

namespace FantasyMerchant.Utilities
{
    /// <summary>Merges live marker capture with prior save (live wins; never wipes prior on empty live).</summary>
    public static class UtilityPlacedBuildingMarkerCaptureMergeBridge
    {
        public static UtilityPlacedBuildingSaveBridge.MarkerSnapshot[] MergeWithPersistedMarkers(
            UtilityPlacedBuildingSaveBridge.MarkerSnapshot[] liveMarkers)
        {
            Dictionary<string, UtilityPlacedBuildingSaveBridge.MarkerSnapshot> byKey =
                new Dictionary<string, UtilityPlacedBuildingSaveBridge.MarkerSnapshot>(StringComparer.OrdinalIgnoreCase);

            if (UtilityPlacedBuildingSaveBridge.TryLoad(out UtilityPlacedBuildingSaveBridge.SaveRootV1 prior)
                && prior.markers != null)
            {
                for (int i = 0; i < prior.markers.Length; i++)
                {
                    UtilityPlacedBuildingSaveBridge.MarkerSnapshot marker = prior.markers[i];
                    if (marker == null
                        || string.IsNullOrWhiteSpace(marker.buildingCode)
                        || string.IsNullOrWhiteSpace(marker.sceneName))
                    {
                        continue;
                    }

                    byKey[BuildKey(marker.sceneName, marker.buildingCode)] = marker;
                }
            }

            if (liveMarkers != null)
            {
                for (int i = 0; i < liveMarkers.Length; i++)
                {
                    UtilityPlacedBuildingSaveBridge.MarkerSnapshot marker = liveMarkers[i];
                    if (marker == null || string.IsNullOrWhiteSpace(marker.buildingCode))
                    {
                        continue;
                    }

                    byKey[BuildKey(marker.sceneName, marker.buildingCode)] = marker;
                }
            }

            UtilityPlacedBuildingSaveBridge.MarkerSnapshot[] merged =
                new UtilityPlacedBuildingSaveBridge.MarkerSnapshot[byKey.Count];
            int index = 0;
            foreach (UtilityPlacedBuildingSaveBridge.MarkerSnapshot marker in byKey.Values)
            {
                merged[index++] = marker;
            }

            return merged;
        }

        private static string BuildKey(string sceneName, string buildingCode)
        {
            return (sceneName ?? string.Empty) + "|" + buildingCode.Trim();
        }
    }
}
