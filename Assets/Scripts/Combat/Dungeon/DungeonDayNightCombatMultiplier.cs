namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Combines dungeon day/night + Blood Moon modifiers for combat and loot.</summary>
    public static class DungeonDayNightCombatMultiplier
    {
        public static float GetCombinedAttackScale()
        {
            return DungeonDayNightCombatAuthority.GetDayNightDungeonScale()
                * DungeonDayNightCombatAuthority.GetNightEventStatScale();
        }

        public static float GetCombinedDropRateScale()
        {
            return DungeonDayNightCombatAuthority.GetNightEventDropScale();
        }
    }
}
