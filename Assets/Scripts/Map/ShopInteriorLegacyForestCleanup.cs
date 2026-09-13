using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Removes ForestZone / dungeon / kappa leftovers from ShopInterior_* scenes
    /// (e.g. when shells were cloned from ForestZone.unity).
    /// </summary>
    public static class ShopInteriorLegacyForestCleanup
    {
        private static bool s_sceneHooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallSceneHook()
        {
            if (s_sceneHooked)
            {
                return;
            }

            s_sceneHooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryStrip(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryStrip(scene);
            if (ShopInteriorRegistry.IsShopInteriorScene(scene.name))
            {
                SceneDeferredInvoke.NextFrame(() => TryStrip(SceneManager.GetActiveScene()));
            }
        }

        private static void TryStrip(Scene scene)
        {
            if (scene.IsValid() && ShopInteriorRegistry.IsShopInteriorScene(scene.name))
            {
                StripLegacyContent(scene);
            }
        }

        private static readonly string[] LegacyRootNames =
        {
            "DungeonGate",
            "WaterZone",
            "KappaNpcPlaceholder",
            "ForestTrail",
            "ForestExitPortal",
            "ForestRoot",
            "MapZoneManager",
        };

        private static readonly string[] LegacyChildNames =
        {
            "ForestTrail",
            "ForestExitPortal",
            "WaterZone",
            "DungeonGate",
            "KappaNpcPlaceholder",
        };

        public static void StripLegacyContent(Scene scene)
        {
            if (!scene.IsValid() || !ShopInteriorRegistry.IsShopInteriorScene(scene.name))
            {
                return;
            }

            for (int i = 0; i < LegacyRootNames.Length; i++)
            {
                SetInactiveInScene(scene, LegacyRootNames[i]);
            }

            StripNonInteriorChildren(scene, "ShopInteriorRoot");
            StripNonInteriorChildren(scene, "ForestRoot");
        }

        private static void StripNonInteriorChildren(Scene scene, string rootName)
        {
            GameObject root = FindNamedInScene(scene, rootName);
            if (root == null)
            {
                return;
            }

            Transform t = root.transform;
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                GameObject child = t.GetChild(i).gameObject;
                if (child == null)
                {
                    continue;
                }

                string childName = child.name;
                if (string.Equals(childName, "InteriorFloor", System.StringComparison.Ordinal)
                    || string.Equals(childName, "PatrolZone", System.StringComparison.Ordinal)
                    || string.Equals(childName, "Exit_Door", System.StringComparison.Ordinal)
                    || string.Equals(childName, "InteriorBoundary", System.StringComparison.Ordinal))
                {
                    continue;
                }

                for (int n = 0; n < LegacyChildNames.Length; n++)
                {
                    if (string.Equals(childName, LegacyChildNames[n], System.StringComparison.Ordinal))
                    {
                        child.SetActive(false);
                        break;
                    }
                }
            }
        }

        private static void SetInactiveInScene(Scene scene, string objectName)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                SetInactiveRecursive(roots[r], objectName);
            }
        }

        private static void SetInactiveRecursive(GameObject go, string objectName)
        {
            if (go == null)
            {
                return;
            }

            if (string.Equals(go.name, objectName, System.StringComparison.Ordinal))
            {
                go.SetActive(false);
            }

            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                SetInactiveRecursive(t.GetChild(i).gameObject, objectName);
            }
        }

        private static GameObject FindNamedInScene(Scene scene, string objectName)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                GameObject found = FindNamedRecursive(roots[r], objectName);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static GameObject FindNamedRecursive(GameObject go, string objectName)
        {
            if (go == null)
            {
                return null;
            }

            if (string.Equals(go.name, objectName, System.StringComparison.Ordinal))
            {
                return go;
            }

            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                GameObject found = FindNamedRecursive(t.GetChild(i).gameObject, objectName);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }
}
