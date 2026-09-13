using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Resolves authoritative <see cref="DayNightSystem"/> for farm growth ticks.</summary>
    public static class FarmDayNightGrowthAuthority
    {
        public static DayNightSystem ResolveDayNightSystem()
        {
            return SeasonWeatherHudDayNightAuthority.ResolveDayNightSystem();
        }

        public static float GetFarmingScale(DayNightSystem dayNight = null)
        {
            dayNight ??= ResolveDayNightSystem();
            return dayNight != null ? dayNight.GetMultiplier(DayNightMultiplierType.Farming) : 1f;
        }
    }
}
