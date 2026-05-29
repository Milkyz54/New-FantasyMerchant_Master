namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Floors 9–10 (Phantom Hall, Abyss) — gated unless PLAN_A is defined at compile time.</summary>
    public static class DungeonPlanAScope
    {
        public const int PlanAFloorStart = 9;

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
