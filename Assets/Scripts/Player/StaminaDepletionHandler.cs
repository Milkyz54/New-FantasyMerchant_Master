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
        [SerializeField] private string depletedMessage = "You're exhausted... head home and rest first. Sleep";
        [SerializeField] private string midnightMessage = "It's midnight... time to head home. Night";
        [SerializeField] private string mainSceneName = "Main";
        [SerializeField] private string houseSpawnTag = "HouseSpawn";

        private bool transitioning;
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

        private void HandleStaminaDepleted()
        {
            if (!transitioning)
            {
                StartCoroutine(HandleWarpAndSleep(depletedMessage));
            }
        }

        private void HandleHourChanged(int hour)
        {
            if (hour != 0 || transitioning)
            {
                return;
            }

            // Not making it home before midnight costs half the haul, the same as dying. Only the
            // midnight path: running out of stamina is a different failure and keeps its own handling.
            FantasyMerchant.Combat.Dungeon.DungeonHaulPenaltyBridge.ApplyHaulLoss("Midnight caught you");
            StartCoroutine(HandleWarpAndSleep(midnightMessage));
        }

        private IEnumerator HandleWarpAndSleep(string message)
        {
            transitioning = true;

            // Read before the wait: at midnight the clock advances the day right after this returns.
            DailyCycleSystem cycle = DailyCycleSystem.Instance ?? ResolveSystem<DailyCycleSystem>();
            int dayIndexAtCollapse = cycle != null ? cycle.TotalDaysElapsed : -1;
            UIManager.Instance?.ShowPrompt(message);
            yield return new WaitForSeconds(messageDurationSeconds);

            if (!string.Equals(SceneManager.GetActiveScene().name, mainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                SceneManager.LoadScene(mainSceneName);
                yield return null;
            }

            WarpPlayerToHouseSpawn();
            SleepSequence.Begin(dayIndexAtCollapse);
            transitioning = false;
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
