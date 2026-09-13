using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;
using TimeSystem = FantasyMerchant.Core.TimeSystem;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac4 — respawn pedestrians when day/night or peak changes population count.</summary>
    public sealed class PedestrianDayNightRespawnBridge : MonoBehaviour
    {
        private DayNightSystem _dayNight;
        private GameClock _clock;
        private TimeSystem _timeSystem;
        private int _lastTargetCount = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<PedestrianDayNightRespawnBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(PedestrianDayNightRespawnBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<PedestrianDayNightRespawnBridge>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SleepSequence.OnWakeFadeToClearComplete += HandleWake;
            TryBindClock();
            TrySyncActiveCityIndoor();
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SleepSequence.OnWakeFadeToClearComplete -= HandleWake;
            UnbindClock();
        }

        private void Update()
        {
            TryBindClock();
            Scene scene = SceneManager.GetActiveScene();
            PedestrianGradualPopulationFlush.Tick(scene);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TrySyncForScene(scene);
        }

        private void HandleWake()
        {
            TrySyncActiveCityIndoor();
        }

        private void TryBindClock()
        {
            DayNightSystem dayNight = Object.FindFirstObjectByType<DayNightSystem>(FindObjectsInactive.Include);
            if (dayNight == null)
            {
                return;
            }

            GameClock clock = dayNight.GetComponent<GameClock>();
            if (clock == null)
            {
                return;
            }

            TimeSystem legacyTime = Object.FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);

            if (_dayNight == dayNight && _clock == clock && _timeSystem == legacyTime)
            {
                return;
            }

            UnbindClock();
            _dayNight = dayNight;
            _clock = clock;
            _timeSystem = legacyTime;
            if (_clock != null)
            {
                _clock.OnHourChanged += HandleHourChanged;
            }

            if (_dayNight != null)
            {
                _dayNight.OnDayNightChanged += HandleDayNightChanged;
            }

            if (_timeSystem != null)
            {
                _timeSystem.OnHourChanged += HandleHourChanged;
            }
        }

        private void UnbindClock()
        {
            if (_clock != null)
            {
                _clock.OnHourChanged -= HandleHourChanged;
            }

            if (_dayNight != null)
            {
                _dayNight.OnDayNightChanged -= HandleDayNightChanged;
            }

            if (_timeSystem != null)
            {
                _timeSystem.OnHourChanged -= HandleHourChanged;
            }

            _clock = null;
            _dayNight = null;
            _timeSystem = null;
        }

        private void HandleHourChanged(int hour)
        {
            TrySyncActiveCityIndoor();
        }

        private void HandleDayNightChanged(bool isNight)
        {
            TrySyncActiveCityIndoor();
        }

        private void TrySyncActiveCityIndoor()
        {
            TrySyncForScene(SceneManager.GetActiveScene());
        }

        private void TrySyncForScene(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (GameObject.Find(CityIndoorCommercialZoneLayoutRules.ShopLaneName) == null)
            {
                return;
            }

            int target = PedestrianDayNightRespawnRules.GetTargetPopulationCount();
            PedestrianGradualPopulationFlush.SetDesiredTarget(target);

            int current = PedestrianPopulationTransitionCoordinator.CountPopulation();
            if (!PedestrianDayNightRespawnRules.ShouldRefreshPopulation(_lastTargetCount, target)
                && current == target)
            {
                return;
            }

            _lastTargetCount = target;
            PedestrianPopulationTransitionCoordinator.ApplyTargetCount(scene, target);
            PedestrianGradualPopulationFlush.Tick(scene);
        }
    }
}
