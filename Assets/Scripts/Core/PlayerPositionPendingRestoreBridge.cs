using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Holds hero position from <see cref="GameSaveFile"/> and applies it as soon as Main + player exist
    /// (before/after <see cref="Farm.WorldFarmTileSaveBridge"/> finishes). Backup delayed restore stays in
    /// <see cref="PlayerPositionPostSaveLoadRestoreBridge"/>.
    /// </summary>
    public static class PlayerPositionPendingRestoreBridge
    {
        private static string s_sceneName;
        private static Vector3 s_worldPosition;
        private static bool s_insideHouse;
        private static Vector3 s_mainReturn;
        private static bool s_hasPending;

        public static bool HasPending => s_hasPending;

        public static void SetPending(
            string sceneName,
            Vector3 worldPosition,
            bool isInsideProceduralHouse,
            Vector3 mainReturnPosition)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                ClearPending();
                return;
            }

            s_sceneName = sceneName.Trim();
            s_worldPosition = worldPosition;
            s_worldPosition.z = 0f;
            s_insideHouse = isInsideProceduralHouse;
            s_mainReturn = mainReturnPosition;
            s_mainReturn.z = 0f;
            s_hasPending = true;
        }

        public static void ClearPending()
        {
            s_hasPending = false;
            s_sceneName = string.Empty;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlayMode()
        {
            ClearPending();
        }

        /// <summary>Apply saved Main-world position when scene and player are ready.</summary>
        public static bool TryApplyNowIfSceneReady()
        {
            if (!s_hasPending || string.IsNullOrWhiteSpace(s_sceneName))
            {
                return false;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid()
                || !string.Equals(active.name, s_sceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (s_insideHouse
                && string.Equals(s_sceneName, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                PlayerPositionQuitPersistBridge.ApplySavedPositionRestore(
                    s_sceneName,
                    s_worldPosition,
                    true,
                    s_mainReturn);

                // A restore is spent once it has been applied. Without this the flag stayed set for the
                // whole session, and WorldFarmTileSaveBridge calls back here every time Main reloads -
                // which is the commerce-hub and forest warp path. So returning from the hub re-ran a
                // save-time restore captured while the player was asleep in bed and dropped them back
                // in the bedroom, however long ago they had walked out of the house.
                ClearPending();
                return true;
            }

            if (string.Equals(s_sceneName, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                PlayerStats stats = PlayerStats.Instance ??
                    Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
                if (stats == null)
                {
                    return false;
                }

                ZoneSceneTeleport.ApplyToPlayer(stats.gameObject, s_worldPosition);
                PlayerPositionMovementClampSafeSyncBridge.Sync(stats.gameObject, s_worldPosition);
                if (Application.isPlaying)
                {
                    PlayerPositionMainLateApplyBridge.ScheduleApply(s_worldPosition);
                }

                ClearPending();
                return true;
            }

            PlayerPositionQuitPersistBridge.ApplySavedPositionRestore(
                s_sceneName,
                s_worldPosition,
                false,
                s_mainReturn);

            ClearPending();
            return true;
        }
    }
}
