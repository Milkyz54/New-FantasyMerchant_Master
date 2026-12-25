using FantasyMerchant.City;
using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>After sleep wake, reset in-game clock to 06:00.</summary>
    public sealed class GameClockSleepBridge : MonoBehaviour
    {
        /// <summary>When the hero gets up, and the hour from which the money lender writes and comes.</summary>
        public const int WakeHour = 6;

        private static GameClockSleepBridge _instance;
        private static int _heldUntilFrame = -1;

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

        /// <summary>
        /// Call every frame while a day's summary waits to be closed. The clock does not stop for it: left
        /// open, it reached raid hours, and then midnight, which ended another day and charged for it.
        /// </summary>
        public static void HoldAtWakeHour()
        {
            TimeSystem time = Object.FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
            if (time == null)
            {
                return;
            }

            // The clock catches up on all the hours it is owed within one frame, and the next call here
            // would come after midnight. So each hour is turned back as it strikes, until a frame passes
            // without anyone asking. Subscribed afresh each time to run after everyone else, GameClock too.
            time.OnHourChanged -= TurnBackWhileHeld;
            time.OnHourChanged += TurnBackWhileHeld;
            _heldUntilFrame = Time.frameCount + 1;

            if (time.CurrentHour != WakeHour)
            {
                ApplyWakeClockReset();
            }
        }

        private static void TurnBackWhileHeld(int hour)
        {
            if (Time.frameCount <= _heldUntilFrame)
            {
                ApplyWakeClockReset();
            }
        }

        public static void ApplyWakeClockReset()
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == null)
            {
                return;
            }

            clock.SetTime(WakeHour, 0, clock.Day, clock.Month, clock.Year);

            // V9 R8 Q29: TimeSystem is the source of the hour — wake it at 06:00 too (silently), otherwise the clock
            // follower would jump back to the pre-sleep hour on the next tick.
            TimeSystem time = Object.FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
            if (time != null)
            {
                time.SetHourSilently(WakeHour);
            }

            DayNightSystem dayNight = clock.GetComponent<DayNightSystem>();
            if (dayNight != null)
            {
                dayNight.SyncLastObservedHourFromClock();
            }

            // Before the night is saved, so that what he broke is in the save.
            LoanApeSabotageExecutor.ComeWithTheMorning();
        }
    }
}
