using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.City
{
    public static class CommercialPadApeSabotageBridge
    {
        public static string TryApply(CityBuildingSystem city)
        {
            if (city == null)
            {
                return string.Empty;
            }

            List<string> candidates = CollectCandidateBuildingIds(city);
            if (candidates.Count == 0)
            {
                return string.Empty;
            }

            int index = Random.Range(0, candidates.Count);
            return city.ApplyApeSabotageToBuildingId(candidates[index]);
        }

        public static bool HasVisualSabotageTarget(CityBuildingSystem city)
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

        public static List<string> CollectCandidateBuildingIds(CityBuildingSystem city)
        {
            List<string> candidates = new List<string>();
            if (city == null)
            {
                return candidates;
            }

            CityBuilding[] placed = Object.FindObjectsByType<CityBuilding>(FindObjectsSortMode.None);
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
                if (city.GetBuildingTier(dataId) <= 0 || candidates.Contains(dataId))
                {
                    continue;
                }

                candidates.Add(dataId);
            }

            if (candidates.Count > 0)
            {
                return candidates;
            }

            TryAddUnlockedCommercialId(city, CommercialPadApeSabotageBuildingIdBridge.AmusementParkId, candidates);
            TryAddUnlockedCommercialId(city, CommercialPadApeSabotageBuildingIdBridge.DataMarketHallId, candidates);

            return candidates;
        }

        private static List<GameObject> CollectVisualTargets(CityBuildingSystem city)
        {
            List<GameObject> visuals = new List<GameObject>();
            CityBuilding[] placed = Object.FindObjectsByType<CityBuilding>(FindObjectsSortMode.None);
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

            if (visuals.Count == 0)
            {
                GameObject marker = ResolvePadMarkerObject();
                if (marker != null)
                {
                    visuals.Add(marker);
                }
            }

            return visuals;
        }

        private static GameObject ResolvePadMarkerObject()
        {
            const string markerName = "CommercialPadApeSabotageMarker_Runtime";
            GameObject existing = GameObject.Find(markerName);
            if (existing != null)
            {
                return existing;
            }

            Vector3 padCenter = CityIndoorCommercialZoneLayoutRules.ZoneCenter
                + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            GameObject marker = new GameObject(markerName);
            marker.transform.position = padCenter;
            return marker;
        }

        private static void TryAddUnlockedCommercialId(CityBuildingSystem city, string buildingId, List<string> candidates)
        {
            if (city == null ||
                !CommercialPadApeSabotageRules.IsCommercialPadBuildingId(buildingId) ||
                city.GetBuildingTier(buildingId) <= 0 ||
                candidates.Contains(buildingId))
            {
                return;
            }

            candidates.Add(buildingId);
        }
    }
}
