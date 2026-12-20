#if UNITY_EDITOR
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.NPC;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Manual §KAPPA-EVENING (Editor, Play Mode only). Kappa needs heavy rain, which only the rainy season
    /// has, then 20:00, then a 30% roll; by hand that is forty days of waiting for one try.
    /// </summary>
    public static class KappaManualTestEditorMenu
    {
        private const int Evening = 20;

        [MenuItem("FantasyMerchant/Debug/KAPPA-1/Heavy Rain, 20:00, Kappa Is Out", false, 2400)]
        private static void MakeItAKappaEvening()
        {
            if (!Application.isPlaying || KappaSpawnSystem.Instance == null)
            {
                EditorUtility.DisplayDialog("KAPPA-1", "Enter Play Mode first, then run this menu again.", "OK");
                return;
            }

            WeatherSystem.DebugForceWeatherGlobally(WeatherType.HeavyRain);
            foreach (TimeSystem time in Object.FindObjectsByType<TimeSystem>(FindObjectsSortMode.None))
            {
                time.SetHourSilently(Evening);
            }

            foreach (GameClock clock in Object.FindObjectsByType<GameClock>(FindObjectsSortMode.None))
            {
                clock.SetTime(Evening, 0, clock.Day, clock.Month, clock.Year);
            }

            KappaSpawnSystem.Instance.ComeOutTonight();
            Debug.Log("[KAPPA-1] Heavy rain, 20:00. Kappa is by the pond in the forest until midnight.");
        }
    }
}
#endif
