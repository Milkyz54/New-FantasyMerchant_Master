using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>§U6-M4/M5 — bottom-left popup when night market window opens with/without power.</summary>
    public sealed class UtilityNightMarketNoticeBridge : MonoBehaviour
    {
        private GameClock boundClock;
        private bool notifiedBlockedThisWindow;
        private bool notifiedOpenThisWindow;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<UtilityNightMarketNoticeBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(UtilityNightMarketNoticeBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<UtilityNightMarketNoticeBridge>();
        }

        private void Update()
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == boundClock)
            {
                return;
            }

            Unbind();
            boundClock = clock;
            if (boundClock != null)
            {
                boundClock.OnHourChanged += HandleHourChanged;
                HandleHourChanged(boundClock.Hour);
            }
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (boundClock != null)
            {
                boundClock.OnHourChanged -= HandleHourChanged;
                boundClock = null;
            }
        }

        private void HandleHourChanged(int hour)
        {
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name is "OpenSea" or "Pearlmere" or "Plumhollow" or "PawprintHarbor") return; // nobody walks to a market from there
            bool scheduleOpen = NightMarketController.ShouldNightMarketBeOpen(hour);
            bool hasPower = UtilityNightMarketPowerRules.CanOpenNightMarket();
            string message = UtilityNightMarketNoticeRules.TryConsumeNotice(
                scheduleOpen,
                hasPower,
                ref notifiedBlockedThisWindow,
                ref notifiedOpenThisWindow);
            if (!string.IsNullOrEmpty(message))
            {
                UtilityBottomLeftNoticePanel.Show(message);
            }
        }
    }
}
