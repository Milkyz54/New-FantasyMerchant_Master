using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Deferred visual resync when ForestZone loads so <c>ForestRoot</c> and nav context exist before mushrooms spawn.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WildMushroomForestResyncBridge : MonoBehaviour
    {
        private const string HostObjectName = "__WildMushroomForestResyncBridge";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<WildMushroomForestResyncBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<WildMushroomForestResyncBridge>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, WildMushroomSpawnRules.ForestSceneName, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            StartCoroutine(DeferredForestResync(scene.name));
        }

        private static IEnumerator DeferredForestResync(string sceneName)
        {
            yield return null;
            yield return null;

            if (WildMushroomWorldState.ActiveEntries.Count == 0)
            {
                yield break;
            }

            WildMushroomVisualSync.SyncScene(sceneName);
            Debug.Log(
                $"[WildMushroom] Deferred resync {sceneName} (active={WildMushroomWorldState.ActiveEntries.Count}).");
        }
    }
}
