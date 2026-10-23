using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC-A.5 / §NC-B / §NC-C coverage — keeps actor solids in sync in every open-world scene, not just
    /// Main. Shop NPCs, monsters, the Kappa and the city raid boss are all built at runtime, so the
    /// collider bootstrap window can miss them; this host re-runs <see cref="WorldMovementActorColliderBridge"/>
    /// whenever the actor population changes. The bridge itself is idempotent (it skips actors that
    /// already own a solid child), so a rescan is free once everyone is covered.
    /// </summary>
    [DisallowMultipleComponent]
    internal sealed class WorldMovementActorSolidRescanHost : MonoBehaviour
    {
        private const float RescanInterval = 1f;

        private int lastActorCount = WorldMovementActorSolidRescanRules.UnknownActorCount;
        private int lastSceneHandle;
        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (FindFirstObjectByType<WorldMovementActorSolidRescanHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(WorldMovementActorSolidRescanHost));
            DontDestroyOnLoad(go);
            go.AddComponent<WorldMovementActorSolidRescanHost>();
        }

        private void Update()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (Time.unscaledTime < nextScanTime)
            {
                return;
            }

            nextScanTime = Time.unscaledTime + RescanInterval;
            ForgetCountOnSceneChange();

            int actorCount = CountDynamicActors();
            if (!WorldMovementActorSolidRescanRules.ShouldEnsureActorColliders(actorCount, lastActorCount))
            {
                return;
            }

            lastActorCount = actorCount;
            WorldMovementActorColliderBridge.EnsureAllActorColliders();
            WorldMovementPhysicsSyncRules.SyncBeforeBlockingQuery();
        }

        /// <summary>A new scene brings a new NPC population — the previous count must not suppress it.</summary>
        private void ForgetCountOnSceneChange()
        {
            Scene scene = SceneManager.GetActiveScene();
            int handle = scene.IsValid() ? scene.handle : 0;
            if (handle == lastSceneHandle)
            {
                return;
            }

            lastSceneHandle = handle;
            lastActorCount = WorldMovementActorSolidRescanRules.UnknownActorCount;
        }

        /// <summary>
        /// Cheap population probe over the actor types that appear after the bootstrap window: shop NPCs
        /// (ShopInteriorNpcSpawner), monsters (MonsterSpawner), the Kappa and the city raid boss. Typed
        /// searches only — the full ensure pass is what scans every GameObject for pedestrians, so it must
        /// stay behind this gate.
        /// </summary>
        private static int CountDynamicActors()
        {
            return Count<NpcShopMerchantNpc>()
                + Count<ShopNpcWander>()
                + Count<KappaNpc>()
                + Count<EnemyChaseAI>()
                + Count<SimpleEnemy>()
                + Count<RaidBossEnemy>();
        }

        private static int Count<T>() where T : Component
        {
            return FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        }
    }
}
