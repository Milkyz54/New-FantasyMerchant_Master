using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Re-applies saved Main-world position for several frames after load (bootstrap hooks can reset the scene Player to 0,0).
    /// </summary>
    [DefaultExecutionOrder(1200)]
    public sealed class PlayerPositionMainLateApplyBridge : MonoBehaviour
    {
        private const int ApplyFrames = 90;

        private static Vector3 s_pendingPosition;
        private static bool s_hasPending;
        private static int s_framesLeft;

        public static void ScheduleApply(Vector3 worldPosition)
        {
            worldPosition.z = 0f;
            if (!Application.isPlaying)
            {
                ApplyOnceImmediate(worldPosition);
                return;
            }

            s_pendingPosition = worldPosition;
            s_hasPending = true;
            s_framesLeft = ApplyFrames;
            EnsureHost();
        }

        /// <summary>Stop re-applying a saved Main position (e.g. procedural house interior warp).</summary>
        public static void CancelPendingApply()
        {
            s_hasPending = false;
            s_framesLeft = 0;
        }

        /// <summary>Only Main holds the hero in place. Whoever has left it before the frames were up meets the walls of where they are now.</summary>
        public static bool HasPendingRestore => s_hasPending && s_framesLeft > 0
            && string.Equals(SceneManager.GetActiveScene().name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlayMode()
        {
            s_hasPending = false;
            s_framesLeft = 0;
            s_pendingPosition = Vector3.zero;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHostOnLoad()
        {
            if (!s_hasPending)
            {
                return;
            }

            EnsureHost();
        }

        private static void EnsureHost()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (Object.FindFirstObjectByType<PlayerPositionMainLateApplyBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(PlayerPositionMainLateApplyBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<PlayerPositionMainLateApplyBridge>();
        }

        private static void ApplyOnceImmediate(Vector3 worldPosition)
        {
            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior != null && interior.IsInsideHouse)
            {
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            PlayerStats stats = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats == null)
            {
                return;
            }

            ZoneSceneTeleport.ApplyToPlayer(stats.gameObject, worldPosition);
            PlayerPositionMovementClampSafeSyncBridge.Sync(stats.gameObject, worldPosition);
        }

        private void LateUpdate()
        {
            if (!s_hasPending || s_framesLeft <= 0)
            {
                return;
            }

            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior != null && interior.IsInsideHouse)
            {
                CancelPendingApply();
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            PlayerStats stats = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats == null)
            {
                return;
            }

            ZoneSceneTeleport.ApplyToPlayer(stats.gameObject, s_pendingPosition);
            PlayerPositionMovementClampSafeSyncBridge.Sync(stats.gameObject, s_pendingPosition);
            s_framesLeft--;
            if (s_framesLeft <= 0)
            {
                s_hasPending = false;
                s_framesLeft = 0;
            }
        }
    }
}
