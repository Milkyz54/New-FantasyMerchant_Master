using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-5 — discover farm path-light visuals and apply lit state without touching placement code.</summary>
    public static class FarmPathLightVisualSyncBridge
    {
        private const string VisualRootName = "FarmDecorationVisualRoot";
        private const string VisualNamePrefix = "FarmDeco_";

        public static int CountPathLightVisualsInActiveScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
            {
                return 0;
            }

            return CountPathLightVisualsInScene(scene);
        }

        public static void EnsureComponentsInActiveScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
            {
                return;
            }

            EnsureComponentsInScene(scene);
        }

        public static void ApplyLightsOnToActiveScene(bool lightsOn)
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
            {
                return;
            }

            EnsureComponentsInScene(scene);
            ApplyToScene(scene, lightsOn);
        }

        public static void ApplyToScene(Scene scene, bool lightsOn)
        {
            if (!scene.IsValid())
            {
                return;
            }

            FarmPathLightVisual[] lights = Object.FindObjectsByType<FarmPathLightVisual>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                FarmPathLightVisual light = lights[i];
                if (light != null && light.gameObject.scene == scene)
                {
                    light.SetLit(lightsOn);
                }
            }
        }

        private static int CountPathLightVisualsInScene(Scene scene)
        {
            int count = 0;
            Transform[] roots = FindVisualRootsInScene(scene);
            for (int r = 0; r < roots.Length; r++)
            {
                Transform root = roots[r];
                if (root == null)
                {
                    continue;
                }

                for (int i = 0; i < root.childCount; i++)
                {
                    if (TryParseItemId(root.GetChild(i).name, out string itemId)
                        && FarmLightControllerRules.IsPathLightItemId(itemId))
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private static void EnsureComponentsInScene(Scene scene)
        {
            Transform[] roots = FindVisualRootsInScene(scene);
            for (int r = 0; r < roots.Length; r++)
            {
                Transform root = roots[r];
                if (root == null)
                {
                    continue;
                }

                for (int i = 0; i < root.childCount; i++)
                {
                    Transform child = root.GetChild(i);
                    if (!TryParseItemId(child.name, out string itemId)
                        || !FarmLightControllerRules.IsPathLightItemId(itemId))
                    {
                        continue;
                    }

                    FarmPathLightVisual visual = child.GetComponent<FarmPathLightVisual>();
                    if (visual == null)
                    {
                        visual = child.gameObject.AddComponent<FarmPathLightVisual>();
                    }

                    visual.Configure(itemId);
                }
            }
        }

        private static Transform[] FindVisualRootsInScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return System.Array.Empty<Transform>();
            }

            GameObject[] roots = scene.GetRootGameObjects();
            var found = new System.Collections.Generic.List<Transform>(2);
            for (int i = 0; i < roots.Length; i++)
            {
                GameObject rootGo = roots[i];
                if (rootGo == null)
                {
                    continue;
                }

                Transform[] all = rootGo.GetComponentsInChildren<Transform>(true);
                for (int t = 0; t < all.Length; t++)
                {
                    Transform tr = all[t];
                    if (tr != null && tr.name == VisualRootName)
                    {
                        found.Add(tr);
                    }
                }
            }

            return found.ToArray();
        }

        public static bool TryParseItemId(string visualObjectName, out string itemId)
        {
            itemId = null;
            if (string.IsNullOrWhiteSpace(visualObjectName)
                || !visualObjectName.StartsWith(VisualNamePrefix, System.StringComparison.Ordinal))
            {
                return false;
            }

            string remainder = visualObjectName.Substring(VisualNamePrefix.Length);
            int underscore = remainder.IndexOf('_');
            if (underscore <= 0)
            {
                return false;
            }

            itemId = remainder.Substring(0, underscore);
            return !string.IsNullOrWhiteSpace(itemId);
        }
    }
}
