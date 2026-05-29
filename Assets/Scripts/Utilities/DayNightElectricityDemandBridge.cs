using FantasyMerchant.Environment;

namespace FantasyMerchant.Utilities
{
    /// <summary>Feeds electricity night demand into day/night queries without editing <see cref="DayNightSystem"/>.</summary>
    public static class DayNightElectricityDemandBridge
    {
        public static float ApplyToCityPassiveMultiplier(DayNightSystem dayNight, float baseMultiplier)
        {
            if (dayNight == null || !dayNight.IsNight)
            {
                return baseMultiplier;
            }

            UtilitiesManager manager = UtilitiesManager.Instance;
            if (manager?.Electricity == null)
            {
                return baseMultiplier;
            }

            float demand = manager.Electricity.GetNightElectricityDemandMultiplier(true);
            return baseMultiplier * demand;
        }
    }
}
