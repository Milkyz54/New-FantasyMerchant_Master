using System;
using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>
    /// In-game clock and calendar. Default scale: 72× (50 real seconds = 1 game hour, 1 game day = 20 real minutes),
    /// synced with TimeSystem driven by GameBootstrapper.secondsPerHour (V9 R7 Q24).
    /// </summary>
    public class GameClock : MonoBehaviour
    {
        private const int MinutesPerHour = 60;
        private const int HoursPerDay = 24;
        private const int DaysPerMonth = 30;
        private const int MonthsPerYear = 12;

        /// <summary>V9 R7 Q24 — real seconds per game hour shared by both clocks. Must equal
        /// GameBootstrapper.secondsPerHour (locked file; 50 approved Q27). Pinned by GameClockTimeSystemSyncV9Tests.</summary>
        public const float SyncedSecondsPerHour = 50f;

        /// <summary>V9 R7 Q24 — the one relationship between the clocks: timeScale = 3600 / secondsPerHour.</summary>
        public static float ResolveTimeScale(float secondsPerHour)
        {
            return secondsPerHour > 0f ? (MinutesPerHour * 60f) / secondsPerHour : DefaultTimeScale;
        }

        /// <summary>3600 / 50 = 72 game minutes per real minute.</summary>
        public const float DefaultTimeScale = (MinutesPerHour * 60f) / SyncedSecondsPerHour;

        /// <summary>Real seconds for one full game day at <see cref="DefaultTimeScale"/> (24 × 50 = 1,200).</summary>
        public const float RealSecondsPerGameDay = HoursPerDay * SyncedSecondsPerHour;

        [SerializeField] private float timeScale = DefaultTimeScale; // V9 R7 Q24: was 60 (60 s/hour, 24 min/day)
        [SerializeField] private int startHour = 6;

        private float _minuteAccumulator;

        public int Hour { get; private set; }
        public int Minute { get; private set; }
        public int Day { get; private set; } = 1;
        public int Month { get; private set; } = 1;
        public int Year { get; private set; } = 1;

        public string TimeString => $"{Hour:D2}:{Minute:D2}";
        public string DateString => $"Day {Day}, Month {Month}, Year {Year}";
        public float TimeScale => timeScale;

        public event Action<int> OnHourChanged;
        public event Action<int> OnDayChanged;
        public event Action OnNewWeek;
        public event Action OnNewMonth;

        private void Update()
        {
            AdvanceRealSeconds(Time.deltaTime);
        }

        /// <summary>
        /// Advances by real seconds at <see cref="TimeScale"/> (what Update does each frame). V9 R8 Q29: while following
        /// TimeSystem, the clock only interpolates minutes inside the current hour (stops at :59) — the hour itself
        /// changes only when TimeSystem ticks, so HUD hour = raid / new-day hour.
        /// </summary>
        public void AdvanceRealSeconds(float realSeconds)
        {
            if (timeScale <= 0f || realSeconds <= 0f)
            {
                return;
            }

            float gameMinutes = realSeconds * timeScale / MinutesPerHour;
            if (IsFollowingTimeSystem)
            {
                float leftInHour = (MinutesPerHour - 1 - Minute) + (1f - _minuteAccumulator) - 0.001f;
                gameMinutes = Mathf.Min(gameMinutes, Mathf.Max(0f, leftInHour));
            }

            AdvanceMinutesInternal(gameMinutes);
        }

        // ---- V9 R8 Q29: TimeSystem is the source of the hour; GameClock follows. ----

        /// <summary>Clock ahead of the source by more than this (minutes) → snap silently instead of fast-forwarding a day.</summary>
        public const int MaxCatchUpMinutes = 12 * MinutesPerHour;

        private TimeSystem _followSource;

        public bool IsFollowingTimeSystem => _followSource != null;

        public bool IsFollowing(TimeSystem source) => source != null && _followSource == source;

        /// <summary>
        /// Start following <paramref name="source"/>. The source is seeded ONCE from this clock's hour (saved time on
        /// load, 06:00 on a new game — TimeSystem itself is not saved), then every source hour tick drives this clock.
        /// </summary>
        public void FollowTimeSystem(TimeSystem source)
        {
            if (_followSource == source)
            {
                return;
            }

            if (_followSource != null)
            {
                _followSource.OnHourChanged -= SyncToSourceHour;
            }

            _followSource = source;
            if (source == null)
            {
                return;
            }

            source.SetHourSilently(Hour);
            source.OnHourChanged -= SyncToSourceHour;
            source.OnHourChanged += SyncToSourceHour;
        }

        /// <summary>Move to <paramref name="sourceHour"/>:00. Normal case = 1 minute forward (from :59), firing the usual
        /// hour/day events; a larger gap (pause, missed ticks) fast-forwards and fires each event once; a clock that is
        /// ahead of the source snaps back silently.</summary>
        public void SyncToSourceHour(int sourceHour)
        {
            int target = Mathf.Clamp(sourceHour, 0, HoursPerDay - 1) * MinutesPerHour;
            int now = Hour * MinutesPerHour + Minute;
            int forward = (target - now + HoursPerDay * MinutesPerHour) % (HoursPerDay * MinutesPerHour);
            _minuteAccumulator = 0f;
            if (forward == 0)
            {
                return;
            }

            if (forward > MaxCatchUpMinutes)
            {
                Hour = Mathf.Clamp(sourceHour, 0, HoursPerDay - 1);
                Minute = 0;
                DayNightSystem dayNight = GetComponent<DayNightSystem>();
                if (dayNight != null)
                {
                    dayNight.SyncLastObservedHourFromClock();
                }

                return;
            }

            for (int i = 0; i < forward; i++)
            {
                AdvanceOneMinute();
            }
        }

        private void OnDestroy()
        {
            if (_followSource != null)
            {
                _followSource.OnHourChanged -= SyncToSourceHour;
            }
        }

        // ---- end V9 R8 Q29 ----

        /// <summary>Advance game time by whole minutes (tests and tooling).</summary>
        public void AdvanceMinutes(int minutes)
        {
            if (minutes <= 0)
            {
                return;
            }

            AdvanceMinutesInternal(minutes);
        }

        /// <summary>Set clock to a specific time without firing calendar rollovers beyond hour/day edges.</summary>
        public void SetTime(int hour, int minute, int day = 1, int month = 1, int year = 1)
        {
            Hour = Mathf.Clamp(hour, 0, HoursPerDay - 1);
            Minute = Mathf.Clamp(minute, 0, MinutesPerHour - 1);
            Day = Mathf.Max(1, day);
            Month = Mathf.Clamp(month, 1, MonthsPerYear);
            Year = Mathf.Max(1, year);
            _minuteAccumulator = 0f;
        }

        public void ResetToStart()
        {
            Hour = Mathf.Clamp(startHour, 0, HoursPerDay - 1);
            Minute = 0;
            Day = 1;
            Month = 1;
            Year = 1;
            _minuteAccumulator = 0f;
        }

        private void AdvanceMinutesInternal(float minutes)
        {
            if (minutes <= 0f)
            {
                return;
            }

            _minuteAccumulator += minutes;
            while (_minuteAccumulator >= 1f)
            {
                int wholeMinutes = Mathf.FloorToInt(_minuteAccumulator);
                _minuteAccumulator -= wholeMinutes;
                if (wholeMinutes <= 0)
                {
                    wholeMinutes = 1;
                    _minuteAccumulator = 0f;
                }

                for (int i = 0; i < wholeMinutes; i++)
                {
                    AdvanceOneMinute();
                }
            }
        }

        private void AdvanceOneMinute()
        {
            Minute++;
            if (Minute < MinutesPerHour)
            {
                return;
            }

            Minute = 0;
            Hour++;
            if (Hour >= HoursPerDay)
            {
                Hour = 0;
                AdvanceDay();
            }

            OnHourChanged?.Invoke(Hour);
        }

        private void AdvanceDay()
        {
            Day++;
            if (Day > DaysPerMonth)
            {
                Day = 1;
                Month++;
                if (Month > MonthsPerYear)
                {
                    Month = 1;
                    Year++;
                }

                OnNewMonth?.Invoke();
            }

            if ((Day - 1) % 7 == 0 && Day > 1)
            {
                OnNewWeek?.Invoke();
            }

            OnDayChanged?.Invoke(Day);
        }
    }
}
