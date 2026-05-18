using System.Collections;
using System.Reflection;
using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Changes Camera.main.backgroundColor per season (Phase 1 visual feedback).
    /// Colors are assigned via Inspector — asset-free at runtime.
    /// Does NOT modify any existing file.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SeasonAmbientColorSystem : MonoBehaviour
    {
        [SerializeField] private Color summerColor  = new Color(1.00f, 0.85f, 0.50f); // warm orange/yellow
        [SerializeField] private Color rainyColor   = new Color(0.55f, 0.65f, 0.80f); // cool grey/blue
        [SerializeField] private Color winterColor  = new Color(0.75f, 0.88f, 1.00f); // pale ice blue

        private DailyCycleSystem dailyCycle;
        private SeasonType lastAppliedSeason = (SeasonType)(-1);
        private bool initialApplyDone;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<SeasonAmbientColorSystem>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(SeasonAmbientColorSystem));
            DontDestroyOnLoad(host);
            host.AddComponent<SeasonAmbientColorSystem>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            BindDailyCycle();
            StartCoroutine(ApplySeasonAfterBootstrapLoad());
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            UnbindDailyCycle();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!initialApplyDone)
            {
                return;
            }

            // Re-apply after scene load so new Camera.main gets the correct color
            lastAppliedSeason = (SeasonType)(-1);
            ApplyCurrentSeason();
        }

        private void BindDailyCycle()
        {
            UnbindDailyCycle();
            dailyCycle = DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }
        }

        private void UnbindDailyCycle()
        {
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        private void Update()
        {
            if (!initialApplyDone)
            {
                return;
            }

            if (dailyCycle == null || dailyCycle != DailyCycleSystem.Instance)
            {
                BindDailyCycle();
            }

            ApplyCurrentSeason();
        }

        private IEnumerator ApplySeasonAfterBootstrapLoad()
        {
            yield return null;
            ApplyCurrentSeason();
            initialApplyDone = true;
        }

        private void HandleDayAdvanced(int _)
        {
            ApplyCurrentSeason();
        }

        private void ApplyCurrentSeason()
        {
            SeasonSystem seasonSystem = ResolveSeasonSystem();
            if (seasonSystem == null)
            {
                return;
            }

            SeasonType season = seasonSystem.CurrentSeason;
            if (season == lastAppliedSeason)
            {
                return;
            }

            lastAppliedSeason = season;
            Color target = season switch
            {
                SeasonType.Summer => summerColor,
                SeasonType.Rainy  => rainyColor,
                SeasonType.Winter => winterColor,
                _                 => summerColor
            };

            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject mainCamGo = GameObject.FindGameObjectWithTag("MainCamera");
                if (mainCamGo != null)
                {
                    cam = mainCamGo.GetComponent<Camera>();
                }
            }

            if (cam != null)
            {
                cam.backgroundColor = target;
                Debug.Log($"[SeasonAmbient] Season changed to {season} — camera background updated.");
            }
        }

        private static SeasonSystem ResolveSeasonSystem()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (cycle == null)
            {
                return FindFirstObjectByType<SeasonSystem>(FindObjectsInactive.Include);
            }

            SeasonSystem fromHierarchy = cycle.GetComponentInChildren<SeasonSystem>(true);
            if (fromHierarchy != null)
            {
                return fromHierarchy;
            }

            FieldInfo field = typeof(DailyCycleSystem).GetField(
                "seasonSystem",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (field?.GetValue(cycle) is SeasonSystem wired)
            {
                return wired;
            }

            return FindFirstObjectByType<SeasonSystem>(FindObjectsInactive.Include);
        }
    }
}
