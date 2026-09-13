using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC coverage — gives blocking gather nodes (tree / rock) a solid child collider and keeps it in
    /// sync with the node's visibility. Self-contained on purpose: nodes are scattered a few frames after
    /// scene load by <c>FarmGatherRuntimeSpawner</c> and can respawn days later, which the one-shot
    /// collider bootstrap window cannot cover. Gather / interaction logic is not touched — the node keeps
    /// its own interact trigger and the solid stays inside it.
    /// </summary>
    [DefaultExecutionOrder(210)]
    [DisallowMultipleComponent]
    internal sealed class WorldMovementGatherNodeSolidHost : MonoBehaviour
    {
        private const string SolidChildName = "MovementBlockCollider";
        private const float RescanInterval = 0.5f;

        private readonly List<FarmGatherNode> nodes = new List<FarmGatherNode>();
        private readonly List<Collider2D> solids = new List<Collider2D>();
        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (FindFirstObjectByType<WorldMovementGatherNodeSolidHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(WorldMovementGatherNodeSolidHost));
            DontDestroyOnLoad(go);
            go.AddComponent<WorldMovementGatherNodeSolidHost>();
        }

        private void Update()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return;
            }

            if (Time.unscaledTime >= nextScanTime)
            {
                nextScanTime = Time.unscaledTime + RescanInterval;
                Rescan();
            }

            SyncSolids();
        }

        private void Rescan()
        {
            nodes.Clear();
            solids.Clear();

            FarmGatherNode[] found = FindObjectsByType<FarmGatherNode>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                FarmGatherNode node = found[i];
                if (node == null
                    || !WorldMovementGatherNodeObstacleRules.ShouldBlockKind(node.Kind))
                {
                    continue;
                }

                Collider2D solid = EnsureSolidChild(node);
                if (solid == null)
                {
                    continue;
                }

                nodes.Add(node);
                solids.Add(solid);
            }
        }

        private void SyncSolids()
        {
            for (int i = nodes.Count - 1; i >= 0; i--)
            {
                FarmGatherNode node = nodes[i];
                Collider2D solid = solids[i];
                if (node == null || solid == null)
                {
                    nodes.RemoveAt(i);
                    solids.RemoveAt(i);
                    continue;
                }

                bool block = WorldMovementGatherNodeObstacleRules.ShouldSolidBlock(
                    IsSpriteVisible(node),
                    IsInteractTriggerEnabled(node));
                if (solid.enabled != block)
                {
                    solid.enabled = block;
                }
            }
        }

        private static Collider2D EnsureSolidChild(FarmGatherNode node)
        {
            Transform existing = node.transform.Find(SolidChildName);
            if (existing != null)
            {
                return existing.GetComponent<Collider2D>();
            }

            var child = new GameObject(SolidChildName);
            child.transform.SetParent(node.transform, false);
            child.transform.localPosition = Vector3.zero;

            BoxCollider2D box = child.AddComponent<BoxCollider2D>();
            box.isTrigger = false;
            box.size = WorldMovementGatherNodeObstacleRules.ResolveSolidLocalSize(ResolveSpriteLocalSize(node));
            DungeonFloorLayoutPhysics.ApplyGroundLayer(child);
            child.AddComponent<WorldMovementBlockingColliderMarker>();
            WorldMovementTagApplyRules.TrySetTag(child, WorldMovementTagDefinitions.Solid);
            return box;
        }

        private static Vector2 ResolveSpriteLocalSize(FarmGatherNode node)
        {
            SpriteRenderer sr = node.GetComponent<SpriteRenderer>();
            return sr != null && sr.sprite != null
                ? (Vector2)sr.sprite.bounds.size
                : Vector2.one;
        }

        private static bool IsSpriteVisible(FarmGatherNode node)
        {
            SpriteRenderer sr = node.GetComponent<SpriteRenderer>();
            return sr != null && sr.enabled;
        }

        private static bool IsInteractTriggerEnabled(FarmGatherNode node)
        {
            Collider2D[] cols = node.GetComponents<Collider2D>();
            for (int i = 0; i < cols.Length; i++)
            {
                if (cols[i] != null && cols[i].isTrigger)
                {
                    return cols[i].enabled;
                }
            }

            return true;
        }
    }
}
