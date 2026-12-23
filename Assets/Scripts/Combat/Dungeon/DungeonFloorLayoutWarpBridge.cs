using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Moves §Dg2 warp objects onto layout escape / stair / exit cells when present.</summary>
    public static class DungeonFloorLayoutWarpBridge
    {
        public static void ApplyLayoutWarps(int floor)
        {
            Vector3 ascend = DungeonFloorAsciiLayoutRules.GetFirstCellWorld(
                floor,
                DungeonFloorLayoutCell.StairDown,
                // Floor 10 has no stairs: the way on is the exit itself.
                DungeonFloorAsciiLayoutRules.GetFirstCellWorld(
                    floor,
                    DungeonFloorLayoutCell.ExitPortal,
                    DungeonFloorWarpPlacementRules.GetAscendWorldPosition(floor)));
            Vector3 descend = DungeonFloorAsciiLayoutRules.GetFirstCellWorld(
                floor,
                DungeonFloorLayoutCell.EscapeExit,
                DungeonFloorWarpPlacementRules.GetDescendWorldPosition(floor));

            GameObject warpRoot = GameObject.Find(DungeonFloorWarpLayoutRules.WarpRootName);
            if (warpRoot == null)
            {
                return;
            }

            Transform ascendTf = warpRoot.transform.Find(DungeonFloorWarpLayoutRules.AscendWarpObjectName);
            if (ascendTf != null)
            {
                ascendTf.position = ascend;
            }

            Transform descendTf = warpRoot.transform.Find(DungeonFloorWarpLayoutRules.DescendWarpObjectName);
            if (descendTf != null && descendTf.gameObject.activeSelf)
            {
                descendTf.position = descend;
            }
        }
    }
}
