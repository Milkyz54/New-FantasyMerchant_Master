namespace FantasyMerchant.City
{
    /// <summary>§P5-C — AM007 theatre open hours 18:00–23:00 (Design §AM007 FIX-5).</summary>
    public static class Am007NightIncomeWindowRules
    {
        public const int NightStartHour = 18;
        public const int NightEndHour = 23;
        public const string BuildingId = "AM007";
        public const float NightIncomeMultiplier = 1.5f;

        public static bool IsNightTheatreHour(int hour)
        {
            return hour >= NightStartHour && hour <= NightEndHour;
        }
    }
}
