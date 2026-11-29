using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Player
{
    /// <summary>
    /// Carries the death respawn across the scene load and retries it until the house interior exists.
    ///
    /// The handler used <c>SceneDeferredInvoke.NextFrame</c> to wait a frame for Main, but that helper
    /// parks its callback on a plain GameObject in the CURRENT scene. <c>SceneManager.LoadScene</c>
    /// destroys that scene at the end of the frame, before the coroutine resumes, so the callback was
    /// never invoked at all — dying in the dungeon placed the player nowhere and the saved-position
    /// restore decided where they woke up.
    ///
    /// This host is <c>DontDestroyOnLoad</c>, so it survives the load, and it keeps trying for a window
    /// rather than once, because PlayerStats and HouseInteriorManager are not ready on the first frame
    /// of the new scene. Same shape as the zone-return hold that already works.
    /// </summary>
    [DefaultExecutionOrder(1102)]
    [DisallowMultipleComponent]
    public sealed class DeathRespawnHouseBedRetryHost : MonoBehaviour
    {
        /// <summary>1.5 s at 60 fps — long enough for the interior to build, short enough to give up.</summary>
        public const int RetryFrames = 90;

        public const string HouseOnMainName = "House";

        private static string s_sceneName = string.Empty;
        private static bool s_hasPending;
        private static int s_framesLeft;

        public static bool HasPending => s_hasPending;

        public static void Schedule(string sceneName)
        {
            s_sceneName = sceneName ?? string.Empty;
            s_hasPending = !string.IsNullOrWhiteSpace(s_sceneName);
            s_framesLeft = RetryFrames;
            EnsureHost();
        }

        public static void ClearPending()
        {
            s_hasPending = false;
            s_framesLeft = 0;
            s_sceneName = string.Empty;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlayMode()
        {
            ClearPending();
        }

        private static void EnsureHost()
        {
            // DontDestroyOnLoad is play-mode only, same guard PlayerPositionMainLateApplyBridge uses.
            if (!Application.isPlaying)
            {
                return;
            }

            if (FindFirstObjectByType<DeathRespawnHouseBedRetryHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(DeathRespawnHouseBedRetryHost));
            DontDestroyOnLoad(go);
            go.AddComponent<DeathRespawnHouseBedRetryHost>();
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
                FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats == null)
            {
                s_framesLeft--;
                return;
            }

            GameObject houseOnMain = GameObject.Find(HouseOnMainName);
            Vector3 returnPosition = houseOnMain != null
                ? houseOnMain.transform.position
                : stats.transform.position;

            // TryWakeOnOwnBed schedules its own hold against the saved-position restore once it lands.
            if (DeathRespawnHouseBedBridge.TryWakeOnOwnBed(returnPosition))
            {
                ClearPending();
                return;
            }

            s_framesLeft--;

            if (s_framesLeft <= 0 && houseOnMain != null)
            {
                // Give up on the interior and use the old exterior spot rather than leaving the
                // player wherever the scene happened to drop them.
                stats.transform.position = houseOnMain.transform.position;
                ZoneWarpReturnLateApplyBridge.Schedule(
                    active.name, string.Empty, houseOnMain.transform.position);
                ClearPending();
            }
        }
    }
}
