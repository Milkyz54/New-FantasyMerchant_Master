using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>
    /// Shows the 30-day month report when <see cref="GameClock.OnNewMonth"/> fires, then starts the
    /// next month's totals.
    ///
    /// Owner decision 2026-11-29: a month is GameClock's 30 days, not the 40-day season on the HUD.
    /// The clock already raises the event and nothing listened to it; the panel is the existing daily
    /// one, reused through its text page so no second modal has to be built and wired.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MonthlySummaryHost : MonoBehaviour
    {
        private static MonthlySummaryHost s_instance;
        private GameClock boundClock;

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

        private void OnDestroy()
        {
            Unbind();
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void Update()
        {
            // The clock is spawned by the bootstrap and replaced across scene loads, so rebind rather
            // than resolving once.
            GameClock clock = FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);

            if (clock == boundClock)
            {
                return;
            }

            Unbind();
            boundClock = clock;
            if (boundClock != null)
            {
                boundClock.OnNewMonth += HandleNewMonth;
            }
        }

        private void Unbind()
        {
            if (boundClock != null)
            {
                boundClock.OnNewMonth -= HandleNewMonth;
                boundClock = null;
            }
        }

        private void HandleNewMonth()
        {
            // OnNewMonth fires after Month has already advanced, so the month that just ended is the
            // one before it.
            int endedMonth = boundClock != null ? Mathf.Max(1, boundClock.Month - 1) : 1;
            string report = MonthlySummaryTracker.BuildReport(endedMonth);
            MonthlySummaryTracker.ResetMonth();

            DailySummaryPanel panel = FindFirstObjectByType<DailySummaryPanel>(FindObjectsInactive.Include);
            if (panel != null)
            {
                panel.ShowTextPage(report, null);
                return;
            }

            // No panel in this scene — the report is still worth seeing.
            Debug.Log($"[MonthlySummary]\n{report}");
        }
    }
}
