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
