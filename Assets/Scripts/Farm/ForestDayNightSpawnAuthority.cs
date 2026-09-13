using FantasyMerchant.Environment;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Resolves <see cref="DayNightSystem"/> for forest spawn scaling.</summary>
    public static class ForestDayNightSpawnAuthority
    {
        public static DayNightSystem ResolveDayNightSystem()
        {
            return SeasonWeatherHudDayNightAuthority.ResolveDayNightSystem();
        }

        public static float GetForestSpawnScale(DayNightSystem dayNight = null)
        {
            dayNight ??= ResolveDayNightSystem();
            return dayNight != null
                ? dayNight.GetMultiplier(DayNightMultiplierType.ForestSpawn)
                : 1f;
        }
    }
}
