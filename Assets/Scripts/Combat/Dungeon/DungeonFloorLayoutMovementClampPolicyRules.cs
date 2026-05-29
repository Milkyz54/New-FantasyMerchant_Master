using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>When layout movement clamp may snap — grid walls/trees only; physics handles edges.</summary>
    public static class DungeonFloorLayoutMovementClampPolicyRules
    {
        /// <summary>Physics walls handle blocking; grid snap caused bounce on floors 4/6–10.</summary>
        public const bool EnableRuntimeGridSnap = false;

        public static bool ShouldSnapToWalkable(int floor, Vector2 world)
        {
            if (!EnableRuntimeGridSnap)
            {
                return false;
            }

            if (!DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out _))
            {
                return false;
            }

            return DungeonFloorLayoutWalkableToleranceRules.IsBlockingCellAtWorld(floor, world);
        }
    }
}
