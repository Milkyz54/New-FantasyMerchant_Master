using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Re-applies zone warp spawn for several frames (Player ยังไม่พร้อมตอน <c>sceneLoaded</c>).</summary>
    [DefaultExecutionOrder(1100)]
    public sealed class ZoneWarpSpawnLateApplyBridge : MonoBehaviour
    {
        private const int ApplyFrames = 45;

        private static string s_sceneName = string.Empty;
        private static ZoneWarpSpawnKind s_spawnKind = ZoneWarpSpawnKind.None;
        private static bool s_hasPending;
        private static int s_framesLeft;

        public static bool HasPending(ZoneWarpSpawnKind spawnKind) =>
            s_hasPending && s_spawnKind == spawnKind;

        public static void Schedule(string sceneName, ZoneWarpSpawnKind spawnKind)
        {
            s_sceneName = sceneName ?? string.Empty;
            s_spawnKind = spawnKind;
            s_hasPending = s_spawnKind != ZoneWarpSpawnKind.None;
            s_framesLeft = ApplyFrames;
            EnsureHost();
        }

        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<ZoneWarpSpawnLateApplyBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(ZoneWarpSpawnLateApplyBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<ZoneWarpSpawnLateApplyBridge>();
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

            Vector3 target = ZoneWarpSpawnPositionResolver.Resolve(s_spawnKind);
            target.z = 0f;
            ZoneSceneTeleport.ApplyToPlayer(stats.gameObject, target);
            s_framesLeft--;

            if (s_framesLeft <= 0
                || Vector3.Distance(stats.transform.position, target) < 0.05f)
            {
                s_hasPending = false;
                s_framesLeft = 0;
                s_spawnKind = ZoneWarpSpawnKind.None;
                PlayerPositionQuitPersistBridge.CaptureForSaveQuit();
            }
        }
    }
}
