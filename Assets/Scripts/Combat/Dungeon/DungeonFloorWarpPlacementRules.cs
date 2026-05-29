using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — per-floor warp corners (deterministic, non-repeating across floors).</summary>
    public static class DungeonFloorWarpPlacementRules
    {
        private static readonly int[] DescendSlotByFloor =
        {
            0, 2, 4, 6, 8, 10, 12, 14, 9, 11,
        };

        private static readonly int[] AscendSlotByFloor =
        {
            1, 3, 5, 7, 9, 11, 13, 15, 8, 10,
        };

        public static Vector3 GetAscendWorldPosition(int floor)
        {
            return SlotIndexToWorld(GetAscendSlotIndex(floor));
        }

        public static Vector3 GetDescendWorldPosition(int floor)
        {
            return SlotIndexToWorld(GetDescendSlotIndex(floor));
        }

        public static Vector3 GetEntryPlayerSpawnWorld(int floor)
        {
            return GetStandInFrontOfDescendWarp(floor);
        }

        public static Vector3 GetStandInFrontOfAscendWarp(int floor)
        {
            return GetStandPositionInFrontOfWarp(GetAscendWorldPosition(floor));
        }

        public static Vector3 GetStandInFrontOfDescendWarp(int floor)
        {
            return GetStandPositionInFrontOfWarp(GetDescendWorldPosition(floor));
        }

        public static Vector3 GetStandPositionInFrontOfWarp(Vector3 warpWorld)
        {
            Vector3 toCenter = DungeonArenaLayoutRules.ArenaCenter - warpWorld;
            if (toCenter.sqrMagnitude < 0.01f)
            {
                toCenter = Vector3.right;
            }

            return warpWorld + toCenter.normalized * 2.5f;
        }

        public static int GetAscendSlotIndex(int floor)
        {
            return AscendSlotByFloor[FloorToIndex(floor)];
        }

        public static int GetDescendSlotIndex(int floor)
        {
            return DescendSlotByFloor[FloorToIndex(floor)];
        }

        private static int FloorToIndex(int floor)
        {
            int f = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            return f - 1;
        }

        private static Vector3 SlotIndexToWorld(int slotIndex)
        {
            float inset = DungeonArenaOpenLayoutRules.WarpCornerInset;
            float hx = DungeonArenaLayoutRules.ArenaHalfExtents.x - inset;
            float hy = DungeonArenaLayoutRules.ArenaHalfExtents.y - inset;
            Vector3 local = slotIndex switch
            {
                0 => new Vector3(-hx, -hy, 0f),
                1 => new Vector3(hx, hy, 0f),
                2 => new Vector3(hx, -hy, 0f),
                3 => new Vector3(-hx, hy, 0f),
                4 => new Vector3(0f, -hy, 0f),
                5 => new Vector3(0f, hy, 0f),
                6 => new Vector3(hx, 0f, 0f),
                7 => new Vector3(-hx, 0f, 0f),
                8 => new Vector3(-hx, -hy, 0f) + new Vector3(1.2f, 0.8f, 0f),
                9 => new Vector3(hx, hy, 0f) + new Vector3(-1.2f, -0.8f, 0f),
                10 => new Vector3(0f, -hy, 0f) + new Vector3(1f, 0.6f, 0f),
                11 => new Vector3(0f, hy, 0f) + new Vector3(-1f, -0.6f, 0f),
                12 => new Vector3(-hx, 0f, 0f) + new Vector3(0.8f, 1f, 0f),
                13 => new Vector3(hx, 0f, 0f) + new Vector3(-0.8f, -1f, 0f),
                14 => new Vector3(hx, -hy, 0f) + new Vector3(-1f, 1f, 0f),
                15 => new Vector3(-hx, hy, 0f) + new Vector3(1f, -1f, 0f),
                _ => Vector3.zero,
            };
            return DungeonArenaLayoutRules.ArenaCenter + local;
        }

    }
}
