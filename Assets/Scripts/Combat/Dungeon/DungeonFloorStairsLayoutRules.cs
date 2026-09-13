using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — runtime stairs placement in Dungeon scene.</summary>
    public static class DungeonFloorStairsLayoutRules
    {
        public const string StairsRootName = "DungeonFloorStairs";
        public const string StairsObjectName = "DungeonAscendStairs";

        public static readonly Vector2 StairsTriggerSize = new Vector2(1.4f, 1.8f);
        public static readonly Vector3 StairsVisualScale = new Vector3(1.2f, 1.6f, 1f);
        public static readonly Color StairsColor = new Color32(0x8B, 0x5A, 0x2B, 0xFF);

        public static Vector3 GetStairsWorldPosition(int floor)
        {
            return DungeonFloorPathLayoutRules.GetStairsWorldPosition(floor);
        }

        public static string GetPrompt(int currentFloor)
        {
            if (DungeonFloorAscendRules.CanExitViaStairsOnMaxFloor(currentFloor))
            {
                return "Press E — exit dungeon";
            }

            int next = DungeonFloorAscendRules.GetNextFloor(currentFloor);
            return $"Press E — stairs to Floor {next}";
        }
    }
}
