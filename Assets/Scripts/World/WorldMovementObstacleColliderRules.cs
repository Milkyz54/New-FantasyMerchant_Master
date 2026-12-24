using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A/C — solid colliders on building/shop visuals that were sprite-only.</summary>
    public static class WorldMovementObstacleColliderRules
    {
        private const string SolidChildName = "MovementBlockCollider";

        public static bool ShouldAddSolidCollider(Transform t)
        {
            if (t == null)
            {
                return false;
            }

            // The name first: it rules out nearly everything in a zone of thousands of trees and flowers.
            return IsBuilding(t)
                && !WorldMovementWarpWalkableRules.IsWarpWalkableObject(t.gameObject)
                && !t.TryGetComponent<LivestockPenWorldSlotsController>(out _);
        }

        private static bool IsBuilding(Transform t)
        {
            string name = t.name;
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            if (name.StartsWith("ShopArea_", System.StringComparison.Ordinal)
                || string.Equals(name, "NolandShop_Building", System.StringComparison.Ordinal)
                || string.Equals(name, "CityMarketHall", System.StringComparison.Ordinal)
                || string.Equals(name, "House", System.StringComparison.Ordinal)
                || string.Equals(name, "House_Sprite", System.StringComparison.Ordinal)
                || string.Equals(name, "FarmZone_Sprite", System.StringComparison.Ordinal)
                || string.Equals(name, "Well", System.StringComparison.Ordinal)
                || string.Equals(name, "TrashCan", System.StringComparison.Ordinal)
                || string.Equals(name, "CraftingStation", System.StringComparison.Ordinal)
                || string.Equals(name, "Warehouse", System.StringComparison.Ordinal))
            {
                return true;
            }

            if (t.TryGetComponent<CityBuilding>(out CityBuilding cityBuilding) && !name.Contains("Door", System.StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(
                    cityBuilding.BuildingId,
                    AnimalFarmSystem.LivestockPenBuildingId,
                    System.StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        public static void EnsureSolidCollider(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            EnsureMinInteractTriggerOnRoot(go);

            if (go.GetComponent<WorldMovementBlockingColliderMarker>() != null)
            {
                return;
            }

            Collider2D existing = go.GetComponent<Collider2D>();
            if (existing != null && existing.isTrigger)
            {
                EnsureSolidChildCollider(go);
                return;
            }

            if (existing != null && !existing.isTrigger)
            {
                return;
            }

            BoxCollider2D col = go.GetComponent<BoxCollider2D>();
            if (col == null)
            {
                col = go.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = false;
            col.size = ResolveColliderSize(go.transform);
            WorldMovementBuildingBaseColliderBridge.TryApply(col, go.transform); // V9 C05: buildings block at the base only
            DungeonFloorLayoutPhysics.ApplyGroundLayer(go);
            go.AddComponent<WorldMovementBlockingColliderMarker>();
        }

        private static void EnsureSolidChildCollider(GameObject go)
        {
            EnsureMinInteractTriggerOnRoot(go);

            if (go.transform.Find(SolidChildName) != null)
            {
                return;
            }

            GameObject child = new GameObject(SolidChildName);
            child.transform.SetParent(go.transform, false);
            child.transform.localPosition = Vector3.zero;

            BoxCollider2D col = child.AddComponent<BoxCollider2D>();
            col.isTrigger = false;
            col.size = ResolveColliderSize(go.transform);
            WorldMovementBuildingBaseColliderBridge.TryApply(col, go.transform); // V9 C05 (child shares the root's local frame)
            DungeonFloorLayoutPhysics.ApplyGroundLayer(child);
            child.AddComponent<WorldMovementBlockingColliderMarker>();
            go.AddComponent<WorldMovementBlockingColliderMarker>();
        }

        private static void EnsureMinInteractTriggerOnRoot(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            BoxCollider2D[] cols = go.GetComponents<BoxCollider2D>();
            BoxCollider2D triggerCol = null;
            for (int i = 0; i < cols.Length; i++)
            {
                BoxCollider2D c = cols[i];
                if (c != null && c.isTrigger)
                {
                    triggerCol = c;
                    break;
                }
            }

            if (triggerCol == null)
            {
                return;
            }

            Vector2 minSize = WorldMovementObstacleColliderSizeRules.ResolveMinInteractTriggerLocalSize(
                ResolveColliderSize(go.transform),
                go.transform.lossyScale);
            float minX = minSize.x;
            float minY = minSize.y;

            if (triggerCol.size.x >= minX && triggerCol.size.y >= minY)
            {
                return;
            }

            triggerCol.size = new Vector2(
                Mathf.Max(triggerCol.size.x, minX),
                Mathf.Max(triggerCol.size.y, minY));
        }

        private static Vector2 ResolveColliderSize(Transform t)
        {
            SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
            Vector2 spriteLocalSize = sr != null && sr.sprite != null
                ? (Vector2)sr.sprite.bounds.size
                : Vector2.one;

            return WorldMovementObstacleColliderSizeRules.ResolveSolidLocalSize(t.name, spriteLocalSize);
        }
    }
}
