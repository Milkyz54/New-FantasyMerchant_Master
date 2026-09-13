using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Kappa may only use the Forest pond (<see cref="ForestNavContext.ForestSceneName"/> + water object)
    /// during <see cref="WeatherType.HeavyRain"/> only. EditMode tests set <see cref="EditModeTestsBypassForestWaterSpawnGate"/> to run without loading that scene.
    /// </summary>
    public static class KappaSpawnSceneGate
    {
        /// <summary>EditMode tests only: allows midnight spawn tests without ForestZone.unity loaded.</summary>
        public static bool EditModeTestsBypassForestWaterSpawnGate { get; set; }

        public static bool IsForestScene(Scene scene)
        {
            return scene.IsValid()
                && string.Equals(scene.name, ForestNavContext.ForestSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsHeavyRainForKappaSpawn(WeatherType weather)
        {
            return weather == WeatherType.HeavyRain;
        }

        public static bool TryGetForestZoneLoadedScene(out Scene scene)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (s.isLoaded && IsForestScene(s))
                {
                    scene = s;
                    return true;
                }
            }

            scene = default;
            return false;
        }

        public static bool TryFindWaterInScene(Scene scene, string waterObjectName, string waterNameContains, out Transform water)
        {
            water = null;
            if (!scene.IsValid())
            {
                return false;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                if (TryFindWaterRecursive(roots[r].transform, waterObjectName, waterNameContains, out water))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryFindWaterRecursive(Transform t, string waterObjectName, string waterNameContains, out Transform water)
        {
            water = null;
            if (t == null)
            {
                return false;
            }

            GameObject go = t.gameObject;
            if (go != null)
            {
                string n = go.name ?? string.Empty;
                if (string.Equals(n, waterObjectName, System.StringComparison.Ordinal))
                {
                    water = t;
                    return true;
                }

                if (!string.IsNullOrEmpty(waterNameContains)
                    && n.IndexOf(waterNameContains, System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    water = t;
                    return true;
                }
            }

            for (int i = 0; i < t.childCount; i++)
            {
                if (TryFindWaterRecursive(t.GetChild(i), waterObjectName, waterNameContains, out water))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
