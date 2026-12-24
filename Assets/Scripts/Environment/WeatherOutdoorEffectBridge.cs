using FantasyMerchant.Farm;
using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Environment
{
    /// <summary>
    /// V9 C07 / §20.6 — Unity glue between WeatherSystem and the two places weather is felt:
    /// the walking-speed chain in PlayerController and the farm stamina cost in FarmSystem.
    /// Resolve the calendar's weather periodically, since an earlier scene's weather can still exist.
    /// PlayerController asks for speed up to fifty times a second, so cache both answers per frame.
    /// </summary>
    public static class WeatherOutdoorEffectBridge
    {
        /// <summary>Frames to wait before looking for WeatherSystem again after a miss, so a scene
        /// that genuinely has no weather does not pay for a scene-wide search every frame.</summary>
        private const int MissRetryFrames = 30;

        private static WeatherSystem cachedWeather;
        private static float nextWeatherCheck;
        private static int resolvedFrame = int.MinValue;
        private static int missFrame = int.MinValue;
        private static float speedMultiplier = WeatherMovementSpeedRules.Neutral;
        private static float staminaMultiplier = WeatherOutdoorStaminaRules.Neutral;
        private static WeatherType lastLoggedWeather = (WeatherType)(-1);
        private static bool lastLoggedOutdoor;
        private static string lastLoggedScene;

        /// <summary>Enter Play Mode without domain reload keeps statics from the previous session,
        /// and Time.frameCount restarts - a kept reference would point at a destroyed object and a
        /// kept frame number would look like the future. Clear both before the scene loads.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            cachedWeather = null;
            nextWeatherCheck = 0f;
            resolvedFrame = int.MinValue;
            missFrame = int.MinValue;
            speedMultiplier = WeatherMovementSpeedRules.Neutral;
            staminaMultiplier = WeatherOutdoorStaminaRules.Neutral;
            lastLoggedWeather = (WeatherType)(-1);
            lastLoggedOutdoor = false;
            lastLoggedScene = null;
        }

        /// <summary>Walking-speed scale for the chain in PlayerController.FixedUpdate.</summary>
        public static float GetSpeedMultiplier()
        {
            Refresh();
            return speedMultiplier;
        }

        /// <summary>Outdoor stamina scale for farm actions (Plant / Water / Harvest).</summary>
        public static float GetStaminaMultiplier()
        {
            Refresh();
            return staminaMultiplier;
        }

        private static void Refresh()
        {
            int frame = Time.frameCount;
            if (resolvedFrame == frame)
            {
                return;
            }

            WeatherSystem weather = ResolveWeather(frame);
            if (weather == null)
            {
                // No weather in this scene (every synthetic test scene, for one): stay neutral and
                // do not mark the frame resolved, so the answer is not frozen for a scene that is
                // still being built around us.
                speedMultiplier = WeatherMovementSpeedRules.Neutral;
                staminaMultiplier = WeatherOutdoorStaminaRules.Neutral;
                return;
            }

            resolvedFrame = frame;
            string sceneName = ResolveSceneName();
            bool insideHouse = IsInsideHouseInterior();
            bool outdoor = WeatherOutdoorScopeRules.IsOutdoor(sceneName, insideHouse);
            WeatherType current = weather.CurrentWeather;
            speedMultiplier = WeatherMovementSpeedRules.ResolveSpeedMultiplier(current, outdoor);
            staminaMultiplier = WeatherOutdoorStaminaRules.ResolveStaminaMultiplier(current, outdoor);
            LogWhenChanged(current, outdoor, sceneName, insideHouse);
        }

        /// <summary>A 15% slowdown is hard to see by eye, so the numbers in force say so in the
        /// console. Only on change, which is a handful of lines a day, not per frame.</summary>
        private static void LogWhenChanged(WeatherType weather, bool outdoor, string sceneName, bool insideHouse)
        {
            if (weather == lastLoggedWeather
                && outdoor == lastLoggedOutdoor
                && string.Equals(sceneName, lastLoggedScene, System.StringComparison.Ordinal))
            {
                return;
            }

            lastLoggedWeather = weather;
            lastLoggedOutdoor = outdoor;
            lastLoggedScene = sceneName;
            Debug.Log($"[C07] speed x{speedMultiplier:0.00} - stamina x{staminaMultiplier:0.00} | " +
                      $"{weather} | outdoor={outdoor} scene='{sceneName}' insideHouse={insideHouse}");
        }

        private static WeatherSystem ResolveWeather(int frame)
        {
            if (cachedWeather != null && Time.unscaledTime < nextWeatherCheck)
            {
                return cachedWeather;
            }

            if (frame - missFrame < MissRetryFrames && missFrame != int.MinValue)
            {
                return null;
            }

            cachedWeather = DailyCycleEnvironmentResolver.ResolveWeatherSystem(DailyCycleSystem.Instance);
            nextWeatherCheck = Time.unscaledTime + 1f;
            if (cachedWeather == null)
            {
                missFrame = frame;
            }

            return cachedWeather;
        }

        private static string ResolveSceneName()
        {
            Scene scene = SceneManager.GetActiveScene();
            return scene.IsValid() ? scene.name : string.Empty;
        }

        private static bool IsInsideHouseInterior()
        {
            HouseInteriorManager interior = HouseInteriorManager.Instance;
            return interior != null && interior.IsInsideHouse;
        }
    }
}
