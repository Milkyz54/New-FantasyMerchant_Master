using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — segment cast so fast moves do not tunnel past thin walls.</summary>
    public static class WorldMovementBlockingCastRules
    {
        public static bool SegmentHitsBlockingTerrain(
            Vector2 from,
            Vector2 to,
            float radius,
            Collider2D ignoreCollider)
        {
            return WorldMovementTagBlockingRules.SegmentHitsSolid(from, to, radius, ignoreCollider);
        }
    }
}
