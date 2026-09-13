namespace FantasyMerchant.Utilities
{
    /// <summary>§U4-17/18 — sum happiness from all four utility services (penalties stack as sum).</summary>
    public static class UtilityUbHappinessAggregateBridge
    {
        public static int GetFourServiceHappinessSum(UtilitiesManager manager)
        {
            if (manager == null)
            {
                return 0;
            }

            int sum = manager.GetUaHappinessContributionSum();
            WaterService water = UtilityUbServicesAccessBridge.GetWater();
            TransportService transport = UtilityUbServicesAccessBridge.GetTransport();
            if (water != null)
            {
                sum += water.GetHappinessContribution();
            }

            if (transport != null)
            {
                sum += transport.GetHappinessContribution();
            }

            return sum;
        }
    }
}
