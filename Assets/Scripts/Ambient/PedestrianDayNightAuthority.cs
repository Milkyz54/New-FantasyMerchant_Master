using FantasyMerchant.Environment;
using FantasyMerchant.UI;

namespace FantasyMerchant.Ambient
{
    /// <summary>Resolves day/night pedestrian density from <see cref="DayNightSystem"/>.</summary>
    public static class PedestrianDayNightAuthority
    {
        public static DayNightSystem ResolveDayNightSystem()
        {
            return SeasonWeatherHudDayNightAuthority.ResolveDayNightSystem();
        }

        public static float GetPedestrianScale(DayNightSystem dayNight = null)
        {
            dayNight ??= ResolveDayNightSystem();
            return dayNight != null
                ? dayNight.GetMultiplier(DayNightMultiplierType.Pedestrian)
                : 1f;
        }
    }
}
