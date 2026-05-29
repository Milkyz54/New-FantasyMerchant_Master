using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Hero stand positions aligned with layout warps (^ escape / v stair-down).</summary>
    public static class DungeonFloorLayoutWarpPlayerPlacementRules
    {
        public const float StandOffsetFromWarp = 2.5f;

        /// <summary>After ascending to <paramref name="floor"/> — stand in front of ▲ escape (blue descend warp).</summary>
        public static Vector3 GetStandAfterAscendingToFloor(int floor)
        {
            return GetStandInFrontOfLayoutWarp(floor, DungeonFloorLayoutCell.EscapeExit);
        }

        /// <summary>After descending to <paramref name="floor"/> — stand in front of ▼ stair-down (brown ascend warp).</summary>
        public static Vector3 GetStandAfterDescendingToFloor(int floor)
        {
            return GetStandInFrontOfLayoutWarp(floor, DungeonFloorLayoutCell.StairDown);
        }

        public static Vector3 GetStandInFrontOfLayoutWarp(int floor, DungeonFloorLayoutCell warpCell)
        {
            return DungeonFloorLayoutWalkableRules.FindClearestStandNearWarp(floor, warpCell);
        }

        public static Vector3 GetLayoutWarpWorld(int floor, DungeonFloorLayoutCell warpCell)
        {
            Vector3 fallback = warpCell switch
            {
                DungeonFloorLayoutCell.EscapeExit => DungeonFloorWarpPlacementRules.GetDescendWorldPosition(floor),
                DungeonFloorLayoutCell.StairDown => DungeonFloorWarpPlacementRules.GetAscendWorldPosition(floor),
                _ => DungeonArenaLayoutRules.ArenaCenter,
            };

            return DungeonFloorAsciiLayoutRules.GetFirstCellWorld(floor, warpCell, fallback);
        }

    }
}
