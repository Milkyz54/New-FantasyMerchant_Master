using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>§NC — runtime perimeter + building colliders (AfterSceneLoad, deferred).</summary>
    public static class WorldMovementColliderBootstrap
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            ApplyForActiveScene();
            ScheduleApply();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyForActiveScene();
            ScheduleApply();
        }

        private static void ScheduleApply()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (Object.FindFirstObjectByType<WorldMovementColliderSceneHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(WorldMovementColliderSceneHost));
            host.AddComponent<WorldMovementColliderSceneHost>();
        }

        internal static void ApplyForActiveScene()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            EnsurePerimeter();
            EnsureObstacleColliders();
            WorldMovementLivestockPenBoundaryBridge.EnsureAllPenFences();
            WorldMovementActorColliderBridge.EnsureAllActorColliders();
            WorldMovementInteriorSolidWallBridge.EnsureSolidInteriorWalls();
            WorldMovementTagColliderBootstrap.ApplyAllTagsInActiveScene();
            WorldMovementPhysicsSyncRules.SyncBeforeBlockingQuery();
            AttachPlayerLateClamp();
        }

        private static void AttachPlayerLateClamp()
        {
            PlayerStats stats = Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats != null)
            {
                EnsurePlayerMovementBridges(stats.gameObject);
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                EnsurePlayerMovementBridges(player);
            }
        }

        private static void EnsurePlayerMovementBridges(GameObject player)
        {
            WorldMovementPlayerColliderShapeBridge.EnsureOnPlayer(player);
            WorldMovementPlayerRigidbodyPolicyBridge.EnsureOnPlayer(player);
            WorldMovementPlayerFixedClampBridge.EnsureOnPlayer(player);
            WorldMovementPlayerLateClampBridge.EnsureOnPlayer(player);
        }

        /// <summary>Also for whoever makes the ground larger: until the edge has moved with it, the old one bars the way across the middle of the zone.</summary>
        internal static void EnsurePerimeter()
        {
            if (!WorldMovementPlayAreaBoundsRules.TryGetPlayAreaBounds(out Bounds playArea))
            {
                return;
            }

            string rootName = WorldMovementPlayAreaBoundsRules.GetBoundaryRootName();
            // Destroying waits for the end of the frame. Put out of sight at once, or a second call in the same frame would find
            // this one again and leave the walls of the first call standing for good.
            while (GameObject.Find(rootName) is { } existing && existing)
            {
                existing.SetActive(false);
                Object.Destroy(existing);
            }

            GameObject rootGo = new GameObject(rootName);
            WorldMovementBoundaryColliderRules.EnsurePerimeterWalls(rootGo.transform, playArea);
        }

        private static void EnsureObstacleColliders()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
            {
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    Transform t = all[i];
                    if (!WorldMovementObstacleColliderRules.ShouldAddSolidCollider(t))
                    {
                        continue;
                    }

                    WorldMovementObstacleColliderRules.EnsureSolidCollider(t.gameObject);
                }
            }
        }
    }
}
