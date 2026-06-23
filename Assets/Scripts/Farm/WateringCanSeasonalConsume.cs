using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Applies §4.3 Scorching 2× watering-can charge without changing <see cref="WateringCanChargeRuntime"/> core API.</summary>
    public static class WateringCanSeasonalConsume
    {
        public static bool TryConsumeForWeather(WeatherType weather, out int remainingCharge)
        {
            return TryConsumeCharge(SeasonalWateringRules.WateringCanChargeCost(weather), out remainingCharge);
        }

        public static bool TryConsumeForEquippedTool(
            SeasonType season,
            WeatherType weather,
            string equippedToolId,
            out int remainingCharge)
        {
            int cost = WateringCanSeasonalChargeRules.ResolveChargeCost(season, weather, equippedToolId);
            return TryConsumeCharge(cost, out remainingCharge);
        }

        private static bool TryConsumeCharge(int cost, out int remainingCharge)
        {
            int units = Mathf.Max(0, cost);
            for (int i = 0; i < units; i++)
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
