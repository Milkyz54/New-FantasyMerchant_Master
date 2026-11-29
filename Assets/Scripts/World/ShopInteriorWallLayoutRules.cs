using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>One wall of a shop interior, in the interior root's local frame (root scale is 1).</summary>
    public readonly struct ShopInteriorWallRect
    {
        public readonly string Name;
        public readonly Vector2 LocalCenter;
        public readonly Vector2 LocalSize;

        public ShopInteriorWallRect(string name, Vector2 localCenter, Vector2 localSize)
        {
            Name = name;
            LocalCenter = localCenter;
            LocalSize = localSize;
        }

        public Bounds ToBounds()
        {
            return new Bounds(LocalCenter, new Vector3(LocalSize.x, LocalSize.y, 0.1f));
        }

        public bool ContainsPoint(Vector2 point)
        {
            return Mathf.Abs(point.x - LocalCenter.x) <= LocalSize.x * 0.5f
                && Mathf.Abs(point.y - LocalCenter.y) <= LocalSize.y * 0.5f;
        }
    }

    /// <summary>
    /// §NC — wall geometry for a shop interior, derived from the same half-extents the play area and the
    /// PatrolZone use (see <see cref="ShopInteriorPlayAreaRules"/>), so the three can never drift apart.
    ///
    /// The positions here are the ones <c>ShopInteriorBoundaryVisuals</c> has always authored; what was
    /// missing is the collider. <c>CreateWall</c> left <c>BoxCollider2D</c> to auto-size itself from the
    /// sprite, and that sprite came from a 4x4 texture at 64 ppu — 0.0625 unit — so the north wall ended
    /// up roughly 0.75 x 0.03 instead of 12 x 0.5 and the room had no real perimeter at all.
    ///
    /// Each wall sits entirely OUTSIDE the room: its inner face is exactly the room edge, so the walls
    /// back up the play-area AABB instead of eating into the floor. The north and south walls run
    /// <paramref name="thickness"/> past each side so the four corners are sealed.
    /// </summary>
    public static class ShopInteriorWallLayoutRules
    {
        public const float DefaultWallThickness = 0.5f;
        public const float MinHalfExtent = 0.5f;

        public const string NorthWallName = "Wall_North";
        public const string SouthWallName = "Wall_South";
        public const string EastWallName = "Wall_East";
        public const string WestWallName = "Wall_West";

        public static Vector2 ClampHalfExtents(Vector2 halfExtents)
        {
            return new Vector2(
                Mathf.Max(MinHalfExtent, halfExtents.x),
                Mathf.Max(MinHalfExtent, halfExtents.y));
        }

        /// <summary>Room interior in the root's local frame — the same box the play area resolves to.</summary>
        public static Bounds BuildRoomBounds(Vector2 halfExtents)
        {
            Vector2 h = ClampHalfExtents(halfExtents);
            return new Bounds(Vector3.zero, new Vector3(h.x * 2f, h.y * 2f, 0.1f));
        }

        public static ShopInteriorWallRect[] BuildWalls(Vector2 halfExtents, float thickness)
        {
            Vector2 h = ClampHalfExtents(halfExtents);
            float t = Mathf.Max(0.05f, thickness);
            float roomW = h.x * 2f;
            float roomH = h.y * 2f;
            float spanW = roomW + t * 2f; // runs past both sides so the corners are covered
            float half = t * 0.5f;

            return new[]
            {
                new ShopInteriorWallRect(NorthWallName, new Vector2(0f, h.y + half), new Vector2(spanW, t)),
                new ShopInteriorWallRect(SouthWallName, new Vector2(0f, -h.y - half), new Vector2(spanW, t)),
                new ShopInteriorWallRect(EastWallName, new Vector2(h.x + half, 0f), new Vector2(t, roomH)),
                new ShopInteriorWallRect(WestWallName, new Vector2(-h.x - half, 0f), new Vector2(t, roomH))
            };
        }

        /// <summary>True when no wall eats into the room the player walks in.</summary>
        public static bool WallsStayOutsideRoom(Vector2 halfExtents, float thickness)
        {
            Vector2 h = ClampHalfExtents(halfExtents);
            ShopInteriorWallRect[] walls = BuildWalls(halfExtents, thickness);
            for (int i = 0; i < walls.Length; i++)
            {
                Bounds w = walls[i].ToBounds();
                bool clearOnY = w.min.y >= h.y - 1e-4f || w.max.y <= -h.y + 1e-4f;
                bool clearOnX = w.min.x >= h.x - 1e-4f || w.max.x <= -h.x + 1e-4f;
                if (!clearOnY && !clearOnX)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Walks the whole perimeter just outside the room edge and requires a wall to cover every sample,
        /// corners included — a leak on any side or corner fails.
        /// </summary>
        public static bool PerimeterIsSealed(Vector2 halfExtents, float thickness, int samplesPerSide = 24)
        {
            Vector2 h = ClampHalfExtents(halfExtents);
            float t = Mathf.Max(0.05f, thickness);
            float probe = t * 0.5f; // mid-thickness, so a sample sits inside a correctly sized wall
            ShopInteriorWallRect[] walls = BuildWalls(halfExtents, thickness);
            int steps = Mathf.Max(2, samplesPerSide);

            for (int i = 0; i <= steps; i++)
            {
                float tx = Mathf.Lerp(-h.x, h.x, i / (float)steps);
                float ty = Mathf.Lerp(-h.y, h.y, i / (float)steps);

                if (!IsCovered(walls, new Vector2(tx, h.y + probe))
                    || !IsCovered(walls, new Vector2(tx, -h.y - probe))
                    || !IsCovered(walls, new Vector2(h.x + probe, ty))
                    || !IsCovered(walls, new Vector2(-h.x - probe, ty)))
                {
                    return false;
                }
            }

            // Corners
            return IsCovered(walls, new Vector2(h.x + probe, h.y + probe))
                && IsCovered(walls, new Vector2(-h.x - probe, h.y + probe))
                && IsCovered(walls, new Vector2(h.x + probe, -h.y - probe))
                && IsCovered(walls, new Vector2(-h.x - probe, -h.y - probe));
        }

        /// <summary>
        /// The exit prompt must still be reachable: the area the player can actually stand in — the room
        /// inset by its body radius — has to overlap the exit trigger, or the walls have sealed them in.
        /// </summary>
        public static bool ExitStaysReachable(Vector2 halfExtents, float bodyRadius, Bounds exitTrigger)
        {
            Vector2 h = ClampHalfExtents(halfExtents);
            float r = Mathf.Max(0f, bodyRadius);
            float ix = h.x - r;
            float iy = h.y - r;
            if (ix <= 0f || iy <= 0f)
            {
                return false;
            }

            return exitTrigger.min.x <= ix
                && exitTrigger.max.x >= -ix
                && exitTrigger.min.y <= iy
                && exitTrigger.max.y >= -iy;
        }

        private static bool IsCovered(ShopInteriorWallRect[] walls, Vector2 point)
        {
            for (int i = 0; i < walls.Length; i++)
            {
                if (walls[i].ContainsPoint(point))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
