using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC-TAG STEP 2 — solid collider sizes that hug the obstacle sprite.
    /// The first NC pass capped every building collider at 0.6 local units, so a 1×1 sprite scaled 1.5
    /// blocked only a 0.9-world core while the visual footprint was 1.5 — the hero walked through most
    /// of every building. Sizes here are in the collider's local space (the transform scale is applied
    /// on top, exactly like <c>SpriteRenderer</c> bounds).
    /// </summary>
    public static class WorldMovementObstacleColliderSizeRules
    {
        /// <summary>Slightly inside the sprite so the hero stops flush with the artwork.</summary>
        public const float SpriteFitRatio = 0.9f;

        public const float MinSolidLocalSize = 0.35f;

        /// <summary>Legacy core size kept for walkable ground areas (see <see cref="KeepsWalkableCoreSize"/>).</summary>
        public const float WalkableCoreMaxLocalSize = 0.6f;

        /// <summary>Hero body radius plus a small margin — an interact trigger must still reach the hero
        /// after the bigger solid stops it outside the sprite.</summary>
        public const float InteractReachWorld = 0.65f;

        /// <summary>Never shrink an interact trigger below the size the first NC pass guaranteed.</summary>
        public const float LegacyMinInteractWorldSize = 2.0f;

        /// <summary>Farm ground must stay walkable (till / plant / water / harvest run on top of it),
        /// so those sprites keep the old small core instead of a sprite-hugging block.</summary>
        public static bool KeepsWalkableCoreSize(string objectName)
        {
            return !string.IsNullOrEmpty(objectName)
                && objectName.StartsWith("FarmZone", System.StringComparison.Ordinal);
        }

        public static Vector2 ResolveSolidLocalSize(string objectName, Vector2 spriteLocalSize)
        {
            float x = Mathf.Abs(spriteLocalSize.x) * SpriteFitRatio;
            float y = Mathf.Abs(spriteLocalSize.y) * SpriteFitRatio;

            if (KeepsWalkableCoreSize(objectName))
            {
                return new Vector2(
                    Mathf.Clamp(x, MinSolidLocalSize, WalkableCoreMaxLocalSize),
                    Mathf.Clamp(y, MinSolidLocalSize, WalkableCoreMaxLocalSize));
            }

            return new Vector2(
                Mathf.Max(x, MinSolidLocalSize),
                Mathf.Max(y, MinSolidLocalSize));
        }

        public static Vector2 ResolveMinInteractTriggerLocalSize(Vector2 solidLocalSize, Vector2 lossyScale)
        {
            float sx = Mathf.Max(Mathf.Abs(lossyScale.x), 0.01f);
            float sy = Mathf.Max(Mathf.Abs(lossyScale.y), 0.01f);
            float reachX = (InteractReachWorld * 2f) / sx;
            float reachY = (InteractReachWorld * 2f) / sy;

            return new Vector2(
                Mathf.Max(solidLocalSize.x + reachX, LegacyMinInteractWorldSize / sx),
                Mathf.Max(solidLocalSize.y + reachY, LegacyMinInteractWorldSize / sy));
        }
    }
}
