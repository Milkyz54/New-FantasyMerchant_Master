using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Applies <see cref="DayNightSystem"/> farming multiplier to environment growth (night = 0.6×).</summary>
    public static class FarmDayNightGrowthMultiplier
    {
        public static float Apply(float environmentGrowthMultiplier)
        {
            return Apply(environmentGrowthMultiplier, FarmDayNightGrowthAuthority.ResolveDayNightSystem());
        }

        public static float Apply(float environmentGrowthMultiplier, DayNightSystem dayNight)
        {
            if (dayNight == null)
            {
                return environmentGrowthMultiplier;
            }

            float scale = dayNight.GetMultiplier(DayNightMultiplierType.Farming);
            return environmentGrowthMultiplier * scale;
        }
    }
}
