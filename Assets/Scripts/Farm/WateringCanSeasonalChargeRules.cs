using FantasyMerchant.Environment;

namespace FantasyMerchant.Farm
{
    /// <summary>B-1b: charge cost for equipped watering can (WC02 summer skips Scorching double).</summary>
    public static class WateringCanSeasonalChargeRules
    {
        public static int ResolveChargeCost(SeasonType season, WeatherType weather, string equippedToolId)
        {
            int cost = SeasonalWateringRules.WateringCanChargeCost(weather);
            if (cost <= 1)
            {
                return cost;
            }

            if (WateringCanToolRules.IsRareWateringCanItemId(equippedToolId)
                && season == SeasonType.Summer)
            {
                return 1;
            }

            return cost;
        }
    }
}
