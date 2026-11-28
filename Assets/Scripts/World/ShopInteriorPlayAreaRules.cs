using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC — play-area AABB for ShopInterior_* scenes, taken from the room instead of the player spawn.
    ///
    /// The room is built around <c>ShopInteriorRoot</c> at the scene origin: floor, walls and the
    /// <c>PatrolZone</c> trigger all span <c>PatrolHalfExtents</c> about that root
    /// (see <see cref="ShopInteriorNpcSpawner.EnsureInteriorShell"/>). Centring the play area on
    /// <c>ShopInteriorDef.PlayerSpawn</c> (0, -2.5) instead shifted the box 2.5 units down, so the whole
    /// strip above y = +0.5 — exactly where the merchants stand — read as OUTSIDE the play area.
    /// <see cref="WorldMovementBlockingRules.ResolveMovement"/> then saw the origin cell as blocked, took
    /// the <see cref="WorldMovementStuckEscapeRules.AllowMoveWhileStuck"/> branch and granted every move,
    /// which is why shop NPCs could be walked straight through up there.
    /// </summary>
    public static class ShopInteriorPlayAreaRules
    {
        public const string InteriorRootName = "ShopInteriorRoot";
        public const string PatrolZoneName = "PatrolZone";

        /// <summary>Room centre in world space: the interior root when present, else the scene origin.</summary>
        public static Vector3 ResolveRoomCenter(Transform interiorRoot)
        {
            return interiorRoot != null ? interiorRoot.position : Vector3.zero;
        }

        public static Bounds BuildBounds(Vector3 roomCenter, Vector2 halfExtents)
        {
            float hw = Mathf.Max(0.5f, halfExtents.x);
            float hh = Mathf.Max(0.5f, halfExtents.y);
            return new Bounds(roomCenter, new Vector3(hw * 2f, hh * 2f, 0.1f));
        }

        /// <summary>
        /// Live room bounds for an interior def. Prefers the PatrolZone trigger the shell already sized
        /// to the room, so the play area can never drift from the geometry the player actually sees.
        /// </summary>
        public static Bounds BuildBoundsForInterior(ShopInteriorDef def)
        {
            GameObject rootGo = GameObject.Find(InteriorRootName);
            Transform root = rootGo != null ? rootGo.transform : null;

            if (root != null)
            {
                Transform zone = root.Find(PatrolZoneName);
                if (zone != null)
                {
                    BoxCollider2D col = zone.GetComponent<BoxCollider2D>();
                    if (col != null && col.bounds.size.x > 0.1f && col.bounds.size.y > 0.1f)
                    {
                        return col.bounds;
                    }
                }
            }

            return BuildBounds(ResolveRoomCenter(root), def.PatrolHalfExtents);
        }
    }
}
