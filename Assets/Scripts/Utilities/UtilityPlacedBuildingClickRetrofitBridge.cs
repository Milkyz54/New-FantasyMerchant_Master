using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    /// <summary>Adds marker tags + pick colliders to Placed_UT* spawned before click router existed.</summary>
    public static class UtilityPlacedBuildingClickRetrofitBridge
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

            if (root.name.StartsWith("Placed_UT", System.StringComparison.OrdinalIgnoreCase))
            {
                RetrofitMarkerObject(root.gameObject);
            }

            for (int i = 0; i < root.childCount; i++)
            {
                RetrofitTransform(root.GetChild(i));
            }
        }

        private static void RetrofitMarkerObject(GameObject go)
        {
            string code = go.name.StartsWith("Placed_", System.StringComparison.OrdinalIgnoreCase)
                ? go.name.Substring("Placed_".Length)
                : string.Empty;

            UtilityPlacedBuildingMarkerTag marker = go.GetComponent<UtilityPlacedBuildingMarkerTag>();
            if (marker == null)
            {
                marker = go.AddComponent<UtilityPlacedBuildingMarkerTag>();
            }

            if (!string.IsNullOrWhiteSpace(code))
            {
                marker.Configure(code);
            }

            BoxCollider2D box = go.GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = go.AddComponent<BoxCollider2D>();
            }

            UtilityPlacedBuildingPointerRules.EnsurePickCollider(box);
        }
    }
}
