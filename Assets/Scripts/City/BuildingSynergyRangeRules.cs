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
                && ManhattanTileDistance(a.WorldX, a.WorldY, b.WorldX, b.WorldY) <= Reach(a.BuildingId, b.BuildingId);
        }

        /// <summary>
        /// Five tiles, or as near as these two can come without standing on each other. Only the Mansion and the Café need more than five: the
        /// Mansion alone is ten tiles deep.
        /// </summary>
        public static int Reach(string buildingA, string buildingB) => Mathf.Max(MaxManhattanTiles, BuildingRoom.Nearest(buildingA, buildingB));
    }
}
