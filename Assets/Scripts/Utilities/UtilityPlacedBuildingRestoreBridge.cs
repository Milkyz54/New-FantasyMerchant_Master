using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    /// <summary>
    /// After main save load, restores utility markers + registry when CityIndoor becomes active. Blueprints and service levels are read at the start of the
    /// game wherever the hero wakes up: every save writes them, so one made before the first visit to the city would write that there are none.
    /// </summary>
    [DefaultExecutionOrder(410)]
    public sealed class UtilityPlacedBuildingRestoreBridge : MonoBehaviour
    {
        public static bool SuppressRestoreForTests { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSessionState()
        {
            SuppressRestoreForTests = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (ShouldSkipRestore())
            {
                return;
            }

            if (Object.FindFirstObjectByType<UtilityPlacedBuildingRestoreBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(UtilityPlacedBuildingRestoreBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<UtilityPlacedBuildingRestoreBridge>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            if (ShouldSkipRestore())
            {
                return;
            }

            StartCoroutine(RestoreAfterBootstrapLoad());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode _)
        {
            if (ShouldSkipRestore() || !IsCityIndoorScene(scene))
            {
                return;
            }

            TryRestoreCityIndoorOnce(scene);
        }

        private IEnumerator RestoreAfterBootstrapLoad()
        {
            yield return null;
            yield return null;

            if (ShouldSkipRestore())
            {
                yield break;
            }

            TryRestoreCityIndoorOnce(SceneManager.GetActiveScene());
        }

        private static void TryRestoreCityIndoorOnce(Scene scene)
        {
            if (!scene.IsValid())
            {
                return;
            }

            UtilityPlacedBuildingSleepRestoreBridge.TryReapplyCityIndoorMarkers(scene);
        }

        private static bool IsCityIndoorScene(Scene scene)
        {
            return scene.IsValid()
                && string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private static bool ShouldSkipRestore()
        {
            if (SuppressRestoreForTests || DeathPenaltyHandler.BlockSceneLoadForTests)
            {
                return true;
            }

            if (PlayModeTestRuntimeGuard.ShouldSuppressGameplayBoot())
            {
                return true;
            }

            Scene active = SceneManager.GetActiveScene();
            return active.IsValid() && string.IsNullOrEmpty(active.path);
        }
    }
}
