using FantasyMerchant.UI;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — tracks floor clear → stairs unlock; coordinates ascend without rewriting DungeonSystem core.</summary>
    public static class DungeonFloorAscendAuthority
    {
        public static bool StairsUnlocked { get; private set; }

        public static void ResetForNewRun()
        {
            StairsUnlocked = false;
        }

        public static void PrepareDungeonEntry(DungeonSystem dungeon)
        {
            ResetForNewRun();
            if (dungeon != null)
            {
                dungeon.SetFloor(DungeonFloorAscendRules.MinFloor);
                DungeonItemPickupFloorChangeCleanupBridge.ClearPickupsOnFloorTransition();
            }
        }

        /// <summary>Returns true when floor clear is handled in-place (caller must not exit dungeon).</summary>
        public static bool TryCompleteFloorClear(int currentFloor)
        {
            if (DungeonFloorAscendRules.ShouldExitDungeonAfterClear(currentFloor))
            {
                StairsUnlocked = false;
                return false;
            }

            StairsUnlocked = true;
            UIManager.Instance?.ShowPrompt(DungeonFloorStairsLayoutRules.GetPrompt(currentFloor));
            return true;
        }

        public static bool TryAscendViaStairs(DungeonSystem dungeon)
        {
            if (dungeon == null)
            {
                return false;
            }

            int floor = dungeon.CurrentFloor;
            if (DungeonFloorAscendRules.CanExitViaStairsOnMaxFloor(floor))
            {
                dungeon.RequestExitFromDungeon();
                return true;
            }

            if (!DungeonFloorAscendRules.CanAscendViaStairs(floor))
            {
                return false;
            }

            int next = DungeonFloorAscendRules.GetNextFloor(floor);
            if (next <= floor)
            {
                return false;
            }

            dungeon.SetFloor(next);
            DungeonItemPickupFloorChangeCleanupBridge.ClearPickupsOnFloorTransition();
            dungeon.RefreshSpawnForCurrentFloor();
            DungeonFloorWarpPlayerPlacementBridge.PlacePlayerAfterAscendingToFloor(next);
            StairsUnlocked = false;
            return true;
        }

        public static bool TryDescendViaStairs(DungeonSystem dungeon)
        {
            if (dungeon == null || !DungeonFloorAscendRules.CanDescendViaStairs(dungeon.CurrentFloor))
            {
                return false;
            }

            int prev = DungeonFloorAscendRules.GetPreviousFloor(dungeon.CurrentFloor);
            if (prev >= dungeon.CurrentFloor)
            {
                return false;
            }

            dungeon.SetFloor(prev);
            DungeonItemPickupFloorChangeCleanupBridge.ClearPickupsOnFloorTransition();
            dungeon.RefreshSpawnForCurrentFloor();
            DungeonFloorWarpPlayerPlacementBridge.PlacePlayerInFrontOfDescendWarp(prev);
            StairsUnlocked = false;
            return true;
        }
    }
}
