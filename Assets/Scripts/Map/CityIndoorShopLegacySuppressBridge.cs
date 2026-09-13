using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Keeps legacy street merchants off while ShopInterior_* doors are active.</summary>
    public static class CityIndoorShopLegacySuppressBridge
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
            SceneManager.sceneLoaded += (_, __) => Suppress(SceneManager.GetActiveScene());
        }

        public static void Suppress(Scene scene)
        {
            if (!ShopInteriorRegistry.UseInteriorShops
                || !scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string[] legacy =
            {
                "ShopArea_Seed",
                "ShopArea_Livestock",
                "ShopArea_Material",
                "ShopArea_Building",
                "ShopArea_Amusement"
            };

            for (int i = 0; i < legacy.Length; i++)
            {
                SetInactiveInScene(scene, legacy[i]);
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
    }
}
