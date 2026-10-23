using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC — play area of a shop interior. The room is built around <c>ShopInteriorRoot</c>: the floor, the
    /// walls and the patrol zone all sit at the root with <c>PatrolHalfExtents</c> reaching out from it.
    /// The blocking rules used to centre the same box on <c>PlayerSpawn</c> instead, which is offset to the
    /// door end of the room (0, -2.5). With half-extents of (5.5, 3.5) that pushed the play area down to
    /// Y ≤ 1.0 while the room itself reaches Y = 3.5, so the whole counter end — exactly where the shop
    /// NPCs stand — counted as "outside the play area".
    /// That is worse than it sounds: once every candidate position is outside, origin included,
    /// <see cref="WorldMovementStuckEscapeRules.AllowMoveWhileStuck"/> correctly concludes the hero is
    /// trapped and lets them move freely — so blocking was disabled for the half of the room that mattered
    /// and the hero walked straight through the merchants.
    /// </summary>
    public static class ShopInteriorPlayAreaRules
    {
        /// <summary>Mirrors <c>ShopInteriorNpcSpawner.EnsurePatrolZone</c>: the room is centred on its root.</summary>
        public static Bounds ResolveBounds(Vector3 interiorRootWorldPosition, Vector2 patrolHalfExtents)
        {
            return new Bounds(
                interiorRootWorldPosition,
                new Vector3(
                    Mathf.Abs(patrolHalfExtents.x) * 2f,
                    Mathf.Abs(patrolHalfExtents.y) * 2f,
                    0.1f));
        }

        /// <summary>Guard for the bug above: the room the hero walks in must contain the NPC positions.</summary>
        public static bool ContainsRoomPoint(Bounds bounds, Vector2 roomLocalPoint)
        {
            return roomLocalPoint.x >= bounds.min.x
                && roomLocalPoint.x <= bounds.max.x
                && roomLocalPoint.y >= bounds.min.y
                && roomLocalPoint.y <= bounds.max.y;
        }
    }
}
