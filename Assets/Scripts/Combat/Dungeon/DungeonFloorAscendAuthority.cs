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

        /// <summary>
        /// The last monster of a floor fell. The player always leaves on their own (owner 2026-12-23): floor 10 used to load the
        /// forest at once and took the loot on the ground and the unopened chests with it.
        /// </summary>
        public static void CompleteFloorClear(int currentFloor)
        {
            StairsUnlocked = true;
            UIManager.Instance?.ShowPrompt(DungeonFloorAscendRules.IsMaxFloor(currentFloor)
                ? DungeonFloorExitPortalInteractRules.LastFloorClearedPrompt
                : DungeonFloorStairsLayoutRules.GetPrompt(currentFloor));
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
