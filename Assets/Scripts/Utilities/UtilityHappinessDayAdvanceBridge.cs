using FantasyMerchant.City;

namespace FantasyMerchant.Utilities
{
    /// <summary>§U6-B — push four-service happiness sum into <see cref="CityScoreManager"/> each day.</summary>
    public static class UtilityHappinessDayAdvanceBridge
    {
        public static void ApplyToCityScores(UtilitiesManager manager)
        {
            CityScoreManager scores = CityScoreManager.Instance;
            if (scores == null || manager == null)
            {
                return;
            }

            int sum = UtilityUbHappinessAggregateBridge.GetFourServiceHappinessSum(manager);
            scores.SetUtilityHappiness(sum);
        }
    }
}
