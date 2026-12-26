using FantasyMerchant.House;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Spawns Wedding Shop + Robin (Construction) inside CityIndoor each time that scene loads.</summary>
    public static class CityIndoorServiceNpcBootstrap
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
            TryEnsureNpcs(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryEnsureNpcs(scene);
            if (string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                SceneDeferredInvoke.NextFrame(() =>
                {
                    Scene active = SceneManager.GetActiveScene();
                    if (active.IsValid()
                        && string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
                    {
                        TryEnsureNpcs(active);
                    }
                });
            }
        }

        private static void TryEnsureNpcs(Scene scene)
        {
            if (ShopInteriorRegistry.UseInteriorShops)
            {
                return;
            }

            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            EnsureWeddingShop(scene);
            EnsureRobinConstruction(scene);
        }

        private static void EnsureWeddingShop(Scene scene)
        {
            if (HasNamedObjectInScene(scene, "WeddingShopNpc_World"))
            {
                return;
            }

            GameObject go = new GameObject("WeddingShopNpc_World");
            SceneManager.MoveGameObjectToScene(go, scene);
            FantasyMerchant.UI.WeddingShopRowPictures.Add(go.AddComponent<WeddingShopNpc>());
            go.transform.position = new Vector3(-4f, 0.5f, 0f);
        }

        private static void EnsureRobinConstruction(Scene scene)
        {
            if (HasNamedObjectInScene(scene, "ConstructionShopNpc_World"))
            {
                return;
            }

            GameObject go = new GameObject("ConstructionShopNpc_World");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.AddComponent<ConstructionShopNpc>();
            go.transform.position = new Vector3(4f, 0.5f, 0f);
        }

        private static bool HasNamedObjectInScene(Scene scene, string objectName)
        {
            if (!scene.IsValid())
            {
                return false;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                if (HasNamedChildRecursive(roots[r], objectName))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasNamedChildRecursive(GameObject go, string objectName)
        {
            if (go == null)
            {
                return false;
            }

            if (string.Equals(go.name, objectName, System.StringComparison.Ordinal))
            {
                return true;
            }

            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++)
            {
                if (HasNamedChildRecursive(t.GetChild(i).gameObject, objectName))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
