using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — ascend/descend warp markers at opposite arena corners.</summary>
    public static class DungeonFloorWarpLayoutRules
    {
        public const string WarpRootName = "DungeonFloorWarps";
        public const string AscendWarpObjectName = "DungeonAscendWarp";
        public const string DescendWarpObjectName = "DungeonDescendWarp";

        public static readonly Vector2 WarpTriggerSize = new Vector2(1.5f, 1.8f);
        public static readonly Vector3 WarpVisualScale = new Vector3(1.2f, 1.6f, 1f);
        public static readonly Color AscendWarpColor = new Color32(0x8B, 0x5A, 0x2B, 0xFF);
        public static readonly Color DescendWarpColor = new Color32(0x3A, 0x5A, 0x8B, 0xFF);

        public static Vector3 GetAscendWorldPosition(int floor)
        {
            return DungeonFloorWarpPlacementRules.GetAscendWorldPosition(floor);
        }

        public static Vector3 GetDescendWorldPosition(int floor)
        {
            return DungeonFloorWarpPlacementRules.GetDescendWorldPosition(floor);
        }

        public static string GetAscendPrompt(int currentFloor)
        {
            if (DungeonFloorAscendRules.CanExitViaStairsOnMaxFloor(currentFloor))
            {
                return "Press E — exit dungeon";
            }

            int next = DungeonFloorAscendRules.GetNextFloor(currentFloor);
            return $"Press E — stairs up to Floor {next}";
        }

        public static string GetDescendPrompt(int currentFloor)
        {
            if (!DungeonFloorAscendRules.CanDescendViaStairs(currentFloor))
            {
                return string.Empty;
            }

            int prev = DungeonFloorAscendRules.GetPreviousFloor(currentFloor);
            return $"Press E — stairs down to Floor {prev}";
        }
    }
}
