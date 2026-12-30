using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// §NC — which house interior objects stop the player, and how big their solid is.
    ///
    /// Bed, wardrobe and placed decorations are built with a trigger collider only: that trigger is
    /// what raises their [E] prompt, so the player walked straight through the furniture. The fix is
    /// the project's usual shape — leave the trigger alone and add a separate non-trigger
    /// MovementBlockCollider child.
    ///
    /// The solid is inset from the trigger so the two cannot cancel each other out. If the solid
    /// matched the trigger exactly, the player would be stopped at the trigger's edge and might never
    /// overlap it, which would cost the [E] prompt. Insetting lets the player press a little way in,
    /// get the prompt, and still not walk through.
    /// </summary>
    public static class HouseInteriorFurnitureSolidRules
    {
        /// <summary>Per side, in the object's local frame.</summary>
        public const float SolidInset = 0.25f;
        public const float MinSolidLocalSize = 0.3f;

        public const string InteriorRootName = "HouseInterior_Runtime";
        public const string BedName = "Bed";
        public const string WardrobeName = "HomeWardrobe";
        public const string PlacedPrefix = "Placed_";

        /// <summary>The exit and the spawn point must stay walkable or the player is trapped.</summary>
        public const string ExitName = "HouseExit";
        public const string PlayerSpawnName = "PlayerSpawn";

        public static bool ShouldBlock(string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
            {
                return false;
            }

            if (string.Equals(objectName, ExitName, System.StringComparison.Ordinal)
                || string.Equals(objectName, PlayerSpawnName, System.StringComparison.Ordinal))
            {
                return false;
            }

            if (objectName.StartsWith(PlacedPrefix, System.StringComparison.Ordinal))
            {
                // Floors, rugs, wallpaper, windows and ceiling lamps are walked over or under.
                string itemId = objectName.Substring(PlacedPrefix.Length);
                return !HouseFurnitureSizes.IsSurface(itemId) && !HouseFurnitureSizes.IsRug(itemId) && !HouseFurnitureSizes.Hangs(itemId);
            }

            return string.Equals(objectName, BedName, System.StringComparison.Ordinal)
                || string.Equals(objectName, WardrobeName, System.StringComparison.Ordinal);
        }

        public static Vector2 ResolveSolidLocalSize(Vector2 triggerLocalSize)
        {
            return new Vector2(
                Mathf.Max(MinSolidLocalSize, triggerLocalSize.x - SolidInset * 2f),
                Mathf.Max(MinSolidLocalSize, triggerLocalSize.y - SolidInset * 2f));
        }

        /// <summary>The solid must stay strictly inside the trigger, or the [E] prompt can be lost.</summary>
        public static bool SolidStaysInsideTrigger(Vector2 triggerLocalSize)
        {
            Vector2 solid = ResolveSolidLocalSize(triggerLocalSize);
            return solid.x <= triggerLocalSize.x && solid.y <= triggerLocalSize.y;
        }
    }
}
