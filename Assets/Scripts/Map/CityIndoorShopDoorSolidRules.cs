using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// §NC — how big a shop door's solid is on CityIndoor.
    ///
    /// A shop door carries <c>ShopInteriorDoor</c>, which <c>WorldMovementWarpWalkableRules</c> counts
    /// as warp-walkable, so every generic solid path skips it on purpose — zone warps have to stay
    /// walkable. A shop front is different: the owner's requirement is that the player bumps into the
    /// blue shop marker and enters with [E] rather than walking over it.
    ///
    /// So the solid is sized to the door's drawn sprite and kept strictly inside the door's much larger
    /// interact trigger. The player walks up, stops against what they can see, and is still standing
    /// inside the trigger, so the prompt fires.
    /// </summary>
    public static class CityIndoorShopDoorSolidRules
    {
        /// <summary>Clearance kept between the solid and the trigger edge, per side, in local units.</summary>
        public const float TriggerClearance = 0.25f;
        public const float MinSolidLocalSize = 0.3f;

        public static Vector2 ResolveSolidLocalSize(Vector2 spriteLocalSize, Vector2 triggerLocalSize)
        {
            float maxX = triggerLocalSize.x - TriggerClearance * 2f;
            float maxY = triggerLocalSize.y - TriggerClearance * 2f;

            return new Vector2(
                Mathf.Max(MinSolidLocalSize, Mathf.Min(spriteLocalSize.x, maxX)),
                Mathf.Max(MinSolidLocalSize, Mathf.Min(spriteLocalSize.y, maxY)));
        }

        /// <summary>
        /// The player must be able to stand against the solid and still overlap the trigger, or
        /// bumping into the door would cost the [E] prompt instead of opening the shop.
        /// </summary>
        public static bool PromptStaysReachable(
            Vector2 spriteLocalSize,
            Vector2 triggerLocalSize,
            float bodyLocalRadius)
        {
            Vector2 solid = ResolveSolidLocalSize(spriteLocalSize, triggerLocalSize);
            float r = Mathf.Max(0f, bodyLocalRadius);

            return solid.x * 0.5f + r < triggerLocalSize.x * 0.5f
                && solid.y * 0.5f + r < triggerLocalSize.y * 0.5f;
        }
    }
}
