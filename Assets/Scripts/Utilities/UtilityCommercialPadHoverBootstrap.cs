using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    /// <summary>Spawns pad hover zones for UT001–UT004 tooltips in CityIndoor (§U3-16).</summary>
    public static class UtilityCommercialPadHoverBootstrap
    {
        private static bool hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (hooked)
            {
                return;
            }

            hooked = true;
            SceneManager.sceneLoaded += (scene, _) => TryEnsure(scene);
            TryEnsure(SceneManager.GetActiveScene());
        }

        private static void TryEnsure(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            UtilityMapHoverTarget.MapHoverEnabled = false;
            UtilityTooltip.EnsureInstance().HideImmediate();
            RemoveLegacyPadHovers(scene);
        }

        private static void RemoveLegacyPadHovers(Scene scene)
        {
            if (!scene.IsValid())
            {
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                RemoveLegacyPadHoversRecursive(roots[r].transform);
            }
        }

        private static void RemoveLegacyPadHoversRecursive(Transform root)
        {
            if (root == null)
            {
                return;
            }

            if (root.name.StartsWith("UtilityPadHover_", System.StringComparison.OrdinalIgnoreCase))
            {
                Object.Destroy(root.gameObject);
                return;
            }

            for (int i = root.childCount - 1; i >= 0; i--)
            {
                RemoveLegacyPadHoversRecursive(root.GetChild(i));
            }
        }
    }
}
