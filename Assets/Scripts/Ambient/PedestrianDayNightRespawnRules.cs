using FantasyMerchant.Environment;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac4 — when scaled pedestrian count changes, rebuild CityIndoor population.</summary>
    public static class PedestrianDayNightRespawnRules
    {
        public static int GetTargetPopulationCount()
        {
            int baseCount = PedestrianPopulationRules.BasePedestrianCount;
            if (!PedestrianGameTimeAuthority.TryGetTime(out int hour, out int minute))
            {
                return PedestrianDayNightMultiplier.ScalePedestrianCount(baseCount);
            }

            return PedestrianEveningDepartRules.ResolveTargetCount(baseCount, hour, minute);
        }

        public static bool ShouldRefreshPopulation(int previousTargetCount, int currentTargetCount)
        {
            return previousTargetCount != currentTargetCount;
        }
    }
}
