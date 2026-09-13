using System.Collections.Generic;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>Finds player-placed commercial pad markers (Placed_AMUSEMENT_PARK_*) in CityIndoor.</summary>
    public static class CommercialPadApeSabotagePlacedMarkerBridge
    {
        private const string PlacedPrefix = "Placed_";

        public static void CollectPadMarkers(Scene scene, List<GameObject> visuals)
        {
            if (!scene.IsValid() || visuals == null)
            {
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    Transform t = all[i];
                    if (t == null || !TryParsePlacedBuildingId(t.name, out string buildingId))
                    {
                        continue;
                    }

                    if (!CommercialPadApeSabotageRules.IsCommercialPadBuildingId(buildingId))
                    {
                        continue;
                    }

                    if (!CommercialPadApeSabotageRules.IsOnCommercialBuildingPad(t.position))
                    {
                        continue;
                    }

                    if (!visuals.Contains(t.gameObject))
                    {
                        visuals.Add(t.gameObject);
                    }
                }
            }
        }

        private static bool TryParsePlacedBuildingId(string objectName, out string buildingId)
        {
            buildingId = string.Empty;
            if (string.IsNullOrWhiteSpace(objectName) || !objectName.StartsWith(PlacedPrefix))
            {
                return false;
            }

            string rest = objectName.Substring(PlacedPrefix.Length);
            int lastUnderscore = rest.LastIndexOf('_');
            if (lastUnderscore <= 0)
            {
                return false;
            }

            buildingId = rest.Substring(0, lastUnderscore);
            return !string.IsNullOrWhiteSpace(buildingId);
        }
    }
}
