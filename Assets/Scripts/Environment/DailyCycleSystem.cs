using System;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    public class DailyCycleSystem : MonoBehaviour
    {
        public int TotalDaysElapsed { get; private set; }
        public event Action<int> OnDayAdvanced;

        public void Initialize()
        {
            TotalDaysElapsed = 0;
        }

        public void AdvanceDay()
        {
            TotalDaysElapsed++;
            OnDayAdvanced?.Invoke(TotalDaysElapsed);
        }
    }
}
