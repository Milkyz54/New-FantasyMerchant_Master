using FantasyMerchant.Environment;

namespace FantasyMerchant.Farm
{
    /// <summary>Applies §4.3 Scorching 2× watering-can charge without changing <see cref="WateringCanChargeRuntime"/> core API.</summary>
    public static class WateringCanSeasonalConsume
    {
        public static bool TryConsumeForWeather(WeatherType weather, out int remainingCharge)
        {
            int cost = SeasonalWateringRules.WateringCanChargeCost(weather);
            for (int i = 0; i < cost; i++)
            {
                if (!WateringCanChargeRuntime.TryConsumeOne(out remainingCharge))
                {
                    return false;
                }
            }

            remainingCharge = WateringCanChargeRuntime.CurrentCharge;
            return true;
        }
    }
}
