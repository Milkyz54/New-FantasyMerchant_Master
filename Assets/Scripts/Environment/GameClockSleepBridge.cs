using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>After sleep wake, reset in-game clock to 06:00.</summary>
    public sealed class GameClockSleepBridge : MonoBehaviour
    {
        private static GameClockSleepBridge _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(GameClockSleepBridge));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<GameClockSleepBridge>();
        }

        private void OnEnable()
        {
            SleepSequence.OnWakeFadeToClearComplete += HandleWake;
        }

        private void OnDisable()
        {
            SleepSequence.OnWakeFadeToClearComplete -= HandleWake;
        }

        private static void HandleWake()
        {
            ApplyWakeClockReset();
        }

        public static void ApplyWakeClockReset()
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == null)
            {
                return;
            }

            clock.SetTime(6, 0, clock.Day, clock.Month, clock.Year);
        }
    }
}
