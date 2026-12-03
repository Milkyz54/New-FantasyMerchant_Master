#if UNITY_EDITOR
using FantasyMerchant.Environment;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Manual §SEASON-1 — preview a season in Play Mode (Editor only). The project has no way to set
    /// a season: it is a pure function of the day, 1-40 Summer, 41-80 Rainy, 81-120 Winter, so
    /// reaching winter by hand means playing eighty days.
    ///
    /// This is a preview, not a time skip. It refreshes SeasonSystem from a day inside the season
    /// and leaves DailyCycleSystem's day counter exactly where it was, so nothing is written to the
    /// save and no crop, income or loan day is ticked. The next time the day advances, the season
    /// snaps back to the one the real day calls for.
    /// </summary>
    public static class SeasonManualTestEditorMenu
    {
        private const string Root = "FantasyMerchant/Debug/SEASON-1 Season (preview)/";

        [MenuItem(Root + "Summer", false, 2200)]
        private static void PreviewSummer() => Preview(SeasonType.Summer);

        [MenuItem(Root + "Rainy", false, 2201)]
        private static void PreviewRainy() => Preview(SeasonType.Rainy);

        [MenuItem(Root + "Winter", false, 2202)]
        private static void PreviewWinter() => Preview(SeasonType.Winter);

        [MenuItem(Root + "Back To The Real Day", false, 2220)]
        private static void RestoreRealDay()
        {
            if (!RequirePlayMode())
            {
                return;
            }

            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            if (cycle == null)
            {
                Debug.LogWarning("[SEASON-1] No DailyCycleSystem in the scene; nothing to restore to.");
                return;
            }

            int realDay = cycle.TotalDaysElapsed + 1;
            int applied = ApplyToEverySeasonSystem(realDay);
            Debug.Log($"[SEASON-1] Back to the real day {realDay} on {applied} SeasonSystem instance(s).");
        }

        private static void Preview(SeasonType season)
        {
            if (!RequirePlayMode())
            {
                return;
            }

            int day = SeasonPreviewDayRules.FirstDayOf(season);
            int applied = ApplyToEverySeasonSystem(day);
            if (applied == 0)
            {
                Debug.LogWarning("[SEASON-1] No SeasonSystem found in the loaded scenes.");
                return;
            }

            Debug.Log($"[SEASON-1] Previewing {season} (day {day}) on {applied} SeasonSystem instance(s). " +
                      "The day counter is untouched, so this snaps back when the day next advances. " +
                      "Weather is separate - force one from FantasyMerchant/Debug/C07 Weather.");
        }

        /// <summary>There can be more than one SeasonSystem loaded, as there is for WeatherSystem;
        /// setting only the first would leave the HUD and the rules reading different seasons.</summary>
        private static int ApplyToEverySeasonSystem(int day)
        {
            SeasonSystem[] systems = Object.FindObjectsByType<SeasonSystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            int applied = 0;
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i] != null)
                {
                    systems[i].RefreshSeason(day);
                    applied++;
                }
            }

            return applied;
        }

        private static bool RequirePlayMode()
        {
            if (Application.isPlaying)
            {
                return true;
            }

            EditorUtility.DisplayDialog(
                "SEASON-1 Season Preview",
                "Enter Play Mode first, then run this menu again.",
                "OK");
            return false;
        }
    }
}
#endif
