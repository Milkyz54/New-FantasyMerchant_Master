using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>Re-applies pen fences / NPC colliders when buildings spawn after scene load (Main).</summary>
    [DisallowMultipleComponent]
    internal sealed class WorldMovementPlacedContentWatchHost : MonoBehaviour
    {
        private int lastPenCount = -1;
        private float nextCheckTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<WorldMovementPlacedContentWatchHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(WorldMovementPlacedContentWatchHost));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<WorldMovementPlacedContentWatchHost>();
        }

        private void Update()
        {
            if (Time.time < nextCheckTime)
            {
                return;
            }

            nextCheckTime = Time.time + 1.5f;
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                lastPenCount = -1;
                return;
            }

            int penCount = Object.FindObjectsByType<LivestockPenWorldSlotsController>(FindObjectsSortMode.None).Length;
            if (penCount == lastPenCount)
            {
                return;
            }

            lastPenCount = penCount;
            WorldMovementLivestockPenBoundaryBridge.EnsureAllPenFences();
            WorldMovementActorColliderBridge.EnsureAllActorColliders();
            WorldMovementPhysicsSyncRules.SyncBeforeBlockingQuery();
        }
    }
}
