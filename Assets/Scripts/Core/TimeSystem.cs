using System;
using UnityEngine;

namespace FantasyMerchant.Core
{
    public class TimeSystem : MonoBehaviour
    {
        [SerializeField] private int startHour = 6;
        [SerializeField] private int startDay = 1;

        public int CurrentHour { get; private set; }
        public int CurrentDay { get; private set; }
        public event Action<int> OnHourChanged;

        public void Initialize()
        {
            CurrentHour = Mathf.Clamp(startHour, 0, 23);
            CurrentDay = Mathf.Max(1, startDay);
        }

        /// <summary>V9 R8 Q29 — set the hour WITHOUT OnHourChanged and without touching the day (seed from the saved
        /// GameClock hour; sleep wake 06:00). The next AdvanceHour continues from here, so no extra day is advanced.</summary>
        public void SetHourSilently(int hour)
        {
            CurrentHour = Mathf.Clamp(hour, 0, 23);
        }

        public void AdvanceHour()
        {
            CurrentHour++;
            if (CurrentHour >= 24)
            {
                CurrentHour = 0;
                CurrentDay++;
            }

            OnHourChanged?.Invoke(CurrentHour);
        }
    }
}
