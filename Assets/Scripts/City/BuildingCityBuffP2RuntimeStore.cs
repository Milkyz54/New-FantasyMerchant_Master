namespace FantasyMerchant.City
{
    /// <summary>Cached P2 buff totals for cross-system bridges (tourism / speed / cooldown).</summary>
    public static class BuildingCityBuffP2RuntimeStore
    {
        public static int HappinessFlat { get; private set; }
        public static int AtkPercent { get; private set; }
        public static int DefPercent { get; private set; }
        public static int CritPercent { get; private set; }
        public static int StaminaPercent { get; private set; }
        public static int AllStatsPercent { get; private set; }
        public static int TourismPercent { get; private set; }
        public static int SpeedPercent { get; private set; }
        public static int CooldownReducePercent { get; private set; }

        public static void Set(in BuildingCityBuffTotals totals)
        {
            HappinessFlat = totals.HappinessFlat;
            AtkPercent = totals.AtkPercent;
            DefPercent = totals.DefPercent;
            CritPercent = totals.CritPercent;
            StaminaPercent = totals.StaminaPercent;
            AllStatsPercent = totals.AllStatsPercent;
            TourismPercent = totals.TourismPercent;
            SpeedPercent = totals.SpeedPercent;
            CooldownReducePercent = totals.CooldownReducePercent;
        }

        public static void ClearForTests()
        {
            HappinessFlat = 0;
            AtkPercent = 0;
            DefPercent = 0;
            CritPercent = 0;
            StaminaPercent = 0;
            AllStatsPercent = 0;
            TourismPercent = 0;
            SpeedPercent = 0;
            CooldownReducePercent = 0;
        }
    }
}
