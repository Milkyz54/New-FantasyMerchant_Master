using FantasyMerchant.Combat.Dungeon;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC coverage — backs scene water with a solid collider when the §NC-D rect rules do not cover it
    /// (Main's root-level WaterZone). Self-contained like the gather-node host: zone layouts build their
    /// water a few frames into the scene, which the one-shot collider bootstrap window cannot promise to
    /// catch. Water under ForestRoot is left alone — the rect rules already own it.
    /// </summary>
    [DisallowMultipleComponent]
    internal sealed class WorldMovementSceneWaterSolidHost : MonoBehaviour
    {
        private const string SolidChildName = "MovementBlockCollider";
        private const float RescanInterval = 1f;

        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (FindFirstObjectByType<WorldMovementSceneWaterSolidHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(WorldMovementSceneWaterSolidHost));
            DontDestroyOnLoad(go);
            go.AddComponent<WorldMovementSceneWaterSolidHost>();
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
            EnsureWaterSolid();
        }

        private static void EnsureWaterSolid()
        {
            GameObject water = GameObject.Find(WorldMovementSceneWaterObstacleRules.WaterObjectName);
            if (water == null)
            {
                return;
            }

            if (!WorldMovementSceneWaterObstacleRules.ShouldAddWaterSolid(water.name, IsUnderRectRuleRoot(water.transform)))
            {
                return;
            }

            // Same guard the actor bridge uses: anything the warp rules call walkable keeps no solid.
            if (WorldMovementWarpWalkableRules.IsWarpWalkableObject(water))
            {
                return;
            }

            if (water.transform.Find(SolidChildName) != null)
            {
                return;
            }

            var child = new GameObject(SolidChildName);
            child.transform.SetParent(water.transform, false);
            child.transform.localPosition = Vector3.zero;

            BoxCollider2D box = child.AddComponent<BoxCollider2D>();
            box.isTrigger = false;
            box.size = WorldMovementSceneWaterObstacleRules.ResolveSolidLocalSize(ResolveSpriteLocalSize(water));
            DungeonFloorLayoutPhysics.ApplyGroundLayer(child);
            child.AddComponent<WorldMovementBlockingColliderMarker>();
            WorldMovementTagApplyRules.TrySetTag(child, WorldMovementTagDefinitions.Solid);

            // Marks the water itself as blocking geometry so the tag pass keeps it Solid instead of
            // treating a sprite without a collider as walkable FloorDeco.
            if (water.GetComponent<WorldMovementBlockingColliderMarker>() == null)
            {
                water.AddComponent<WorldMovementBlockingColliderMarker>();
            }

            WorldMovementTagApplyRules.TrySetTag(water, WorldMovementTagDefinitions.Solid);
        }

        private static bool IsUnderRectRuleRoot(Transform t)
        {
            Transform current = t;
            while (current != null)
            {
                if (string.Equals(
                        current.name,
                        WorldMovementSceneWaterObstacleRules.RectRuleRootName,
                        System.StringComparison.Ordinal))
                {
                    return true;
                }

                current = current.parent;
            }

            return false;
        }

        private static Vector2 ResolveSpriteLocalSize(GameObject water)
        {
            SpriteRenderer sr = water.GetComponent<SpriteRenderer>();
            return sr != null && sr.sprite != null
                ? (Vector2)sr.sprite.bounds.size
                : Vector2.one;
        }
    }
}
