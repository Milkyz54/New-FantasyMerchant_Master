using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// §NC — makes the shop markers on CityIndoor solid: the player bumps into a shop instead of
    /// walking over it, and still opens it with [E].
    ///
    /// Shop doors carry <see cref="ShopInteriorDoor"/>, which the warp-walkable rules deliberately
    /// treat as pass-through, so <c>WorldMovementCoverageSolidHost</c> and the obstacle rules both
    /// skip them. This host is scoped to shop doors only and adds the solid directly, leaving zone
    /// warps and every other walkable trigger alone. Same self-installed 0.5 s rescan as the other
    /// coverage hosts, because the doors are spawned and re-laid-out after the scene loads.
    /// </summary>
    [DefaultExecutionOrder(213)]
    [DisallowMultipleComponent]
    public sealed class CityIndoorShopDoorSolidHost : MonoBehaviour
    {
        private const string SolidChildName = "MovementBlockCollider";
        private const float RescanInterval = 0.5f;
        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindFirstObjectByType<CityIndoorShopDoorSolidHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(CityIndoorShopDoorSolidHost));
            DontDestroyOnLoad(go);
            go.AddComponent<CityIndoorShopDoorSolidHost>();
        }

        private void Update()
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking()
                || Time.unscaledTime < nextScanTime)
            {
                return;
            }

            nextScanTime = Time.unscaledTime + RescanInterval;
            Rescan();
        }

        public static void Rescan()
        {
            ShopInteriorDoor[] doors = FindObjectsByType<ShopInteriorDoor>(FindObjectsSortMode.None);
            for (int i = 0; i < doors.Length; i++)
            {
                if (doors[i] != null)
                {
                    EnsureShopDoorSolid(doors[i].gameObject);
                }
            }
        }

        /// <summary>Adds the non-trigger child. Returns null when the door has no interact trigger yet.</summary>
        public static BoxCollider2D EnsureShopDoorSolid(GameObject door)
        {
            if (door == null || door.GetComponent<ShopInteriorDoor>() == null)
            {
                return null;
            }

            BoxCollider2D trigger = ResolveTrigger(door);
            if (trigger == null)
            {
                return null;
            }

            SpriteRenderer sr = door.GetComponent<SpriteRenderer>();
            Vector2 spriteLocalSize = sr != null && sr.sprite != null
                ? (Vector2)sr.sprite.bounds.size
                : trigger.size;

            Transform existing = door.transform.Find(SolidChildName);
            GameObject child;
            if (existing != null)
            {
                child = existing.gameObject;
            }
            else
            {
                child = new GameObject(SolidChildName);
                child.transform.SetParent(door.transform, false);
                child.transform.localPosition = Vector3.zero;
            }

            BoxCollider2D solid = child.GetComponent<BoxCollider2D>();
            if (solid == null)
            {
                if (child.GetComponent<Collider2D>() != null)
                {
                    return null; // another solid shape is already there — leave it
                }

                solid = child.AddComponent<BoxCollider2D>();
            }

            solid.isTrigger = false;
            solid.offset = trigger.offset;
            solid.size = CityIndoorShopDoorSolidRules.ResolveSolidLocalSize(spriteLocalSize, trigger.size);

            DungeonFloorLayoutPhysics.ApplyGroundLayer(child);
            if (child.GetComponent<WorldMovementBlockingColliderMarker>() == null)
            {
                child.AddComponent<WorldMovementBlockingColliderMarker>();
            }

            WorldMovementTagApplyRules.TrySetTag(child, WorldMovementTagDefinitions.Solid);
            return solid;
        }

        private static BoxCollider2D ResolveTrigger(GameObject door)
        {
            BoxCollider2D[] cols = door.GetComponents<BoxCollider2D>();
            for (int i = 0; i < cols.Length; i++)
            {
                if (cols[i] != null && cols[i].isTrigger)
                {
                    return cols[i];
                }
            }

            return null;
        }
    }
}
