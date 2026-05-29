using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>Resolves authoritative <see cref="GameClock"/> / <see cref="DayNightSystem"/> for HUD after DDOL bootstrap.</summary>
    public static class SeasonWeatherHudDayNightAuthority
    {
        public static GameClock ResolveGameClock()
        {
            GameClockRuntimeHost host = Object.FindFirstObjectByType<GameClockRuntimeHost>(FindObjectsInactive.Include);
            if (host != null)
            {
                GameClock onHost = host.GetComponent<GameClock>();
                if (onHost != null)
                {
                    return onHost;
                }
            }

            GameClock[] all = Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            GameClock fallback = null;
            for (int i = 0; i < all.Length; i++)
            {
                GameClock candidate = all[i];
                if (candidate == null)
                {
                    continue;
                }

                if (IsDontDestroy(candidate.gameObject.scene))
                {
                    return candidate;
                }

                fallback ??= candidate;
            }

            return fallback;
        }

        public static DayNightSystem ResolveDayNightSystem()
        {
            GameClock clock = ResolveGameClock();
            if (clock != null)
            {
                DayNightSystem onClock = clock.GetComponent<DayNightSystem>();
                if (onClock != null)
                {
                    return onClock;
                }
            }

            return Object.FindFirstObjectByType<DayNightSystem>(FindObjectsInactive.Include);
        }

        private static bool IsDontDestroy(Scene scene)
        {
            return scene.IsValid() && scene.name == "DontDestroyOnLoad";
        }
    }
}
