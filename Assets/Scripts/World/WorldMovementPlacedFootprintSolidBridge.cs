using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// V9 §12.2 #3 / §20.4 (round 6, A3) — Placed_* markers get a solid sized from the BuildingDB footprint
    /// (gridW × gridH), NOT from the tiny marker sprite, right when the marker is spawned — which is also the path
    /// used after loading a save (RestorePlacementsFromSave → SpawnPlacementWorldMarker). Saved positions are not moved.
    /// FP001 (walkable farm plot), AF001 (own pen fence) and anything without a size (0×0) get nothing.
    /// </summary>
    public static class WorldMovementPlacedFootprintSolidBridge
    {
        public const string SolidChildName = "MovementBlockCollider";

        public static bool Apply(GameObject marker, BuildingEntryJson def)
        {
            if (marker == null || def == null
                || !WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking()
                || WorldMovementCoverageSolidRules.IsPlacedFootprintSolidExcluded(def.id)
                || !WorldMovementCoverageSolidRules.TryResolvePlacedFootprintWorld(def.gridW, def.gridH, out Vector2 worldSize, out Vector2 worldOffset))
            {
                return false;
            }

            Transform existing = marker.transform.Find(SolidChildName);
            GameObject child = existing != null ? existing.gameObject : new GameObject(SolidChildName);
            if (existing == null)
            {
                child.transform.SetParent(marker.transform, false);
                child.transform.localPosition = Vector3.zero;
            }

            BoxCollider2D box = child.GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = child.AddComponent<BoxCollider2D>();
            }

            Vector3 s = marker.transform.lossyScale;
            float sx = Mathf.Max(0.01f, Mathf.Abs(s.x));
            float sy = Mathf.Max(0.01f, Mathf.Abs(s.y));
            box.isTrigger = false;
            box.size = new Vector2(worldSize.x / sx, worldSize.y / sy);
            box.offset = new Vector2(worldOffset.x / sx, worldOffset.y / sy);
            DungeonFloorLayoutPhysics.ApplyGroundLayer(child);
            if (child.GetComponent<WorldMovementBlockingColliderMarker>() == null)
            {
                child.AddComponent<WorldMovementBlockingColliderMarker>();
            }

            WorldMovementTagApplyRules.TrySetTag(child, WorldMovementTagDefinitions.Solid);
            return true;
        }
    }
}
