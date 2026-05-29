using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — where the hero stands after using brown (ascend) warp.</summary>
    public static class DungeonFloorAscendPlayerPlacementRules
    {
        public static Vector3 GetStandPositionAfterAscendingTo(int floor)
        {
            return DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterAscendingToFloor(floor);
        }
    }
}
