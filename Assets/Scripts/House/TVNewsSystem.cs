using System;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Daily news lines for placed TVs. Regenerates when the in-game day advances.
    /// </summary>
    public sealed class TVNewsSystem : MonoBehaviour
    {
        private const string HostObjectName = "__TVNewsSystem";

        public static TVNewsSystem Instance { get; private set; }

        [Serializable]
        public class DailyNews
        {
            public int gameDayIndex;
            public string weatherLine;
            public string marketHighlightLine;
            public string upcomingEventLine;
        }

        private DailyNews todaysNews;

        public static void EnsureHost()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject go = new GameObject(HostObjectName);
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<TVNewsSystem>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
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

        public DailyNews GetTodaysNews()
        {
            return todaysNews;
        }

        public void EnsureNewsForCurrentDay()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            int dayTick = cycle != null ? cycle.TotalDaysElapsed : 0;
            if (todaysNews != null && todaysNews.gameDayIndex == dayTick)
            {
                return;
            }

            RegenerateForDay(dayTick);
        }

        public void RegenerateForDay(int gameDayIndex)
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            WeatherSystem weather = FantasyMerchant.Farm.DailyCycleEnvironmentResolver.ResolveWeatherSystem(cycle);
            var season = Economy.SeasonalPriceRules.ResolveCurrentSeason(cycle);
            string tip = "Check today's sell quote at the shop.";
            if (season == SeasonType.Rainy && weather != null && weather.CurrentWeather == WeatherType.HeavyRain)
                tip = "Heavy rain favors golden mushrooms in new forest spawns.";
            if (season == SeasonType.Winter && weather != null && weather.CurrentWeather == WeatherType.Freezing)
                tip = "Freezing weather favors ice fish in new forest spawns.";
            string weatherWord = weather != null ? weather.CurrentWeather.ToString() : "calm";

            todaysNews = new DailyNews
            {
                gameDayIndex = gameDayIndex,
                weatherLine = "Weather outlook: " + weatherWord + ".",
                marketHighlightLine = tip,
                upcomingEventLine = "Coming up: festival prep, dungeon notices, and merchant gossip."
            };
        }

        public bool ShowNewsPopup()
        {
            EnsureNewsForCurrentDay();
            if (todaysNews == null)
            {
                return false;
            }

            FantasyMerchant.UI.TVNewsPanel.ShowNews();
            return true;
        }
    }
}
