using FantasyMerchant.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    public static class CommercialPadPlacedBuildingClickRetrofitBridge
    {
        public static void RetrofitScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                RetrofitTransform(roots[r].transform);
            }
        }

        private static void RetrofitTransform(Transform root)
        {
            if (root == null)
            {
                return;
            }

            if (root.name.StartsWith(CommercialPadPlacedBuildingPickRules.PlacedPrefix, System.StringComparison.OrdinalIgnoreCase)
                && CommercialPadPlacedBuildingPickRules.TryParseMarkerName(
                    root.name,
                    out string buildingId,
                    out string guidSuffix)
                && !UtilityBlueprintRegistry.IsUtilityBuildingCode(buildingId)
                && IsRetrofitBuffBuilding(buildingId))
            {
                RetrofitCommercialMarker(root.gameObject, buildingId, guidSuffix);
            }

            for (int i = 0; i < root.childCount; i++)
            {
                RetrofitTransform(root.GetChild(i));
            }
        }

        private static void RetrofitCommercialMarker(GameObject go, string buildingId, string guidSuffix)
        {
            CommercialPadPlacedBuildingMarkerTag tag = go.GetComponent<CommercialPadPlacedBuildingMarkerTag>();
            if (tag == null)
            {
                tag = go.AddComponent<CommercialPadPlacedBuildingMarkerTag>();
            }

            string instanceGuid = string.Empty;
            CommercialPadPlacedBuildingResolveBridge.TryResolveInstanceGuid(guidSuffix, out instanceGuid);
            tag.Configure(buildingId, instanceGuid);

            BoxCollider2D box = go.GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = go.AddComponent<BoxCollider2D>();
            }

            CommercialPadPlacedBuildingVisualBridge.EnsurePickCollider(box);
            CommercialPadPlacedBuildingVisualBridge.ResyncMarkerGameObject(go, buildingId, go.scene.name);
        }

        private static bool IsRetrofitBuffBuilding(string buildingId)
        {
            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def)
                && CommercialPadPlacedBuildingResidentialInteractRules.IsInteractiveOnCommercialPad(buildingId);
        }
    }
}
