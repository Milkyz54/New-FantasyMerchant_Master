using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Places the hero in front of the warp they just stepped out of. The warp object only exists once the
    /// destination scene has loaded, so the position cannot be computed before the load — and several
    /// bootstraps move the player during the first frames after a scene load, which is why this re-applies
    /// for a short window instead of once (same approach as <see cref="ZoneWarpSpawnLateApplyBridge"/>).
    /// </summary>
    public static class ZoneWarpArrivalFallbackBridge
    {
        private const int ApplyFrames = 12;

        private static string s_pendingSceneName = string.Empty;
        private static bool s_pending;

        /// <summary>Places the hero in front of the Main-side commerce hub warp after arriving in Main.</summary>
        public static void ScheduleInFrontOfCommerceHub(string sceneName)
        {
            s_pendingSceneName = sceneName ?? string.Empty;
            s_pending = true;
            ArrivalHost.Ensure();
        }

        private static bool ShouldApplyNow()
        {
            if (!s_pending)
            {
                return false;
            }

            Scene scene = SceneManager.GetActiveScene();
            return scene.IsValid()
                && string.Equals(scene.name, s_pendingSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private static void ApplyInFrontOfCommerceHub()
        {
            CommerceHubWarp warp = Object.FindFirstObjectByType<CommerceHubWarp>(FindObjectsInactive.Include);
            if (warp == null)
            {
                return;
            }

            Vector3 spot = ZoneWarpReturnAnchorRules.ResolveStandingSpot(warp.transform.position);
            ZoneSceneTeleport.ApplyToPlayer(spot);
        }

        [DisallowMultipleComponent]
        private sealed class ArrivalHost : MonoBehaviour
        {
            private int framesLeft;

            internal static void Ensure()
            {
                ArrivalHost host = FindFirstObjectByType<ArrivalHost>(FindObjectsInactive.Include);
                if (host == null)
                {
                    var go = new GameObject(nameof(ZoneWarpArrivalFallbackBridge));
                    DontDestroyOnLoad(go);
                    host = go.AddComponent<ArrivalHost>();
                }

                host.framesLeft = ApplyFrames;
            }

            private void LateUpdate()
            {
                if (framesLeft <= 0 || !ShouldApplyNow())
                {
                    return;
                }

                framesLeft--;
                ApplyInFrontOfCommerceHub();

                if (framesLeft <= 0)
                {
                    s_pending = false;
                }
            }
        }
    }
}
