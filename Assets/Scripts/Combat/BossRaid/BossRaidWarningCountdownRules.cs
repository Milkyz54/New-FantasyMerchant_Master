using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>
    /// §NC — the "boss raid incoming" countdown shown before a raid starts.
    ///
    /// The scene panel <c>RaidAlertUI</c> lives only in Main.unity, under the main Canvas, and nothing
    /// creates it at runtime. Raids happen in CityIndoor, so <c>BossRaidAlertUiGuard.Resolve</c> finds
    /// nothing there and the warning panel never appeared — only a single transient status line did.
    /// Pinning the panel is not an option: its root is the main Canvas, so DontDestroyOnLoad would drag
    /// the whole Main HUD into CityIndoor.
    ///
    /// So the countdown is text through <c>UIManager.ShowGlobalStatus</c>, which works in any scene.
    /// Only the last few seconds tick, so a 60 s warning does not spam sixty lines.
    /// </summary>
    public static class BossRaidWarningCountdownRules
    {
        /// <summary>How many seconds before the raid the per-second countdown starts.</summary>
        public const int MaxCountdownSeconds = 10;

        public static int ResolveCountdownStartSeconds(float waveWarningSeconds)
        {
            if (waveWarningSeconds <= 0f)
            {
                return 0;
            }

            return Mathf.Clamp(Mathf.FloorToInt(waveWarningSeconds), 1, MaxCountdownSeconds);
        }

        /// <summary>Quiet time before the countdown begins, so a long warning does not tick throughout.</summary>
        public static float ResolveDelayBeforeCountdown(float waveWarningSeconds)
        {
            return Mathf.Max(0f, waveWarningSeconds - ResolveCountdownStartSeconds(waveWarningSeconds));
        }

        public static string FormatCountdownMessage(string bossId, int secondsLeft)
        {
            string boss = NameOf(bossId);
            int seconds = Mathf.Max(0, secondsLeft);
            return $"Boss raid incoming in {seconds}s — {boss}. Defend the Commerce Zone!";
        }

        public static string FormatArrivalMessage(string bossId)
        {
            return $"Boss raid arriving now — {NameOf(bossId)}!";
        }

        private static string NameOf(string bossId) => string.IsNullOrWhiteSpace(bossId) ? "Boss" : World.WorldArtCatalog.RaidBossName(bossId);
    }
}
