using System;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>
    /// In-game clock and calendar. Default scale: 60× (1 real minute = 1 game hour).
    /// </summary>
    public class GameClock : MonoBehaviour
    {
        private const int MinutesPerHour = 60;
        private const int HoursPerDay = 24;
        private const int DaysPerMonth = 30;
        private const int MonthsPerYear = 12;

        [SerializeField] private float timeScale = 60f;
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
            if (timeScale <= 0f)
            {
                return;
            }

            // 1 real second at 60× → 1 game minute.
            float gameMinutes = Time.deltaTime * timeScale / MinutesPerHour;
            AdvanceMinutesInternal(gameMinutes);
        }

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
