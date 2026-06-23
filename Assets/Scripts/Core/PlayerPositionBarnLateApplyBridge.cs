using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>Re-applies saved Barn interior position for several frames after load.</summary>
    [DefaultExecutionOrder(1050)]
    public sealed class PlayerPositionBarnLateApplyBridge : MonoBehaviour
    {
        private const int ApplyFrames = 15;

        private static Vector3 s_pendingPosition;
        private static bool s_hasPending;
        private static int s_framesLeft;

        public static void ScheduleApply(Vector3 worldPosition)
        {
            worldPosition.z = 0f;
            s_pendingPosition = worldPosition;
            s_hasPending = true;
            s_framesLeft = ApplyFrames;
            EnsureHost();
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
            if (Object.FindFirstObjectByType<PlayerPositionBarnLateApplyBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(PlayerPositionBarnLateApplyBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<PlayerPositionBarnLateApplyBridge>();
        }

        private void LateUpdate()
        {
            if (!s_hasPending || s_framesLeft <= 0)
            {
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, BarnNavContext.BarnSceneName, System.StringComparison.OrdinalIgnoreCase))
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
            s_framesLeft--;

            if (s_framesLeft <= 0
                || Vector3.Distance(stats.transform.position, s_pendingPosition) < 0.05f)
            {
                s_hasPending = false;
                s_framesLeft = 0;
            }
        }
    }
}
