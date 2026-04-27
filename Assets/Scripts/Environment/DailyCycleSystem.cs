using System;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    public class DailyCycleSystem : MonoBehaviour
    {
        [SerializeField] private SeasonSystem seasonSystem;
        [SerializeField] private WeatherSystem weatherSystem;
        public int TotalDaysElapsed { get; private set; }
        public event Action<int> OnDayAdvanced;

        public void Initialize()
        {
            TotalDaysElapsed = 0;
            seasonSystem = EnsureComponent(seasonSystem, nameof(SeasonSystem));
            weatherSystem = EnsureComponent(weatherSystem, nameof(WeatherSystem));
            seasonSystem.Initialize(currentDay: 1);
            weatherSystem.Initialize(currentDay: 1);
        }

        public void AdvanceDay()
        {
            TotalDaysElapsed++;
            int currentDay = TotalDaysElapsed + 1;
            seasonSystem?.RefreshSeason(currentDay);
            weatherSystem?.RollWeather(currentDay);
            OnDayAdvanced?.Invoke(TotalDaysElapsed);
        }

        public float GetGrowthMultiplier()
        {
            float season = seasonSystem != null ? seasonSystem.GetGrowthMultiplier() : 1f;
            float weather = weatherSystem != null ? weatherSystem.GetGrowthMultiplier() : 1f;
            return season * weather;
        }

        public float GetMarketMultiplier()
        {
            float season = seasonSystem != null ? seasonSystem.GetMarketMultiplier() : 1f;
            float weather = weatherSystem != null ? weatherSystem.GetMarketMultiplier() : 1f;
            return season * weather;
        }

        public float GetSeasonMarketMultiplier()
        {
            return seasonSystem != null ? seasonSystem.GetMarketMultiplier() : 1f;
        }

        private T EnsureComponent<T>(T current, string name) where T : Component
        {
            if (current != null)
            {
                return current;
            }

            var go = new GameObject(name);
            return go.AddComponent<T>();
        }
    }
}
