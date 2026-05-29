namespace FantasyMerchant.Utilities
{
    public static class UtilityNightMarketPowerRules
    {
        public static bool CanOpenNightMarket()
        {
            UtilitiesManager manager = UtilitiesManager.Instance;
            if (manager == null || manager.Electricity == null)
            {
                // No utility runtime (DayNight unit tests) — schedule-only gate unchanged.
                return true;
            }

            return manager.Electricity.Tier >= 1;
        }
    }
}
