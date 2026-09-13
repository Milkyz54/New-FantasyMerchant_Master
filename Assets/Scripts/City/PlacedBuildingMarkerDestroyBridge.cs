using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Safe marker teardown for play mode and EditMode tests.</summary>
    public static class PlacedBuildingMarkerDestroyBridge
    {
        public static void DestroyMarker(GameObject markerRoot)
        {
            if (markerRoot == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(markerRoot);
            }
            else
            {
                Object.DestroyImmediate(markerRoot);
            }
        }
    }
}
