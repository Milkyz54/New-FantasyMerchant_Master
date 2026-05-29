using System.Collections.Generic;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>Loan Ape sabotage targets only inside the CityIndoor commerce hub (not Main / shop interiors).</summary>
    public static class CommercialPadApeSabotageCityIndoorScopeBridge
    {
        public static bool IsActiveSceneCityIndoor()
        {
            return string.Equals(
                SceneManager.GetActiveScene().name,
                CityNavContext.CityIndoorSceneName,
                System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool HasVisualTarget(CityBuildingSystem city)
        {
            return CollectVisualTargets(city).Count > 0;
        }

        public static GameObject ResolveVisualTargetGameObject(CityBuildingSystem city)
        {
            List<GameObject> visuals = CollectVisualTargets(city);
            if (visuals.Count == 0)
            {
                return null;
            }

            int index = Random.Range(0, visuals.Count);
            return visuals[index];
        }

        public static bool IsCommerceHubReady()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!IsActiveSceneCityIndoor())
            {
                return false;
            }

            return FindInScene(scene, "CityMarketHall") != null
                || FindInScene(scene, "CommercialZone") != null;
        }

        public static List<GameObject> CollectVisualTargets(CityBuildingSystem city)
        {
            List<GameObject> visuals = new List<GameObject>();
            if (!IsActiveSceneCityIndoor())
            {
                return visuals;
            }

            Scene scene = SceneManager.GetActiveScene();
            CityBuilding[] placed = FindCityBuildingsInScene(scene);
            for (int i = 0; i < placed.Length; i++)
            {
                CityBuilding building = placed[i];
                if (building == null)
                {
                    continue;
                }

                string id = building.BuildingId;
                if (!CommercialPadApeSabotageRules.IsCommercialPadBuildingId(id))
                {
                    continue;
                }

                if (!CommercialPadApeSabotageRules.IsOnCommercialBuildingPad(building.transform.position))
                {
                    continue;
                }

                string dataId = CommercialPadApeSabotageBuildingIdBridge.ToDataBuildingId(id);
                if (city != null
                    && city.GetBuildingTier(dataId) <= 0
                    && !CommercialPadApeSabotageBuildingIdBridge.IsAlwaysVisibleCommerceTarget(building))
                {
                    continue;
                }

                visuals.Add(building.gameObject);
            }

            CommercialPadApeSabotagePlacedMarkerBridge.CollectPadMarkers(scene, visuals);

            if (visuals.Count == 0)
            {
                Transform hall = FindInScene(scene, "CityMarketHall");
                if (hall != null)
                {
                    visuals.Add(hall.gameObject);
                }
            }

            return visuals;
        }

        private static CityBuilding[] FindCityBuildingsInScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return System.Array.Empty<CityBuilding>();
            }

            List<CityBuilding> found = new List<CityBuilding>();
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                CityBuilding[] inRoot = roots[r].GetComponentsInChildren<CityBuilding>(true);
                for (int i = 0; i < inRoot.Length; i++)
                {
                    if (inRoot[i] != null)
                    {
                        found.Add(inRoot[i]);
                    }
                }
            }

            return found.ToArray();
        }

        private static Transform FindInScene(Scene scene, string objectName)
        {
            if (!scene.IsValid())
            {
                return null;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (string.Equals(all[i].name, objectName, System.StringComparison.Ordinal))
                    {
                        return all[i];
                    }
                }
            }

            return null;
        }
    }
}
