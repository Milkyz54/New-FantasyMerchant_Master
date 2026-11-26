using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// V9 §20.3 C05 (round 6, A4) — single hook called by WorldMovementObstacleColliderRules after it sizes a
    /// building's solid box: shrink it to the base (width × 0.95, bottom 60% of the sprite, capped by the BuildingDB
    /// footprint when known) so the hero can walk behind the roof. Trees/rocks/props are untouched; the interact
    /// trigger keeps its full size.
    /// </summary>
    public static class WorldMovementBuildingBaseColliderBridge
    {
        public static bool TryApply(BoxCollider2D col, Transform buildingRoot)
        {
            if (col == null || buildingRoot == null)
            {
                return false;
            }

            CityBuilding cityBuilding = buildingRoot.GetComponent<CityBuilding>();
            if (!WorldMovementCoverageSolidRules.IsBuildingObstacleName(buildingRoot.name, cityBuilding != null))
            {
                return false;
            }

            SpriteRenderer sr = buildingRoot.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null)
            {
                return false;
            }

            Vector2 footprintCap = Vector2.zero;
            if (cityBuilding != null
                && BuildingDataCatalog.TryGetBuilding(cityBuilding.BuildingId, out BuildingEntryJson def)
                && def != null && def.gridW > 0 && def.gridH > 0)
            {
                Vector3 s = buildingRoot.lossyScale;
                footprintCap = new Vector2(
                    def.gridW / Mathf.Max(0.01f, Mathf.Abs(s.x)),
                    def.gridH / Mathf.Max(0.01f, Mathf.Abs(s.y)));
            }

            WorldMovementCoverageSolidRules.ResolveBuildingBase(sr.sprite.bounds, footprintCap, out Vector2 size, out Vector2 offset);
            col.size = size;
            col.offset = offset;
            return true;
        }
    }
}
