using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>High-contrast dungeon tile colors so walls/obstacles read clearly.</summary>
    public static class DungeonFloorLayoutObstacleVisualRules
    {
        public static readonly Color32 FloorTileColor = new Color32(0x45, 0x3A, 0x32, 0xFF);
        public static readonly Color32 WallTileColor = new Color32(0x18, 0x18, 0x18, 0xFF);
        public static readonly Color32 WallOutlineColor = new Color32(0x66, 0x22, 0x22, 0xFF);
        public static readonly Color32 HazardTileColor = new Color32(0xCC, 0x22, 0x88, 0xDD);
        public static readonly Color32 TrapTileColor = new Color32(0xDD, 0x55, 0x22, 0xFF);
        public static readonly Color32 TreeTileColor = new Color32(0x1A, 0x66, 0x2A, 0xFF);

        public static int FloorSortOrder => 2;
        public static int HazardSortOrder => 3;
        public static int TrapSortOrder => 4;
        public static int WallSortOrder => 7;
        public static int TreeSortOrder => 8;
    }
}
