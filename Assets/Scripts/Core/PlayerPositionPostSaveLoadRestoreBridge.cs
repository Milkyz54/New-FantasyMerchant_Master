using System.Collections;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Re-applies hero position after <see cref="GameSaveHeroEquipmentWireBridge.ApplyFromSaveFile"/> and world systems
    /// (NC colliders, farm tiles) finish booting — fixes Save &amp; Quit on Main farm tiles snapping back to spawn.
    /// </summary>
    public sealed class PlayerPositionPostSaveLoadRestoreBridge : MonoBehaviour
    {
        private const int DelayFrames = 45;

        private static PlayerPositionPostSaveLoadRestoreBridge s_instance;
        private static string s_sceneName;
        private static Vector3 s_worldPosition;
        private static bool s_insideHouse;
        private static Vector3 s_mainReturn;
        private static bool s_hasPending;

        public static void ScheduleRestore(
            string sceneName,
            Vector3 worldPosition,
            bool isInsideProceduralHouse,
            Vector3 mainReturnPosition)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return;
            }

            s_sceneName = sceneName.Trim();
            s_worldPosition = worldPosition;
            s_worldPosition.z = 0f;
            s_insideHouse = isInsideProceduralHouse;
            s_mainReturn = mainReturnPosition;
            s_mainReturn.z = 0f;
            s_hasPending = true;
            EnsureHost();
        }

        // The player's exit supersedes the delayed retry of an indoor save.
        internal static void CancelPendingHouseRestore()
        {
            if (s_hasPending && s_insideHouse
                && string.Equals(s_sceneName, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                s_hasPending = false;
            }
        }

        public static void ScheduleFromPlayerPrefsWhenPresent()
        {
            if (!PlayerPositionSaveBridge.TryLoad(
                    out string sceneName,
                    out Vector3 worldPosition,
                    out bool insideHouse,
                    out Vector3 mainReturn))
            {
                return;
            }

            ScheduleRestore(sceneName, worldPosition, insideHouse, mainReturn);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPending()
        {
            s_hasPending = false;
            s_sceneName = string.Empty;
        }

        private static void EnsureHost()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (s_instance != null)
            {
                s_instance.StopAllCoroutines();
                s_instance.StartCoroutine(s_instance.RestoreAfterDelay());
                return;
            }

            GameObject host = new GameObject(nameof(PlayerPositionPostSaveLoadRestoreBridge));
            Object.DontDestroyOnLoad(host);
            s_instance = host.AddComponent<PlayerPositionPostSaveLoadRestoreBridge>();
            s_instance.StartCoroutine(s_instance.RestoreAfterDelay());
        }

        private void Start()
        {
            if (s_hasPending)
            {
                StartCoroutine(RestoreAfterDelay());
            }
        }

        private IEnumerator RestoreAfterDelay()
        {
            for (int i = 0; i < DelayFrames; i++)
            {
                yield return null;
            }

            if (!s_hasPending)
            {
                yield break;
            }

            PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady();

            s_hasPending = false;
            string sceneName = s_sceneName;
            Vector3 worldPosition = s_worldPosition;
            bool insideHouse = s_insideHouse;
            Vector3 mainReturn = s_mainReturn;

            Scene active = SceneManager.GetActiveScene();
            bool sameScene = active.IsValid()
                && string.Equals(active.name, sceneName, System.StringComparison.OrdinalIgnoreCase);

            if (sameScene
                && string.Equals(sceneName, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                if (insideHouse)
                {
                    PlayerPositionQuitPersistBridge.ApplySavedPositionRestore(
                        sceneName,
                        worldPosition,
                        insideHouse,
                        mainReturn);
                }
                else
                {
                    PlayerPositionMainLateApplyBridge.ScheduleApply(worldPosition);
                }

                yield break;
            }

            PlayerPositionQuitPersistBridge.ApplySavedPositionRestore(
                sceneName,
                worldPosition,
                insideHouse,
                mainReturn);
        }
    }
}
