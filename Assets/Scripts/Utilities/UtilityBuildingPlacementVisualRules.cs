using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>World scale / colors for utility placement ghosts and placed markers (§U2).</summary>
    public static class UtilityBuildingPlacementVisualRules
    {
        public const float MarkerWorldScale = 3f;
        public const float SpritePixelsPerUnit = 1f;
        public const int SortingOrderPlaced = 12;
        public const int SortingOrderGhost = 32000;

        public static bool IsUtilityBuilding(string buildingId)
        {
            return UtilityBlueprintRegistry.IsUtilityBuildingCode(buildingId);
        }

        public static Color GetMarkerColor(string buildingId)
        {
            if (string.Equals(buildingId, "UT001", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.95f, 0.78f, 0.2f, 0.92f);
            }

            if (string.Equals(buildingId, "UT002", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.45f, 0.82f, 0.45f, 0.92f);
            }

            if (string.Equals(buildingId, "UT003", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.35f, 0.7f, 0.95f, 0.92f);
            }

            if (string.Equals(buildingId, "UT004", System.StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.75f, 0.55f, 0.95f, 0.92f);
            }

            return new Color(0.55f, 0.88f, 0.95f, 0.55f);
        }

        public static Color GetGhostColor(string buildingId)
        {
            Color c = GetMarkerColor(buildingId);
            c.a = 0.5f;
            return c;
        }
    }
}
