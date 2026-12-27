namespace FantasyMerchant.City
{
    /// <summary>Aggregated city amusement buff totals after caps (P2).</summary>
    public struct BuildingCityBuffTotals
    {
        public int HappinessFlat;
        public int AtkPercent;
        public int DefPercent;
        public int CritPercent;
        /// <summary>More room for stamina, in percent (AM005).</summary>
        public int StaminaPercent;
        public int AllStatsPercent;
        public int TourismPercent;
        public int SpeedPercent;
        public int CooldownReducePercent;
    }
}
