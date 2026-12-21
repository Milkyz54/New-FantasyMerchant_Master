using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Design §15 — Manhattan ≤5 tiles between building centers.</summary>
    public static class BuildingSynergyRangeRules
    {
        public const float WorldUnitsPerTile = 1f;
        public const int MaxManhattanTiles = 5;

        public static int ManhattanTileDistance(float ax, float ay, float bx, float by)
        {
            int dx = Mathf.RoundToInt(Mathf.Abs(ax - bx) / WorldUnitsPerTile);
            int dy = Mathf.RoundToInt(Mathf.Abs(ay - by) / WorldUnitsPerTile);
            return dx + dy;
        }

        public static bool IsWithinSynergyRange(in BuildingSynergyPlacementSnapshot a, in BuildingSynergyPlacementSnapshot b)
        {
            return string.Equals(a.Scene, b.Scene, System.StringComparison.OrdinalIgnoreCase)
                && ManhattanTileDistance(a.WorldX, a.WorldY, b.WorldX, b.WorldY) <= MaxManhattanTiles;
        }
    }
}
