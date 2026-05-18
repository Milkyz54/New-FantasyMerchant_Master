using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Disables legacy Main content moved to CityIndoor / ForestZone (merchants, old dungeon gate, kappa pond).</summary>
    public static class MainSceneContentCleanup
    {
        /// <summary>Step 5 only — enable after CityIndoor + ForestZone pass Play Mode checklist.</summary>
        private const bool EnableCleanup = true;

        private static bool s_sceneHooked;

        private static readonly string[] HideOnMain =
        {
            "NpcShopSeedMerchant",
            "NpcShopLivestockMerchant",
            "NpcShopMaterialMerchant",
            "NpcShopBuildingMerchant",
            "DungeonGate",
            "WaterZone",
            "KappaNpcPlaceholder",
            "WeddingShopNpc_World",
            "ConstructionShopNpc_World",
            "CityZone",
            "MARKET_HALL",
            "Puri "
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallSceneHook()
        {
            if (s_sceneHooked)
            {
                return;
            }

            s_sceneHooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryApplyCleanup(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryApplyCleanup(scene);
        }

        private static void TryApplyCleanup(Scene scene)
        {
            if (!EnableCleanup || !scene.IsValid())
            {
                return;
            }

            if (!string.Equals(scene.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            ApplyHideList(scene);
            // WeddingShopNpc / ConstructionShopNpc spawn via AfterSceneLoad after this hook.
            // GameBootstrapper may recreate CityZone in Awake if the scene instance was already hidden.
            SceneDeferredInvoke.NextFrame(() =>
            {
                Scene active = SceneManager.GetActiveScene();
                if (active.IsValid()
                    && string.Equals(active.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
                {
                    ApplyHideList(active);
                    SceneDeferredInvoke.NextFrame(() =>
                    {
                        Scene later = SceneManager.GetActiveScene();
                        if (later.IsValid()
                            && string.Equals(later.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
                        {
                            ApplyHideList(later);
                        }
                    });
                }
            });
        }

        private static void ApplyHideList(Scene scene)
        {
            for (int i = 0; i < HideOnMain.Length; i++)
            {
                SetInactiveInScene(scene, HideOnMain[i]);
            }
        }

        private static void SetInactiveInScene(Scene scene, string objectName)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                SetInactiveByNameRecursive(roots[r], objectName);
            }
        }

        private static void SetInactiveByNameRecursive(GameObject go, string objectName)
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
                SetInactiveByNameRecursive(t.GetChild(i).gameObject, objectName);
            }
        }
    }
}
