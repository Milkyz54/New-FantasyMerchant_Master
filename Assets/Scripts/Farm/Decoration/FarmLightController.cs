using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-5 — auto ON/OFF for farm path lights via <see cref="GameClock.OnHourChanged"/> only.</summary>
    public sealed class FarmLightController : MonoBehaviour
    {
        private GameClock clock;
        private bool lightsOn;
        private int lastKnownPathLightVisualCount = -1;
        private int lastAppliedClockHour = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<FarmLightController>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmLightController));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<FarmLightController>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
            TryBindClock();
            SyncFromCurrentHour();
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            UnbindClock();
        }

        private void Update()
        {
            TryBindClock();
            TryApplyForCurrentClockHour();
        }

        private void LateUpdate()
        {
            int count = FarmPathLightVisualSyncBridge.CountPathLightVisualsInActiveScene();
            if (count == lastKnownPathLightVisualCount)
            {
                return;
            }

            lastKnownPathLightVisualCount = count;
            FarmPathLightVisualSyncBridge.EnsureComponentsInActiveScene();
            ApplyCurrentLightState();
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            lastKnownPathLightVisualCount = -1;
            SyncFromCurrentHour();
        }

        private void TryBindClock()
        {
            GameClock foundClock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (foundClock == clock)
            {
                return;
            }

            UnbindClock();
            clock = foundClock;
            if (clock != null)
            {
                clock.OnHourChanged += HandleHourChanged;
            }

            lastAppliedClockHour = -1;
            SyncFromCurrentHour();
        }

        private void UnbindClock()
        {
            if (clock != null)
            {
                clock.OnHourChanged -= HandleHourChanged;
            }

            clock = null;
            lastAppliedClockHour = -1;
        }

        private void HandleHourChanged(int hour)
        {
            ApplyScheduleForHour(hour);
        }

        private void TryApplyForCurrentClockHour()
        {
            if (clock == null)
            {
                return;
            }

            ApplyScheduleForHour(clock.Hour);
        }

        private void ApplyScheduleForHour(int hour)
        {
            if (hour == lastAppliedClockHour)
            {
                return;
            }

            lastAppliedClockHour = hour;
            if (FarmLightControllerRules.ShouldLightsBeOnAtHour(hour))
            {
                TurnOnAll();
            }
            else
            {
                TurnOffAll();
            }
        }

        public void TurnOnAll()
        {
            lightsOn = true;
            FarmPathLightVisualSyncBridge.ApplyLightsOnToActiveScene(true);
        }

        public void TurnOffAll()
        {
            lightsOn = false;
            FarmPathLightVisualSyncBridge.ApplyLightsOnToActiveScene(false);
        }

        private void SyncFromCurrentHour()
        {
            if (clock == null)
            {
                lastAppliedClockHour = -1;
                return;
            }

            lastAppliedClockHour = -1;
            ApplyScheduleForHour(clock.Hour);
        }

        private void ApplyCurrentLightState()
        {
            if (lightsOn)
            {
                TurnOnAll();
            }
            else
            {
                TurnOffAll();
            }
        }
    }
}
