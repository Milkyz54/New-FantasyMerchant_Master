using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>Listens for scene loads to advance dungeon CoachMark step.</summary>
    [DisallowMultipleComponent]
    public sealed class CoachMarkSceneListenBridge : MonoBehaviour
    {
        private const string HostObjectName = "__CoachMarkSceneListenBridge";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || Object.FindFirstObjectByType<CoachMarkSceneListenBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<CoachMarkSceneListenBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            CoachMarkAdvanceBridge.NotifySceneLoaded(scene);
        }
    }
}
