namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg5 CANCELLED — no bonus gold on floor clear; monster drops + daily summary only.</summary>
    public static class DungeonFloorClearRewardPolicy
    {
        public const bool GrantsGoldOnFloorClear = false;

        public static bool ShouldRecordFloorClearIncome(int _)
        {
            return GrantsGoldOnFloorClear;
        }
    }
}
