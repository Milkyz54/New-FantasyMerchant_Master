using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Applies a one-shot player position after <see cref="SceneManager.LoadScene"/>.</summary>
    public static class ZoneSceneTeleport
    {
        private static string s_targetSceneName = string.Empty;
        private static Vector3 s_worldPosition;
        private static bool s_pending;

        public static void LoadSceneWithReturn(string sceneName, Vector3 returnWorldPosition)
        {
            ScheduleTeleport(sceneName, returnWorldPosition);
            WorldFarmTileZoneTransitionBridge.CaptureBeforeSceneLoadIfOnMain();
            PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();
            ZoneTransitionRuntimeGuard.ApplyGuards();
            SceneCurtain.Drop(() => SceneManager.LoadScene(sceneName));
        }

        public static void LoadSceneWithSpawn(string sceneName, Vector3 spawnWorldPosition)
        {
            ScheduleTeleport(sceneName, spawnWorldPosition);
            WorldFarmTileZoneTransitionBridge.CaptureBeforeSceneLoadIfOnMain();
            PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();
            ZoneTransitionRuntimeGuard.ApplyGuards();
            SceneCurtain.Drop(() => SceneManager.LoadScene(sceneName));
        }

        private static void ScheduleTeleport(string sceneName, Vector3 worldPosition)
        {
            s_targetSceneName = sceneName ?? string.Empty;
            s_worldPosition = worldPosition;
            s_worldPosition.z = 0f;
            s_pending = true;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!s_pending || string.IsNullOrWhiteSpace(s_targetSceneName))
            {
                return;
            }

            if (!string.Equals(scene.name, s_targetSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            SceneManager.sceneLoaded -= OnSceneLoaded;
            s_pending = false;
            ApplyToPlayer(s_worldPosition);
        }

        public static void ApplyToPlayer(Vector3 worldPosition)
        {
            PlayerStats stats = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats != null)
            {
                ApplyToPlayer(stats.gameObject, worldPosition);
                return;
            }

            ApplyToPlayer(GameObject.FindGameObjectWithTag("Player"), worldPosition);
        }

        public static void ApplyToPlayer(GameObject playerGo, Vector3 worldPosition)
        {
            if (playerGo == null)
            {
                return;
            }

            worldPosition.z = 0f;
            Rigidbody2D rb = playerGo.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.position = worldPosition;
            }

            playerGo.transform.position = worldPosition;
            Physics2D.SyncTransforms();
            PlayerPositionMovementClampSafeSyncBridge.SyncUnlessWalled(playerGo, worldPosition);
        }
    }
}
