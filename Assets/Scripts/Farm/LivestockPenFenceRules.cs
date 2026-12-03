using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// V9 C06-PEN-1 — where the solid fence pieces go around a placed AF001 pen.
    ///
    /// The pen used to be walk-through entirely: its only collider is the full-sprite trigger that
    /// offers [E] Enter pen, and WorldMovementObstacleColliderRules deliberately skips anything
    /// carrying LivestockPenWorldSlotsController. That was not an oversight - the animal proxies sit
    /// in the middle of the pen and petting or feeding them needs the player physically on top of
    /// them, so sealing the pen would kill both.
    ///
    /// So: fence the border, leave a doorway. The player walks in through one opening, the pen reads
    /// as a pen, and everything inside stays reachable. The doorway sits on the bottom edge because
    /// that is already where LivestockBarnEntrancePortalBridge puts the enter portal.
    ///
    /// Pure geometry in local space - no Unity objects - so the layout can be tested.
    /// </summary>
    public static class LivestockPenFenceRules
    {
        /// <summary>How thick a fence rail is, in the pen's local units.</summary>
        public const float RailThickness = 0.25f;

        /// <summary>
        /// Mirrors the enter portal's width formula in LivestockBarnEntrancePortalBridge, so the
        /// gap and the portal always line up. A test holds the two together.
        /// </summary>
        public static float DoorwayWidth(float penLocalWidth)
        {
            return Mathf.Clamp(Mathf.Abs(penLocalWidth) * 0.55f, 1.1f, 2.2f);
        }

        /// <summary>One solid rail: local centre and local size.</summary>
        public readonly struct Rail
        {
            public readonly Vector2 Center;
            public readonly Vector2 Size;

            public Rail(Vector2 center, Vector2 size)
            {
                Center = center;
                Size = size;
            }
        }

        /// <summary>
        /// The rails for a pen whose trigger box is <paramref name="size"/> centred on
        /// <paramref name="offset"/>. Returns an empty array for a degenerate pen rather than
        /// building nonsense colliders.
        /// </summary>
        public static Rail[] BuildRails(Vector2 offset, Vector2 size)
        {
            float w = Mathf.Abs(size.x);
            float h = Mathf.Abs(size.y);
            if (w <= RailThickness || h <= RailThickness)
            {
                return new Rail[0];
            }

            float t = RailThickness;
            float halfW = w * 0.5f;
            float halfH = h * 0.5f;
            float door = DoorwayWidth(w);

            var top = new Rail(new Vector2(offset.x, offset.y + halfH), new Vector2(w, t));
            var left = new Rail(new Vector2(offset.x - halfW, offset.y), new Vector2(t, h));
            var right = new Rail(new Vector2(offset.x + halfW, offset.y), new Vector2(t, h));

            // A doorway at least as wide as the bottom edge would leave nothing to build.
            if (door >= w)
            {
                return new[] { top, left, right };
            }

            float stubWidth = (w - door) * 0.5f;
            float stubOffset = (w + door) * 0.25f;
            var bottomLeft = new Rail(
                new Vector2(offset.x - stubOffset, offset.y - halfH), new Vector2(stubWidth, t));
            var bottomRight = new Rail(
                new Vector2(offset.x + stubOffset, offset.y - halfH), new Vector2(stubWidth, t));

            return new[] { top, left, right, bottomLeft, bottomRight };
        }
    }
}
