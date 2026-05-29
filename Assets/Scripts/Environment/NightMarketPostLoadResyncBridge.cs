using System.Collections;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Environment
{
    /// <summary>
    /// After save load, utility placements restore after the first night-market sync.
    /// Re-run bootstrap + <see cref="NightMarketController.SyncFromClock"/> so market + Zincrae return.
    /// </summary>
    [DefaultExecutionOrder(420)]
    public sealed class NightMarketPostLoadResyncBridge : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<NightMarketPostLoadResyncBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(NightMarketPostLoadResyncBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<NightMarketPostLoadResyncBridge>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode _)
        {
            if (!IsSupportedCityScene(scene))
            {
                return;
            }

            StartCoroutine(ResyncAfterUtilityRestore(scene));
        }

        private static IEnumerator ResyncAfterUtilityRestore(Scene scene)
        {
            yield return null;
            yield return null;
            yield return null;

            if (!scene.IsValid())
            {
                yield break;
            }

            NightMarketRuntimeResyncBridge.Resync(scene);
        }

        private static bool IsSupportedCityScene(Scene scene)
        {
            return scene.IsValid() && NightMarketSceneScopeRules.IsNightMarketGameplayScene(scene.name);
        }
    }
}
