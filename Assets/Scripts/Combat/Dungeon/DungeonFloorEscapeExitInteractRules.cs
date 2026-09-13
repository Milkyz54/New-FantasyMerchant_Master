namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — down path (^): floor 1 exits dungeon; floors 2+ use descend warp.</summary>
    public static class DungeonFloorEscapeExitInteractRules
    {
        public const string Floor1ExitPrompt = "Press E — exit dungeon";

        public static bool CanExitDungeonViaDownPath(int floor)
        {
            return floor == DungeonFloorAscendRules.MinFloor;
        }
    }
}
