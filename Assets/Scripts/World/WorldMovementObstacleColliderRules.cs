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
        private const float MaxBuildingColliderSize = 0.6f;
        private const float MinBuildingColliderSize = 0.35f;
        // interact trigger must extend past hero stop (child solid 0.3 + hero 0.4) + margin
        private const float MinInteractTriggerSize = 2.0f;

        public static bool ShouldAddSolidCollider(Transform t)
        {
            if (t == null)
            {
                return false;
            }

            if (WorldMovementWarpWalkableRules.IsWarpWalkableObject(t.gameObject))
            {
                return false;
            }

            if (t.GetComponent<LivestockPenWorldSlotsController>() != null)
            {
                return false;
            }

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

            CityBuilding cityBuilding = t.GetComponent<CityBuilding>();
            if (cityBuilding != null && !name.Contains("Door", System.StringComparison.OrdinalIgnoreCase))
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

            float sx = Mathf.Max(Mathf.Abs(go.transform.lossyScale.x), 0.01f);
            float sy = Mathf.Max(Mathf.Abs(go.transform.lossyScale.y), 0.01f);
            float minX = MinInteractTriggerSize / sx;
            float minY = MinInteractTriggerSize / sy;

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
            if (sr != null && sr.sprite != null)
            {
                Vector2 spriteSize = sr.sprite.bounds.size;
                Vector3 scale = t.lossyScale;
                float w = Mathf.Clamp(spriteSize.x * Mathf.Abs(scale.x) * 0.85f, MinBuildingColliderSize, MaxBuildingColliderSize);
                float h = Mathf.Clamp(spriteSize.y * Mathf.Abs(scale.y) * 0.85f, MinBuildingColliderSize, MaxBuildingColliderSize);
                return new Vector2(w, h);
            }

            Vector3 s = t.lossyScale;
            float fw = Mathf.Clamp(Mathf.Abs(s.x) * 0.85f, MinBuildingColliderSize, MaxBuildingColliderSize);
            float fh = Mathf.Clamp(Mathf.Abs(s.y) * 0.85f, MinBuildingColliderSize, MaxBuildingColliderSize);
            return new Vector2(fw, fh);
        }
    }
}
