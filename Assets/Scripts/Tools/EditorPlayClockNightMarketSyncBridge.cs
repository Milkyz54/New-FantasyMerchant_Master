#if UNITY_EDITOR
using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tools
{
    /// <summary>Syncs night market + day/night after editor clock jumps (§HS11).</summary>
    public static class EditorPlayClockNightMarketSyncBridge
    {
        public static void SyncAfterClockEdit()
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == null)
            {
                return;
            }

            DayNightSystem dayNight = Object.FindFirstObjectByType<DayNightSystem>(FindObjectsInactive.Include);
            dayNight?.SyncLastObservedHourFromClock();

            NightMarketController market = clock.GetComponent<NightMarketController>();
            if (market == null)
            {
                market = Object.FindFirstObjectByType<NightMarketController>(FindObjectsInactive.Include);
            }

            market?.SyncFromClock();
            NightMarketRuntimeResyncBridge.Resync(SceneManager.GetActiveScene());
        }
    }
}
#endif
