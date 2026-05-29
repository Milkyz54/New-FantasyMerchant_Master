using UnityEngine;

namespace FantasyMerchant.World
{
    public static class WorldMovementTransformBoundsRules
    {
        public static Bounds BuildWorldBounds(Transform t)
        {
            Vector3 center = t.position;
            Vector3 size = t.lossyScale;
            return new Bounds(center, new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), 0.1f));
        }
    }
}
