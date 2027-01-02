using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Player
{
    public class StaminaDepletionHandler : MonoBehaviour
    {
        public static StaminaDepletionHandler Instance { get; private set; }

        [SerializeField] private float messageDurationSeconds = 2f;
        [SerializeField] private string midnightMessage = "It's midnight... time to head home. Night";
        [SerializeField] private string mainSceneName = "Main";
        [SerializeField] private string houseSpawnTag = "HouseSpawn";

        private bool transitioning;

        /// <summary>The hero is being brought home and to bed.</summary>
        public bool Busy => transitioning;

        private PlayerStats _boundStats;
        private TimeSystem _boundTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject go = new GameObject("StaminaDepletionHandler");
            go.AddComponent<StaminaDepletionHandler>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            // It is created once, when the game starts, and rebinds itself on every sceneLoaded - but
            // it lived in the first scene, so the first door destroyed it and from then on midnight
            // passed without anyone going to bed.
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }

            SceneManager.sceneLoaded += HandleSceneLoaded;
            BindSystems();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
            }

            UnbindSystems();
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            BindSystems();
        }

        private void BindSystems()
        {
            UnbindSystems();

            _boundStats = PlayerStats.Instance;
            if (_boundStats != null)
            {
                _boundStats.OnStaminaDepleted += HandleStaminaDepleted;
            }

            _boundTime = ResolveSystem<TimeSystem>();
            if (_boundTime != null)
            {
                _boundTime.OnHourChanged += HandleHourChanged;
            }
        }

        private void UnbindSystems()
        {
            if (_boundStats != null)
            {
                _boundStats.OnStaminaDepleted -= HandleStaminaDepleted;
                _boundStats = null;
            }

            if (_boundTime != null)
            {
                _boundTime.OnHourChanged -= HandleHourChanged;
                _boundTime = null;
            }
        }

        /// <summary>
        /// Plan V9 §22.4: at zero stamina the hero cannot attack until they rest or eat. This used to
        /// send them home and end the day; the owner chose the plan on 2026-12-19.
        /// </summary>
        private void HandleStaminaDepleted()
        {
            ErrorToastBridge.ShowStaminaDepleted();
        }

        private void HandleHourChanged(int hour)
        {
            if (hour != 0 || transitioning)
            {
                return;
            }

            // Already in bed: that night ends the day. Asked of the bed itself rather than of a flag, so
            // a night that was cut short cannot leave midnight switched off.
            SleepPanel bed = Object.FindFirstObjectByType<SleepPanel>(FindObjectsInactive.Include);
            if (bed != null && bed.IsEndingTheDay)
            {
                return;
            }

            // Not making it home before midnight costs half the haul, the same as dying. Only the
            // midnight path: running out of stamina is a different failure and keeps its own handling.
            FantasyMerchant.Combat.Dungeon.DungeonHaulPenaltyBridge.ApplyHaulLoss("Midnight caught you");
            StartCoroutine(HandleWarpAndSleep(midnightMessage));
            UI.TrophyBook.Did(73);
        }

        /// <summary>
        /// Somebody brings the hero home and the day is over, the way midnight does it but without its price: the haul of a dungeon has
        /// nothing to do with it. False when they are on the way already.
        /// </summary>
        public bool TakeHome(string message)
        {
            if (transitioning) return false;
            StartCoroutine(HandleWarpAndSleep(message));
            return true;
        }

        private IEnumerator HandleWarpAndSleep(string message)
        {
            transitioning = true;

            // Read before the wait: at midnight the clock advances the day right after this returns.
            DailyCycleSystem cycle = DailyCycleSystem.Instance ?? ResolveSystem<DailyCycleSystem>();
            int dayIndexAtCollapse = cycle != null ? cycle.TotalDaysElapsed : -1;
            UIManager.Instance?.ShowPrompt(message);
            yield return new WaitForSeconds(messageDurationSeconds);

            int framesToWaitForTheHouse = 0;
            if (!string.Equals(SceneManager.GetActiveScene().name, mainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                // Every door does this first. Without it Main's own hero answers, at the old 100/100.
                PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();
                FantasyMerchant.Map.SceneCurtain.Drop(() => SceneManager.LoadScene(mainSceneName));
                for (float until = Time.unscaledTime + 5f; Time.unscaledTime < until && !string.Equals(SceneManager.GetActiveScene().name, mainSceneName, System.StringComparison.OrdinalIgnoreCase);)
                {
                    yield return null;
                }

                framesToWaitForTheHouse = DeathRespawnHouseBedRetryHost.RetryFrames;
            }

            // The hero and the house interior are not ready on the first frame of a freshly loaded Main.
            bool inBed = TryPutPlayerInBed();
            while (!inBed && framesToWaitForTheHouse-- > 0)
            {
                yield return null;
                inBed = TryPutPlayerInBed();
            }

            if (!inBed)
            {
                WarpPlayerToHouseSpawn();
            }

            SleepSequence.Begin(dayIndexAtCollapse);
            transitioning = false;
        }

        /// <summary>
        /// The same way home the death flow takes. The HouseSpawn tag below is not defined in the
        /// project, so that lookup only ever found the outside of the house, which is solid.
        /// </summary>
        private static bool TryPutPlayerInBed()
        {
            if (PlayerStats.Instance == null)
            {
                return false;
            }

            GameObject house = GameObject.Find(DeathRespawnHouseBedRetryHost.HouseOnMainName);
            return house != null && DeathRespawnHouseBedBridge.TryWakeOnOwnBed(house.transform.position);
        }

        private void WarpPlayerToHouseSpawn()
        {
            PlayerStats stats = PlayerStats.Instance;
            if (stats == null)
            {
                return;
            }

            GameObject spawn = null;
            if (!string.IsNullOrWhiteSpace(houseSpawnTag))
            {
                try
                {
                    spawn = GameObject.FindGameObjectWithTag(houseSpawnTag);
                }
                catch (UnityException)
                {
                    spawn = null;
                }
            }

            if (spawn == null)
            {
                spawn = GameObject.Find("House");
            }

            if (spawn != null)
            {
                stats.transform.position = spawn.transform.position;
            }
        }

        private static T ResolveSystem<T>() where T : Component
        {
            T[] systems = Object.FindObjectsByType<T>(FindObjectsSortMode.None);
            return systems.Length > 0 ? systems[0] : null;
        }
    }
}
