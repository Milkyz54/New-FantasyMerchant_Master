using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC coverage — open water outside the Forest layout was walk-through. §NC-D stops the hero with a
    /// rect test (<see cref="LakeBridgeWalkableRules"/>), but that test only answers in the Forest/Lake
    /// scenes and only for a "WaterZone" parented under ForestRoot. Main owns its own root-level WaterZone
    /// (baked by the scene setup tool at 0,1.5) which no rect rule and no collider ever covered, so the
    /// hero walked straight over it. Water the rect rules do not reach gets a real solid instead.
    /// </summary>
    public static class WorldMovementSceneWaterObstacleRules
    {
        /// <summary>Name the scene setup tools give water placeholders.</summary>
        public const string WaterObjectName = "WaterZone";

        /// <summary>Transform the §NC-D rect rules resolve their water against.</summary>
        public const string RectRuleRootName = "ForestRoot";

        /// <summary>Matches the building ratio (<see cref="WorldMovementObstacleColliderSizeRules"/>):
        /// the solid hugs the sprite the player actually sees.</summary>
        public const float SolidFitRatio = 0.9f;

        public const float MinSolidLocalSize = 0.35f;

        /// <summary>
        /// Water already handled by the rect rules must stay collider-free: those scenes park the Kappa on
        /// top of the water, and a physical solid there would pin the NPC in place while the rect test
        /// already stops the hero. Blocking twice would only add the regression risk.
        /// </summary>
        public static bool ShouldAddWaterSolid(string objectName, bool coveredByRectRules)
        {
            if (string.IsNullOrEmpty(objectName) || coveredByRectRules)
            {
                return false;
            }

            return string.Equals(objectName, WaterObjectName, System.StringComparison.Ordinal);
        }

        public static Vector2 ResolveSolidLocalSize(Vector2 spriteLocalSize)
        {
            return new Vector2(
                Mathf.Max(Mathf.Abs(spriteLocalSize.x) * SolidFitRatio, MinSolidLocalSize),
                Mathf.Max(Mathf.Abs(spriteLocalSize.y) * SolidFitRatio, MinSolidLocalSize));
        }
    }
}
