namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Paint floor tiles under passable cells so movement aligns with visible walk space.</summary>
    public static class DungeonFloorLayoutPassableFloorPaintRules
    {
        public static bool ShouldPaintFloorUnder(DungeonFloorLayoutCell cell)
        {
            return cell == DungeonFloorLayoutCell.Floor ||
                   cell == DungeonFloorLayoutCell.Hazard ||
                   cell == DungeonFloorLayoutCell.Trap ||
                   cell == DungeonFloorLayoutCell.SpawnZone ||
                   cell == DungeonFloorLayoutCell.PlayerStart ||
                   cell == DungeonFloorLayoutCell.EscapeExit ||
                   cell == DungeonFloorLayoutCell.StairDown ||
                   cell == DungeonFloorLayoutCell.ExitPortal ||
                   cell == DungeonFloorLayoutCell.TreasureChest;
        }
    }
}
