using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Environment
{
    /// <summary>Wires <see cref="DayNightVisuals"/> to <see cref="GameClock"/> and active scene zone.</summary>
    public static class DayNightVisualsRuntimeBootstrap
    {
        private const string DungeonSceneName = "Dungeon";
        private const string ForestSceneName = "ForestZone";
        private const string CityZoneId = "City";
        private const string DungeonZoneId = "Dungeon";
        private const string ForestZoneId = "Forest";

        private static DayNightVisuals s_visuals;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneDeferredInvoke.NextFrame(() => ApplyForScene(SceneManager.GetActiveScene()));
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyForScene(scene);
        }

        public static void ApplyForScene(Scene scene)
        {
            if (!scene.IsValid())
            {
                return;
            }

            DayNightVisuals visuals = EnsureVisuals();
            if (visuals == null)
            {
                return;
            }

            visuals.SetActiveZone(ResolveZoneId(scene.name));
        }

        public static string ResolveZoneId(string sceneName)
        {
            if (string.Equals(sceneName, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return DungeonZoneId;
            }

            if (string.Equals(sceneName, ForestSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return ForestZoneId;
            }

            if (string.Equals(sceneName, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(sceneName, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return CityZoneId;
            }

            return CityZoneId;
        }

        private static DayNightVisuals EnsureVisuals()
        {
            if (s_visuals != null)
            {
                return s_visuals;
            }

            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == null)
            {
                return null;
            }

            s_visuals = clock.GetComponent<DayNightVisuals>();
            if (s_visuals == null)
            {
                s_visuals = clock.gameObject.AddComponent<DayNightVisuals>();
            }

            s_visuals.ConfigureDefaults();
            EnsureGlobalLight(clock.transform, s_visuals);
            s_visuals.Initialize();
            return s_visuals;
        }

        private static void EnsureGlobalLight(Transform host, DayNightVisuals visuals)
        {
            Transform existing = host.Find("DayNight_GlobalLight");
            Light light;
            if (existing != null)
            {
                light = existing.GetComponent<Light>();
            }
            else
            {
                GameObject lightGo = new GameObject("DayNight_GlobalLight");
                lightGo.transform.SetParent(host, false);
                lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
            }

            visuals.AssignGlobalLight(light);
        }
    }
}
