using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// V9 §12.2 #1–#2 / §20.4 (round 6, A3) — Fix 7 pattern (self-installed host + rules + 0.5 s rescan) for two gaps the
    /// one-shot collider bootstrap misses: shop/merchant NPCs (activated or spawned after the bootstrap window) get a
    /// solid circle of world radius 0.35; an active <c>WaterZone</c> gets a solid box inset 0.3 from its edge
    /// (skipped when a bridge plank lies on the water — the positional LakeBridgeWalkableRules keep handling that case).
    /// NPC AI, combat hitboxes and interact triggers are not touched.
    /// </summary>
    [DefaultExecutionOrder(211)]
    [DisallowMultipleComponent]
    public sealed class WorldMovementCoverageSolidHost : MonoBehaviour
    {
        private const string SolidChildName = "MovementBlockCollider";
        private const float RescanInterval = 0.5f;
        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindFirstObjectByType<WorldMovementCoverageSolidHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(WorldMovementCoverageSolidHost));
            DontDestroyOnLoad(go);
            go.AddComponent<WorldMovementCoverageSolidHost>();
        }

        private void Update()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking() || Time.unscaledTime < nextScanTime)
            {
                return;
            }

            nextScanTime = Time.unscaledTime + RescanInterval;
            Rescan();
        }

        public static void Rescan()
        {
            NpcShopMerchantNpc[] merchants = FindObjectsByType<NpcShopMerchantNpc>(FindObjectsSortMode.None);
            for (int i = 0; i < merchants.Length; i++)
            {
                if (merchants[i] != null)
                {
                    EnsureShopNpcSolid(merchants[i].gameObject);
                }
            }

            GameObject water = GameObject.Find("WaterZone");
            if (water != null)
            {
                EnsureWaterSolid(water);
            }
        }

        public static CircleCollider2D EnsureShopNpcSolid(GameObject npc)
        {
            if (npc == null || WorldMovementWarpWalkableRules.IsWarpWalkableObject(npc))
            {
                return null;
            }

            GameObject child = FindOrCreateChild(npc);
            CircleCollider2D circle = child.GetComponent<CircleCollider2D>();
            if (circle == null)
            {
                if (child.GetComponent<Collider2D>() != null)
                {
                    return null; // some other solid shape already there — leave it
                }

                circle = child.AddComponent<CircleCollider2D>();
            }

            circle.isTrigger = false;

            // Measure the NPC rather than assume a size: the two merchant bootstraps build different
            // ones (2.2 x 2.2 and 2.5 x 2.0), and real art will differ again.
            Transform art = npc.transform.Find(WorldArt.ChildName);
            SpriteRenderer sr = art != null ? art.GetComponent<SpriteRenderer>() : npc.GetComponentInChildren<SpriteRenderer>();
            Vector2 visibleWorldSize = sr != null ? (Vector2)sr.bounds.size : Vector2.zero;
            circle.radius = WorldMovementCoverageSolidRules.ResolveShopNpcLocalRadius(
                npc.transform.lossyScale, visibleWorldSize);
            FinishSolid(child);
            WorldMovementTagApplyRules.TrySetTag(npc, WorldMovementTagDefinitions.Solid);
            return circle;
        }

        public static BoxCollider2D EnsureWaterSolid(GameObject water)
        {
            if (water == null || !water.activeInHierarchy)
            {
                return null;
            }

            SpriteRenderer sr = water.GetComponent<SpriteRenderer>();
            Bounds local = sr != null && sr.sprite != null ? sr.sprite.bounds : new Bounds(Vector3.zero, Vector3.one);
            if (OverlapsBridge(water.transform, local))
            {
                return null;
            }

            Vector2 size = WorldMovementCoverageSolidRules.ResolveWaterInsetLocalSize(local.size, water.transform.lossyScale);
            if (size.x <= 0f || size.y <= 0f)
            {
                return null;
            }

            GameObject child = FindOrCreateChild(water);
            BoxCollider2D box = child.GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = child.AddComponent<BoxCollider2D>();
            }

            box.isTrigger = false;
            box.size = size;
            box.offset = local.center;
            FinishSolid(child);
            return box;
        }

        private static bool OverlapsBridge(Transform water, Bounds local)
        {
            const int steps = 8;
            for (int ix = 0; ix <= steps; ix++)
            {
                for (int iy = 0; iy <= steps; iy++)
                {
                    Vector3 p = new Vector3(
                        Mathf.Lerp(local.min.x, local.max.x, ix / (float)steps),
                        Mathf.Lerp(local.min.y, local.max.y, iy / (float)steps),
                        0f);
                    if (LakeBridgeWalkableRules.IsOnBridgeAtWorld(water.TransformPoint(p)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static GameObject FindOrCreateChild(GameObject owner)
        {
            Transform existing = owner.transform.Find(SolidChildName);
            if (existing != null)
            {
                return existing.gameObject;
            }

            var child = new GameObject(SolidChildName);
            child.transform.SetParent(owner.transform, false);
            child.transform.localPosition = Vector3.zero;
            return child;
        }

        private static void FinishSolid(GameObject child)
        {
            DungeonFloorLayoutPhysics.ApplyGroundLayer(child);
            if (child.GetComponent<WorldMovementBlockingColliderMarker>() == null)
            {
                child.AddComponent<WorldMovementBlockingColliderMarker>();
            }

            WorldMovementTagApplyRules.TrySetTag(child, WorldMovementTagDefinitions.Solid);
        }
    }
}
