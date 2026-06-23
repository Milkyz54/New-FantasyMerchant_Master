using System.Collections;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// After bootstrap <see cref="SaveSystem.LoadGame"/>, restores hero scene + position from <see cref="PlayerPositionSaveBridge"/>.
    /// </summary>
    [DefaultExecutionOrder(400)]
    public sealed class PlayerPositionRestoreBridge : MonoBehaviour
    {
        private static bool s_appliedThisSession;

        /// <summary>Play Mode / Edit Mode tests — skip cross-scene restore (avoids hanging Test Runner).</summary>
        public static bool SuppressRestoreForTests { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSessionState()
        {
            s_appliedThisSession = false;
            SuppressRestoreForTests = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (ShouldSkipRestore())
            {
                return;
            }

            if (Object.FindFirstObjectByType<PlayerPositionRestoreBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(PlayerPositionRestoreBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<PlayerPositionRestoreBridge>();
        }

        private void Start()
        {
            if (s_appliedThisSession || ShouldSkipRestore())
            {
                return;
            }

            StartCoroutine(RestoreAfterBootstrapLoad());
        }

        private IEnumerator RestoreAfterBootstrapLoad()
        {
            // Let Play Mode test SetUp run (sets DeathPenaltyHandler.BlockSceneLoadForTests).
            yield return null;
            yield return null;

            if (ShouldSkipRestore())
            {
                yield break;
            }

            if (s_appliedThisSession)
            {
                yield break;
            }

            SaveSystem save = Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            if (save == null || !save.HasSaveFile())
            {
                yield break;
            }

            if (PlayerPositionSaveLoadCoordinatorBridge.WasPostSaveLoadScheduled)
            {
                yield break;
            }

            if (!PlayerPositionSaveBridge.TryLoad(
                    out string sceneName,
                    out Vector3 worldPosition,
                    out bool insideHouse,
                    out Vector3 mainReturn))
            {
                yield break;
            }

            s_appliedThisSession = true;
            PlayerPositionQuitPersistBridge.ApplySavedPositionRestore(sceneName, worldPosition, insideHouse, mainReturn);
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
