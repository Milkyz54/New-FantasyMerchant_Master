using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    /// <summary>Capture utility markers when leaving CityIndoor; restore when entering (Sleep-safe).</summary>
    public sealed class UtilityPlacedBuildingCityIndoorScenePersistenceBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<UtilityPlacedBuildingCityIndoorScenePersistenceBridge>(
                    FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(UtilityPlacedBuildingCityIndoorScenePersistenceBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<UtilityPlacedBuildingCityIndoorScenePersistenceBridge>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode _)
        {
            if (ShouldSkip() || !IsCityIndoorScene(scene))
            {
                return;
            }

            UtilityPlacedBuildingSleepRestoreBridge.TryReapplyCityIndoorMarkers(scene);
        }

        private static void OnSceneUnloaded(Scene scene)
        {
            if (ShouldSkip() || !IsCityIndoorScene(scene))
            {
                return;
            }

            UtilityPlacedBuildingSaveBridge.CaptureAndSave();
        }

        private static bool IsCityIndoorScene(Scene scene)
        {
            return scene.IsValid()
                && string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private static bool ShouldSkip()
        {
            if (UtilityPlacedBuildingRestoreBridge.SuppressRestoreForTests
                || DeathPenaltyHandler.BlockSceneLoadForTests
                || PlayModeTestRuntimeGuard.ShouldSuppressGameplayBoot())
            {
                return true;
            }

            Scene active = SceneManager.GetActiveScene();
            return active.IsValid() && string.IsNullOrEmpty(active.path);
        }
    }
}
