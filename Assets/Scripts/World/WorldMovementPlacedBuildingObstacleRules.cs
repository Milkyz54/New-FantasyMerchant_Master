using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC coverage — player-placed buildings live in the world as "Placed_*" markers and were
    /// walk-through: they carry only a SpriteRenderer, so the tag pass files them as walkable FloorDeco.
    /// They cannot simply be whitelisted by name, because the two marker art paths differ by an order of
    /// magnitude: the commercial pad draws a circle at ~0.5 world units (a building you can see and bump
    /// into), while the generic marker draws <c>Texture2D.whiteTexture</c> (4x4 px @64 ppu) at roughly
    /// 0.02-0.16 world units — a dot. Blocking the dot would hand the player an invisible wall many times
    /// larger than anything on screen, so the decision is made from the *rendered* size, not the name.
    /// Size the marker art to its grid footprint and it starts blocking on its own, no rule change needed.
    /// </summary>
    public static class WorldMovementPlacedBuildingObstacleRules
    {
        /// <summary>Prefix <c>BuildingSystem.SpawnPlacementWorldMarker</c> gives every placement marker.</summary>
        public const string PlacedMarkerPrefix = "Placed_";

        /// <summary>
        /// Under this the marker reads as a pin on the ground rather than a structure. The hero's own body
        /// is 0.5 across, so anything smaller would stop them on something they cannot see.
        /// </summary>
        public const float MinVisibleWorldSize = 0.25f;

        /// <summary>Same ratio as buildings — the solid hugs the sprite instead of filling it.</summary>
        public const float SolidFitRatio = 0.9f;

        public static bool IsPlacedMarkerName(string objectName)
        {
            return !string.IsNullOrEmpty(objectName)
                && objectName.StartsWith(PlacedMarkerPrefix, System.StringComparison.Ordinal);
        }

        /// <summary>
        /// <paramref name="walkableByDesign"/> covers the two placements the farm loop walks over: the
        /// livestock pen (it fences itself with PenMovementBoundary) and the farm plot (till / plant /
        /// water / harvest all happen while standing on it).
        /// </summary>
        public static bool ShouldBlockMarker(string objectName, Vector2 visibleWorldSize, bool walkableByDesign)
        {
            if (walkableByDesign || !IsPlacedMarkerName(objectName))
            {
                return false;
            }

            return Mathf.Abs(visibleWorldSize.x) >= MinVisibleWorldSize
                && Mathf.Abs(visibleWorldSize.y) >= MinVisibleWorldSize;
        }

        public static Vector2 ResolveSolidWorldSize(Vector2 visibleWorldSize)
        {
            return new Vector2(
                Mathf.Abs(visibleWorldSize.x) * SolidFitRatio,
                Mathf.Abs(visibleWorldSize.y) * SolidFitRatio);
        }
    }
}
