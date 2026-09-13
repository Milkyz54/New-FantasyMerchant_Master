using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Floor 1 gray exit tile (matches locked PortalGate look).</summary>
    public static class DungeonFloorGrayExitPortalVisualRules
    {
        public static readonly Color32 LockedGrayColor = new Color32(0x44, 0x44, 0x44, 0xAA);
        public static readonly Vector2 PortalVisualSize = new Vector2(1.2f, 1.2f);
        public const int PortalSortOrder = 10;
    }
}
