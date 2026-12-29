using System;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    public class DailyCycleSystem : MonoBehaviour
    {
        public static DailyCycleSystem Instance { get; private set; }

        [SerializeField] private SeasonSystem seasonSystem;
        [SerializeField] private WeatherSystem weatherSystem;
        internal WeatherSystem ForecastSource => weatherSystem;
        public int TotalDaysElapsed { get; private set; }
        public event Action<int> OnDayAdvanced;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[DailyCycle] Duplicate DailyCycleSystem detected — destroying duplicate to prevent split day state.");
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Initialize()
        {
            TotalDaysElapsed = 0;
            seasonSystem = EnsureComponent(seasonSystem, nameof(SeasonSystem));
            weatherSystem = EnsureComponent(weatherSystem, nameof(WeatherSystem));
            seasonSystem.Initialize(currentDay: 1);
            weatherSystem.Initialize(currentDay: 1, seasonSystem.CurrentSeason);
        }

        public void AdvanceDay()
        {
            TotalDaysElapsed++;
            int currentDay = TotalDaysElapsed + 1;
            WeatherType weatherEndingYesterday = weatherSystem != null
                ? weatherSystem.CurrentWeather
                : WeatherType.Sunny;
            seasonSystem?.RefreshSeason(currentDay);
            SeasonType seasonForWeather = seasonSystem != null ? seasonSystem.CurrentSeason : SeasonType.Summer;
            FungusWeatherDayTracker.CaptureBeforeWeatherRoll(weatherEndingYesterday);
            weatherSystem?.RollWeather(currentDay, seasonForWeather);
            Debug.Log("[Farm] DailyCycleSystem.AdvanceDay — invoking OnDayAdvanced, TotalDaysElapsed=" + TotalDaysElapsed);
            if (seasonSystem != null && seasonSystem.IsSeasonEndWarning)
            {
                int daysLeft = 40 - seasonSystem.DayInSeason;
                string seasonName = seasonSystem.CurrentSeason.ToString();
                FantasyMerchant.UI.UIManager.Instance?.ShowPrompt(
                    $"⚠️ {seasonName} ends in {daysLeft} day{(daysLeft == 1 ? "" : "s")}!");
            }

            OnDayAdvanced?.Invoke(TotalDaysElapsed);
        }

        /// <summary>Restore from save without firing <see cref="OnDayAdvanced"/> (bootstrap already ran Initialize()).</summary>
        public void ApplyLoadedTotalDaysElapsed(int completedDayTicks)
        {
            TotalDaysElapsed = Mathf.Max(0, completedDayTicks);
            int currentDay = TotalDaysElapsed + 1;
            seasonSystem?.RefreshSeason(currentDay);
            Debug.Log("[Farm] DailyCycleSystem.ApplyLoadedTotalDaysElapsed — TotalDaysElapsed=" + TotalDaysElapsed);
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
