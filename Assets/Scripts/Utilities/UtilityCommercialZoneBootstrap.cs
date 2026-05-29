using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    public static class UtilityCommercialZoneBootstrap
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryEnsure(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryEnsure(scene);
        }

        private static void TryEnsure(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            UtilitiesManager.GetOrCreateForTests();
            // §U2: MikChang shop spawns via MikChangShopInteractable — utility pads unlock after blueprint purchase.
        }

        private static void EnsureBuilding(Scene scene, string objectName, UtilityServiceId id, Vector3 position, Color color)
        {
            UtilityBuildingInteractable[] existing = Object.FindObjectsByType<UtilityBuildingInteractable>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] != null && existing[i].ServiceId == id)
                {
                    return;
                }
            }

            GameObject go = new GameObject(objectName);
            SceneManager.MoveGameObjectToScene(go, scene);
            UtilityBuildingInteractable interactable = go.AddComponent<UtilityBuildingInteractable>();
            interactable.Configure(id, position, color);
        }
    }
}
