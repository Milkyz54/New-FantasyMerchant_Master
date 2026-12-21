using FantasyMerchant.Environment;
using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Says the HeavyRain line of <see cref="HeroSpeechHeavyRainRules"/> through <see cref="HeroSpeechBubble"/>,
    /// the same way <see cref="HeroSpeechBubbleSynergySubscribeBridge"/> says the synergy lines. Outdoors means what
    /// it means for walking speed (§20.6): Main, ForestZone and LakeZone, outside the house.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HeroSpeechBubbleHeavyRainBridge : MonoBehaviour
    {
        private const string HostObjectName = "__HeroSpeechBubbleHeavyRainBridge";
        private const float PollSeconds = 0.5f;

        private static int lastSpokenDayIndex = -1;

        private WeatherSystem cachedWeather;
        private float nextPollTime;
        private float outdoorSince = -1f;

        public static int LastSpokenDayIndex => lastSpokenDayIndex;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            lastSpokenDayIndex = -1;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<HeroSpeechBubbleHeavyRainBridge>();
        }

        private void Update()
        {
            if (Time.time < nextPollTime)
            {
                return;
            }

            nextPollTime = Time.time + PollSeconds;
            WeatherSystem weather = ResolveWeather();
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            HouseInteriorManager house = HouseInteriorManager.Instance;
            Scene active = SceneManager.GetActiveScene();
            bool outdoor = WeatherOutdoorScopeRules.IsOutdoor(
                active.IsValid() ? active.name : string.Empty,
                house != null && house.IsInsideHouse);
            if (weather == null || cycle == null || !outdoor)
            {
                outdoorSince = -1f;
                return;
            }

            if (outdoorSince < 0f)
            {
                outdoorSince = Time.time;
            }

            if (!HeroSpeechHeavyRainRules.ShouldSpeak(
                    weather.CurrentWeather,
                    true,
                    cycle.TotalDaysElapsed,
                    lastSpokenDayIndex,
                    Time.time - outdoorSince))
            {
                return;
            }

            lastSpokenDayIndex = cycle.TotalDaysElapsed;
            HeroSpeechBubble.ShowTrigger(HeroSpeechHeavyRainRules.TriggerId);
        }

        private WeatherSystem ResolveWeather()
        {
            if (cachedWeather == null)
            {
                cachedWeather = FindFirstObjectByType<WeatherSystem>(FindObjectsInactive.Include);
            }

            return cachedWeather;
        }
    }
}
