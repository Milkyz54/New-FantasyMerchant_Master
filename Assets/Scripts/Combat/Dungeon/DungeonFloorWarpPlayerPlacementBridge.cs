using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2/Dg3 — after floor warp via E, place hero in front of the matching warp on the new floor.</summary>
    public static class DungeonFloorWarpPlayerPlacementBridge
    {
        public static void PlacePlayerInFrontOfAscendWarp(int floor)
        {
            TeleportPlayer(DungeonFloorLayoutWarpPlayerPlacementRules.GetStandInFrontOfLayoutWarp(
                floor,
                DungeonFloorLayoutCell.StairDown));
        }

        public static void PlacePlayerInFrontOfDescendWarp(int floor)
        {
            TeleportPlayer(DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterDescendingToFloor(floor));
        }

        public static void PlacePlayerAfterAscendingToFloor(int floor)
        {
            TeleportPlayer(DungeonFloorAscendPlayerPlacementRules.GetStandPositionAfterAscendingTo(floor));
        }

        private static void TeleportPlayer(Vector3 world)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            int floor = DungeonSystem.Instance != null
                ? DungeonSystem.Instance.CurrentFloor
                : DungeonFloorAscendRules.MinFloor;
            DungeonFloorLayoutPlayerSpawnSafetyBridge.ApplySafeTeleport(player, floor, world);
        }
    }
}
