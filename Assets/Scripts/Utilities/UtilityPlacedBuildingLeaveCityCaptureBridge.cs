using FantasyMerchant.Core;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    /// <summary>Captures utility markers when leaving CityIndoor (sceneUnloaded runs after GOs are destroyed).</summary>
    public sealed class UtilityPlacedBuildingLeaveCityCaptureBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<UtilityPlacedBuildingLeaveCityCaptureBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(UtilityPlacedBuildingLeaveCityCaptureBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<UtilityPlacedBuildingLeaveCityCaptureBridge>();
        }

        private void OnEnable()
        {
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
        }

        private void OnDisable()
        {
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        }

        private static void OnActiveSceneChanged(Scene previousScene, Scene _)
        {
            if (ShouldSkip() || !IsCityIndoorScene(previousScene))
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
            return UtilityPlacedBuildingRestoreBridge.SuppressRestoreForTests
                || PlayModeTestRuntimeGuard.ShouldSuppressGameplayBoot();
        }
    }
}
