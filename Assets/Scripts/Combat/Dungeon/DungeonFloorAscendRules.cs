namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — in-dungeon stairs progression (no pre-entry floor picker).</summary>
    public static class DungeonFloorAscendRules
    {
        public const int MinFloor = 1;
        /// <summary>
        /// Dungeon depth. Raised from 10 to 20 once layouts existed for floors 11-20; floors without an
        /// ASCII grid build no walls at all, so this must never run ahead of
        /// <see cref="DungeonFloorAsciiLayoutRules"/>.
        /// </summary>
        public const int MaxFloor = 20;

        public static int GetNextFloor(int currentFloor)
        {
            int f = Clamp(currentFloor);
            return f >= MaxFloor ? MaxFloor : f + 1;
        }

        public static bool IsMaxFloor(int floor)
        {
            return Clamp(floor) >= MaxFloor;
        }

        /// <summary>After clearing all monsters: stay in dungeon on floors 1–9; exit only on floor 10.</summary>
        public static bool ShouldExitDungeonAfterClear(int floor)
        {
            return IsMaxFloor(floor);
        }

        /// <summary>Floors 1–9: always may use stairs (no full clear required).</summary>
        public static bool CanAscendViaStairs(int currentFloor)
        {
            return !IsMaxFloor(currentFloor);
        }

        public static bool CanExitViaStairsOnMaxFloor(int currentFloor)
        {
            return IsMaxFloor(currentFloor);
        }

        public static int GetPreviousFloor(int currentFloor)
        {
            int f = Clamp(currentFloor);
            return f <= MinFloor ? MinFloor : f - 1;
        }

        public static bool CanDescendViaStairs(int currentFloor)
        {
            return Clamp(currentFloor) > MinFloor;
        }

        private static int Clamp(int floor)
        {
            if (floor < MinFloor)
            {
                return MinFloor;
            }

            if (floor > MaxFloor)
            {
                return MaxFloor;
            }

            return floor;
        }
    }
}
