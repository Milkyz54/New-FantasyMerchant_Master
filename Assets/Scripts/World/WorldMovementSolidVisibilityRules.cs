using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC coverage — a solid may only exist where the player can see something to bump into. The obstacle
    /// whitelist is name-based, so it also catches interact points that are drawn as placeholder dots:
    /// <c>Well</c> builds its sprite from <c>Texture2D.whiteTexture</c> (4x4 px @64 ppu = 0.06 world) yet
    /// carries a 1.2 interact trigger, and the size floor then hands it a 0.35 solid — an invisible wall
    /// almost six times the dot, standing between the hero and the [E] they came for (refill the watering
    /// can, dump items). Anything that small is a marker, not an obstacle, so it keeps no solid at all.
    /// Give the object real art and it starts blocking again on its own.
    /// </summary>
    public static class WorldMovementSolidVisibilityRules
    {
        /// <summary>
        /// The hero's own body is 0.5 across. Blocking on anything smaller than half of that reads to the
        /// player as walking into nothing.
        /// </summary>
        public const float MinVisibleWorldSize = 0.25f;

        /// <summary>
        /// <paramref name="visibleWorldSize"/> is the rendered sprite size (<c>SpriteRenderer.bounds</c>),
        /// which already includes the transform scale — that is what the player actually sees.
        /// </summary>
        public static bool IsBigEnoughToBlock(Vector2 visibleWorldSize)
        {
            return Mathf.Abs(visibleWorldSize.x) >= MinVisibleWorldSize
                && Mathf.Abs(visibleWorldSize.y) >= MinVisibleWorldSize;
        }

        /// <summary>Objects with no sprite at all (pure logic anchors) keep the old behaviour.</summary>
        public static bool ShouldSkipSolid(bool hasRenderedSprite, Vector2 visibleWorldSize)
        {
            return hasRenderedSprite && !IsBigEnoughToBlock(visibleWorldSize);
        }
    }
}
