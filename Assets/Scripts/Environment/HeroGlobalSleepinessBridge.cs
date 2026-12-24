using System;
using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Environment
{
    /// <summary>
    /// At 02:00 game time, show sleepiness and auto-warp home to sleep; wake at 06:00 via <see cref="GameClockSleepBridge"/>.
    /// </summary>
    public sealed class HeroGlobalSleepinessBridge : MonoBehaviour
    {
        private const int SleepinessHour = 2;
        private static readonly Vector3 MainHouseDoorWorld = new Vector3(-1.5f, -1.8f, 0f);

        private static HeroGlobalSleepinessBridge _instance;
        private int _lastForcedSleepDayKey = -1;
        private bool _sequenceRunning;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(HeroGlobalSleepinessBridge));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<HeroGlobalSleepinessBridge>();
        }

        private void OnEnable()
        {
            SubscribeClock();
        }

        private void OnDisable()
        {
            UnsubscribeClock();
        }

        private void SubscribeClock()
        {
            GameClock clock = UnityEngine.Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock != null)
            {
                clock.OnHourChanged -= HandleHourChanged;
                clock.OnHourChanged += HandleHourChanged;
            }
        }

        private void UnsubscribeClock()
        {
            GameClock clock = UnityEngine.Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock != null)
            {
                clock.OnHourChanged -= HandleHourChanged;
            }
        }

        private void HandleHourChanged(int hour)
        {
            if (hour != SleepinessHour || _sequenceRunning)
            {
                return;
            }

            GameClock clock = UnityEngine.Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == null)
            {
                return;
            }

            int dayKey = clock.Year * 10000 + clock.Month * 100 + clock.Day;
            if (dayKey == _lastForcedSleepDayKey)
            {
                return;
            }

            _lastForcedSleepDayKey = dayKey;
            StartCoroutine(RunForcedSleepRoutine());
        }

        private IEnumerator RunForcedSleepRoutine()
        {
            _sequenceRunning = true;
            UIManager.Instance?.ShowGlobalStatus("So sleepy... Time to go home to bed.");

            yield return EnsureMainAndHouseInterior();
            TrySetBedWakeAnchor();

            bool wakeComplete = false;
            Action onWake = () => wakeComplete = true;
            SleepSequence.OnWakeFadeToClearComplete += onWake;

            UIManager.Instance?.ShowGlobalStatus("Fast asleep at home...");
            SleepSequence.Begin();

            while (!wakeComplete)
            {
                yield return null;
            }

            SleepSequence.OnWakeFadeToClearComplete -= onWake;
            _sequenceRunning = false;
        }

        private static IEnumerator EnsureMainAndHouseInterior()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                CityNavContext.SetEntering(MainHouseDoorWorld);
                ZoneSceneTeleport.LoadSceneWithSpawn(CityNavContext.MainSceneName, MainHouseDoorWorld);
                yield return null;
                yield return null;
            }

            PlayerStats player = PlayerStats.Instance ??
                UnityEngine.Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (player != null)
            {
                player.transform.position = MainHouseDoorWorld;
            }

            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior != null && !interior.IsInsideHouse)
            {
                interior.TryEnterHouseFromDoor(MainHouseDoorWorld);
            }

            yield return null;
        }

        private static void TrySetBedWakeAnchor()
        {
            GameObject bed = GameObject.Find("Bed");
            if (bed == null)
            {
                return;
            }

            HouseInteriorRuntimeState.SetPendingWakeWorldPosition(bed.transform.position);
        }
    }
}
