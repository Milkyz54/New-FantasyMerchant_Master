namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Holds back floors that wait for PLAN_A. Floors 9–10 (Phantom Hall, Abyss) were, until the owner opened them on 2026-12-23; none are left.</summary>
    public static class DungeonPlanAScope
    {
        public const int PlanAFloorStart = DungeonFloorAscendRules.MaxFloor + 1;

        public static bool IsCompileTimePlanAActive
        {
            get
            {
#if PLAN_A
                return true;
#else
                return false;
#endif
            }
        }

        public static bool IsFloorLayoutEnabled(int floor, bool planAOnly)
        {
            if (!planAOnly || floor < PlanAFloorStart)
            {
                return true;
            }

            return IsCompileTimePlanAActive;
        }
    }
}
