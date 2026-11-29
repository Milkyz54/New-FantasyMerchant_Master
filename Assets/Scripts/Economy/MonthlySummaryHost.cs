using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>
    /// Shows the 30-day month report once the last day of a month has been recorded.
    ///
    /// It first listened to <c>GameClock.OnNewMonth</c>, which was wrong: that clock advances its day
    /// from its own Update on real elapsed time, while the day the player lives through comes from
    /// <c>DailyCycleSystem.TotalDaysElapsed</c> and moves when they sleep. Thirty sleeps never fired
    /// it. The boundary now comes from <see cref="MonthlySummaryTracker"/>, off the same day number
    /// the daily report prints.
    ///
    /// The panel is the existing daily one, reused through its text page, so no second modal has to
    /// be built and wired.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MonthlySummaryHost : MonoBehaviour
    {
        private static MonthlySummaryHost s_instance;
        private string pendingReport;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_instance != null)
            {
                return;
            }

            var go = new GameObject(nameof(MonthlySummaryHost));
            DontDestroyOnLoad(go);
            s_instance = go.AddComponent<MonthlySummaryHost>();
        }

        private void OnEnable()
        {
            MonthlySummaryTracker.MonthCompleted += HandleMonthCompleted;
        }

        private void OnDisable()
        {
            MonthlySummaryTracker.MonthCompleted -= HandleMonthCompleted;
        }

        private void OnDestroy()
        {
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void HandleMonthCompleted(int monthNumber, string report)
        {
            // The daily conclusion is on screen at this moment, so the month page waits for it to
            // close rather than replacing it.
            pendingReport = report;
            Debug.Log($"[MonthlySummary] Month {monthNumber} complete.\n{report}");
        }

        private void Update()
        {
            if (string.IsNullOrEmpty(pendingReport))
            {
                return;
            }

            DailySummaryPanel panel = FindFirstObjectByType<DailySummaryPanel>(FindObjectsInactive.Include);
            if (panel == null)
            {
                return;
            }

            if (panel.gameObject.activeInHierarchy)
            {
                return; // the daily page is still up
            }

            string report = pendingReport;
            pendingReport = null;
            panel.ShowTextPage(report, null);
        }
    }
}
