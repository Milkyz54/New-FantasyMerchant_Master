using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC coverage — shop fronts on the commerce lane. A shop is represented only by its door: a sprite
    /// drawn at 0.14 x 0.11 world (Texture2D.whiteTexture pinned to 64 ppu) wrapped in a large invisible
    /// interact trigger. There is no building body anywhere, so the hero walks straight over every shop.
    ///
    /// The solid sits exactly on the door and matches what the door draws, so the shop the player sees is
    /// the shop they bump into — one object to read, not a wall standing behind a separate doorway. It
    /// still cannot live on the door GameObject itself: the warp rules treat that whole hierarchy as
    /// walkable and delete any MovementBlockCollider found on it every tag pass. The door's interact
    /// trigger is far larger than its sprite, so a hero stopped by the solid is still well inside the
    /// trigger and [E] keeps working.
    /// </summary>
    public static class ShopFrontBuildingRules
    {
        /// <summary>Prefix for the generated collision body, one per shop door.</summary>
        public const string ShopFrontNamePrefix = "ShopFront_";

        /// <summary>Slightly inside the door art so the hero stops flush with what they can see.</summary>
        public const float SolidFitRatio = 0.9f;

        /// <summary>The solid stands where the door is drawn — the blue shop front is the obstacle.</summary>
        public static Vector3 ResolveShopFrontPosition(Vector3 doorWorldPosition)
        {
            return new Vector3(doorWorldPosition.x, doorWorldPosition.y, 0f);
        }

        /// <summary>Collision matches the rendered door, so this can never become an invisible wall.</summary>
        public static Vector2 ResolveSolidWorldSize(Vector2 doorVisibleWorldSize)
        {
            return new Vector2(
                Mathf.Abs(doorVisibleWorldSize.x) * SolidFitRatio,
                Mathf.Abs(doorVisibleWorldSize.y) * SolidFitRatio);
        }

        public static string ResolveShopFrontName(string doorName)
        {
            return string.IsNullOrEmpty(doorName) ? string.Empty : ShopFrontNamePrefix + doorName;
        }

        /// <summary>
        /// Guard for the sizes above: the hero stopped by the solid must still be inside the door's
        /// interact trigger, or [E] would never register — the regression Fix 6 was built to prevent.
        /// The hero's own body counts, because the trigger fires on their collider, not their centre.
        /// </summary>
        public static bool KeepsDoorReachable(
            Vector2 doorTriggerWorldSize,
            Vector2 solidWorldSize,
            float heroBodyRadius)
        {
            float stoppedAtX = (solidWorldSize.x * 0.5f) + heroBodyRadius;
            float stoppedAtY = (solidWorldSize.y * 0.5f) + heroBodyRadius;
            float triggerReachX = (doorTriggerWorldSize.x * 0.5f) + heroBodyRadius;
            float triggerReachY = (doorTriggerWorldSize.y * 0.5f) + heroBodyRadius;

            return stoppedAtX < triggerReachX && stoppedAtY < triggerReachY;
        }
    }
}
