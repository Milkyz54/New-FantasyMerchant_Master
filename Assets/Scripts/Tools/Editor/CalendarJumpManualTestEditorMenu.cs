#if UNITY_EDITOR
using FantasyMerchant.Environment;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Owner 2026-12-21: the rainy-season work (fungus after heavy rain, the fungicide at the Seed Shop) could only be
    /// tried after forty days of play, and SEASON-1 is a preview that snaps back at the next night. This moves the real
    /// calendar to the last evening of a season, so one night in bed brings the next season in the way play does (HUD,
    /// weather roll, forest spawns). Loans and upkeep count nights actually slept, so nothing falls overdue. It is a real
    /// move: the next sleep writes the new day into the save, so use it on a game started for testing.
    /// </summary>
    public static class CalendarJumpManualTestEditorMenu
    {
        private const string Root = "FantasyMerchant/Debug/SEASON-2 Jump The Calendar (saved at the next sleep)/";
        private const string RainsPath = Root + "Day 40 - sleep once for the rains (day 41)";
        private const string WinterPath = Root + "Day 80 - sleep once for winter (day 81)";

        [MenuItem(RainsPath, false, 2230)]
        private static void JumpToDay40() => JumpTo(40);

        [MenuItem(WinterPath, false, 2231)]
        private static void JumpToDay80() => JumpTo(80);

        [MenuItem(RainsPath, true)]
        private static bool CanJumpToDay40() => Application.isPlaying;

        [MenuItem(WinterPath, true)]
        private static bool CanJumpToDay80() => Application.isPlaying;

        private static void JumpTo(int day)
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            if (cycle == null)
            {
                Debug.LogWarning("[SEASON-2] No DailyCycleSystem in the scene; enter Play Mode in Main first.");
                return;
            }

            cycle.ApplyLoadedTotalDaysElapsed(day - 1);
            int seasons = 0;
            foreach (SeasonSystem season in Object.FindObjectsByType<SeasonSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                season.RefreshSeason(day);
                seasons++;
            }

            Debug.Log($"[SEASON-2] The calendar is on day {day} ({seasons} SeasonSystem). Sleep once to start day {day + 1}; " +
                      "that night's save keeps the new day.");
        }
    }
}
#endif
