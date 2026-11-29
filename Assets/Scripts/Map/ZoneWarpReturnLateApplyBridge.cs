using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// §NC — holds the player in front of the Main gate after returning from a zone.
    ///
    /// Going out has <see cref="ZoneWarpSpawnLateApplyBridge"/>, which re-applies the spawn for 45
    /// frames because the player is not ready at <c>sceneLoaded</c> and other bridges move them during
    /// the first frames. Coming back had no such guard: <c>ZoneSceneTeleport</c> applied the return
    /// position once and whatever moved the player afterwards won, which is why the hero turned up
    /// somewhere else on Main instead of at the gate.
    ///
    /// The gate is resolved by name on arrival, since it does not exist in the scene being left.
    /// </summary>
    [DefaultExecutionOrder(1101)]
    public sealed class ZoneWarpReturnLateApplyBridge : MonoBehaviour
    {
        private const int ApplyFrames = 45;

        private static string s_sceneName = string.Empty;
        private static string s_gateName = string.Empty;
        private static Vector3 s_fallbackWorld;
        private static bool s_hasPending;
        private static int s_framesLeft;

        public static bool HasPending => s_hasPending;

        public static void Schedule(string sceneName, string gateObjectName, Vector3 fallbackWorld)
        {
            s_sceneName = sceneName ?? string.Empty;
            s_gateName = gateObjectName ?? string.Empty;
            s_fallbackWorld = fallbackWorld;
            s_fallbackWorld.z = 0f;
            s_hasPending = !string.IsNullOrWhiteSpace(s_sceneName);
            s_framesLeft = ApplyFrames;
            EnsureHost();
        }

        public static void ClearPending()
        {
            s_hasPending = false;
            s_framesLeft = 0;
            s_gateName = string.Empty;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlayMode()
        {
            ClearPending();
        }

        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<ZoneWarpReturnLateApplyBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(ZoneWarpReturnLateApplyBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<ZoneWarpReturnLateApplyBridge>();
        }

        private void LateUpdate()
        {
            if (!s_hasPending || s_framesLeft <= 0)
            {
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, s_sceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            PlayerStats stats = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats == null)
            {
                return;
            }

            // The saved-position restore runs at order 1200 with a 90-frame window, so it outlives and
            // out-orders this bridge and would drag the player back to wherever they last saved.
            // Cancelling every frame also covers PlayerPositionPendingRestoreBridge re-arming it once
            // Main and the player are ready, which a single cancel at schedule time would miss.
            PlayerPositionMainLateApplyBridge.CancelPendingApply();

            Vector3 target = ResolveTarget();

            // Only correct an actual teleport. Walking away is the player's choice, so the arrival
            // point is held against other systems, never against their input.
            if (ZoneReturnAnchorRules.ShouldSnapBack(
                    stats.transform.position, target, ZoneReturnAnchorRules.SnapBackRadius))
            {
                ZoneSceneTeleport.ApplyToPlayer(stats.gameObject, target);
            }

            s_framesLeft--;

            if (s_framesLeft <= 0)
            {
                ClearPending();
                PlayerPositionQuitPersistBridge.CaptureForSaveQuit();
            }
        }

        private static Vector3 ResolveTarget()
        {
            if (!string.IsNullOrWhiteSpace(s_gateName))
            {
                GameObject gate = GameObject.Find(s_gateName);
                if (gate != null)
                {
                    Vector3 anchor = ZoneReturnAnchorRules.ResolveInFrontOfGate(
                        gate.transform.position,
                        ZoneReturnAnchorRules.GateClearance);
                    anchor.z = 0f;
                    return anchor;
                }
            }

            return s_fallbackWorld;
        }
    }
}
