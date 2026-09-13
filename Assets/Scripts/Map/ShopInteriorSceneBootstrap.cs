using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>When a ShopInterior_* scene loads, builds shell + NPCs from <see cref="ShopInteriorRegistry"/>.</summary>
    public static class ShopInteriorSceneBootstrap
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
            TryEnsureInterior(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryEnsureInterior(scene);
            if (ShopInteriorRegistry.IsShopInteriorScene(scene.name))
            {
                SceneDeferredInvoke.NextFrame(() =>
                {
                    Scene active = SceneManager.GetActiveScene();
                    if (active.IsValid() && ShopInteriorRegistry.IsShopInteriorScene(active.name))
                    {
                        TryEnsureInterior(active);
                    }
                });
            }
        }

        private static void TryEnsureInterior(Scene scene)
        {
            if (!scene.IsValid() || !ShopInteriorRegistry.IsShopInteriorScene(scene.name))
            {
                return;
            }

            if (!ShopInteriorRegistry.TryGetBySceneName(scene.name, out ShopInteriorDef def))
            {
                return;
            }

            ShopInteriorLegacyForestCleanup.StripLegacyContent(scene);
            EnsureInteractionManager();
            Transform root = FindOrCreateRoot(scene, "ShopInteriorRoot");
            Bounds patrol = ShopInteriorNpcSpawner.EnsureInteriorShell(scene, def, root);
            ShopInteriorNpcSpawner.SpawnNpcs(scene, def, patrol);
        }

        private static Transform FindOrCreateRoot(Scene scene, string name)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (string.Equals(roots[i].name, name, System.StringComparison.Ordinal))
                {
                    return roots[i].transform;
                }
            }

            GameObject go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            return go.transform;
        }

        private static void EnsureInteractionManager()
        {
            if (InteractionManager.Instance != null)
            {
                return;
            }

            new GameObject("InteractionManager").AddComponent<InteractionManager>();
        }
    }
}
