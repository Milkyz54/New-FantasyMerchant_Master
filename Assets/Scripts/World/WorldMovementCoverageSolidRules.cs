using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// V9 §12.2 / §20.3 / §20.4 (round 6, A3/A4) — pure size rules for the three remaining walk-through gaps
    /// and the base-only building collider. Kept values: SpriteFitRatio 0.9, MinSolidLocalSize 0.35,
    /// InteractReachWorld 0.65 (unchanged in WorldMovementObstacleColliderSizeRules).
    /// </summary>
    public static class WorldMovementCoverageSolidRules
    {
        /// <summary>§20.4 — shop / merchant NPC solid circle radius in WORLD units.</summary>
        public const float ShopNpcSolidWorldRadius = 0.35f;

        /// <summary>§20.4 — water collider is inset from the water edge by this many world units.</summary>
        public const float WaterEdgeInsetWorld = 0.3f;

        /// <summary>§20.3 — base collider width = base × 0.95.</summary>
        public const float BaseWidthRatio = 0.95f;

        /// <summary>§20.3 — base collider depth = lowest 60% of the sprite height.</summary>
        public const float BaseDepthRatio = 0.6f;

        /// <summary>
        /// Solid radius for a shop NPC, taken from how big the NPC actually looks.
        ///
        /// The flat 0.35 made every merchant 0.7 wide to walk into while the sprite was 2.2 wide, so
        /// the player walked through most of the visible body — the "เดินทะลุ NPC" the owner reported.
        /// Both values were as configured; nothing related them to each other.
        ///
        /// One constant cannot serve them either: the shop-interior merchant is 2.2 × 2.2 and the
        /// CityIndoor one is 2.5 × 2.0, so a radius that fits the first pokes out of the second.
        /// Using the smaller of the two visible sides keeps the circle inside the body whatever the
        /// NPC's size — including the real art that will replace these squares, which may well arrive
        /// taller than it is wide.
        ///
        /// <paramref name="visibleWorldSize"/> of zero (no renderer to measure) falls back to the old
        /// constant, so nothing loses a collider it had.
        /// </summary>
        public static float ResolveShopNpcLocalRadius(Vector3 lossyScale, Vector2 visibleWorldSize)
        {
            float s = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y));
            return ResolveShopNpcWorldRadius(visibleWorldSize) / Mathf.Max(0.01f, s);
        }

        /// <summary>Half the narrower visible side, never below the old constant.</summary>
        public static float ResolveShopNpcWorldRadius(Vector2 visibleWorldSize)
        {
            float narrowSide = Mathf.Min(Mathf.Abs(visibleWorldSize.x), Mathf.Abs(visibleWorldSize.y));
            return Mathf.Max(ShopNpcSolidWorldRadius, narrowSide * 0.5f);
        }

        /// <summary>Water solid in the water object's local space: sprite size minus 2 × inset (world → local), never below 0.</summary>
        public static Vector2 ResolveWaterInsetLocalSize(Vector2 spriteLocalSize, Vector3 lossyScale)
        {
            float sx = Mathf.Max(0.01f, Mathf.Abs(lossyScale.x));
            float sy = Mathf.Max(0.01f, Mathf.Abs(lossyScale.y));
            return new Vector2(
                Mathf.Max(0f, Mathf.Abs(spriteLocalSize.x) - (2f * WaterEdgeInsetWorld / sx)),
                Mathf.Max(0f, Mathf.Abs(spriteLocalSize.y) - (2f * WaterEdgeInsetWorld / sy)));
        }

        /// <summary>
        /// §20.3 base-only collider from the sprite's local bounds: width = sprite width × 0.95, depth = bottom 60% of
        /// the sprite height, anchored at the sprite bottom. Optional footprint cap (local units, ≤ 0 = none).
        /// Minimum side = MinSolidLocalSize.
        /// </summary>
        public static void ResolveBuildingBase(
            Bounds spriteLocalBounds,
            Vector2 footprintLocalCap,
            out Vector2 size,
            out Vector2 offset)
        {
            float w = Mathf.Abs(spriteLocalBounds.size.x) * BaseWidthRatio;
            float d = Mathf.Abs(spriteLocalBounds.size.y) * BaseDepthRatio;
            if (footprintLocalCap.x > 0f)
            {
                w = Mathf.Min(w, footprintLocalCap.x * BaseWidthRatio);
            }

            if (footprintLocalCap.y > 0f)
            {
                d = Mathf.Min(d, footprintLocalCap.y);
            }

            w = Mathf.Max(w, WorldMovementObstacleColliderSizeRules.MinSolidLocalSize);
            d = Mathf.Max(d, WorldMovementObstacleColliderSizeRules.MinSolidLocalSize);
            size = new Vector2(w, d);
            offset = new Vector2(spriteLocalBounds.center.x, spriteLocalBounds.min.y + (d * 0.5f));
        }

        /// <summary>
        /// §20.4 Placed_* — solid from the BuildingDB footprint (gridW × gridH tiles, 1 tile = 1 unit), not the marker sprite:
        /// width = gridW × 0.95, depth = 0.6 × gridH, bottom of the footprint (marker = footprint centre). WORLD units.
        /// Returns false for something without a size of its own (grid 0×0; RD001–003 until they were drawn, 2026-12-26).
        /// </summary>
        public static bool TryResolvePlacedFootprintWorld(int gridW, int gridH, out Vector2 size, out Vector2 offset)
        {
            size = Vector2.zero;
            offset = Vector2.zero;
            if (gridW <= 0 || gridH <= 0)
            {
                return false;
            }

            float w = gridW * BaseWidthRatio;
            float d = gridH * BaseDepthRatio;
            size = new Vector2(w, d);
            offset = new Vector2(0f, (-gridH * 0.5f) + (d * 0.5f));
            return true;
        }

        /// <summary>Placed_* buildings that must stay walkable / have their own boundary.</summary>
        public static bool IsPlacedFootprintSolidExcluded(string buildingId)
        {
            return string.Equals(buildingId, "FP001", System.StringComparison.OrdinalIgnoreCase)   // farm plot: walkable (§20.2)
                || string.Equals(buildingId, "AF001", System.StringComparison.OrdinalIgnoreCase); // pen: PenMovementBoundary fence
        }

        /// <summary>Scene buildings that get the base-only collider (props like Well / TrashCan / CraftingStation keep the full box).</summary>
        public static bool IsBuildingObstacleName(string objectName, bool hasCityBuildingComponent)
        {
            if (string.IsNullOrEmpty(objectName))
            {
                return false;
            }

            return hasCityBuildingComponent
                || objectName.StartsWith("ShopArea_", System.StringComparison.Ordinal)
                || string.Equals(objectName, "NolandShop_Building", System.StringComparison.Ordinal)
                || string.Equals(objectName, "CityMarketHall", System.StringComparison.Ordinal)
                || string.Equals(objectName, "House", System.StringComparison.Ordinal)
                || string.Equals(objectName, "House_Sprite", System.StringComparison.Ordinal)
                || string.Equals(objectName, "Warehouse", System.StringComparison.Ordinal);
        }
    }
}
