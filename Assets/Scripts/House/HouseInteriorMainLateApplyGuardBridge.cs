using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Re-snaps the player to the interior for a few LateUpdate frames when
    /// <see cref="Core.PlayerPositionMainLateApplyBridge"/> would otherwise pull them back to Main.
    /// </summary>
    [DefaultExecutionOrder(1100)]
    [DisallowMultipleComponent]
    public sealed class HouseInteriorMainLateApplyGuardBridge : MonoBehaviour
    {
        private const string HostObjectName = "__HouseInteriorMainLateApplyGuard";
        private const int DefaultGuardFrames = 12;

        private static int s_guardFramesLeft;

        public static void ArmReSnapFrames(int frameCount = DefaultGuardFrames)
        {
            s_guardFramesLeft = Mathf.Max(s_guardFramesLeft, frameCount);
            if (Application.isPlaying)
            {
                EnsureHost();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHostOnLoad()
        {
            if (s_guardFramesLeft <= 0)
            {
                return;
            }

            EnsureHost();
        }

        private static void EnsureHost()
        {
            if (FindFirstObjectByType<HouseInteriorMainLateApplyGuardBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            if (Application.isPlaying)
            {
                Object.DontDestroyOnLoad(host);
            }

            host.AddComponent<HouseInteriorMainLateApplyGuardBridge>();
        }

        private void LateUpdate()
        {
            if (s_guardFramesLeft <= 0)
            {
                return;
            }

            s_guardFramesLeft--;
            HouseInteriorManager interior = HouseInteriorManager.Instance;
            if (interior == null || !interior.IsInsideHouse)
            {
                return;
            }

            if (!interior.TryGetInteriorSpawnWorldPosition(out Vector3 spawn))
            {
                return;
            }

            PlayerStats player = HouseInteriorActivePlayerResolver.Resolve();
            if (player == null)
            {
                return;
            }

            if (!HouseInteriorStaleStateRules.IsOnMainWorldPlane(player.transform.position))
            {
                return;
            }

            HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(spawn);
        }
    }
}
