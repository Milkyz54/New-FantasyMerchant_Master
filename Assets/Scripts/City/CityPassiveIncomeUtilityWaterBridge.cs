using FantasyMerchant.Utilities;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§U4-5/6 — scales residential-category passive income by Water utility tier.</summary>
    public static class CityPassiveIncomeUtilityWaterBridge
    {
        public static int ComputeDailyPassiveIncome(CityBuildingSystem cityBuildingSystem, float delinquencyPenalty, float cityMultiplier)
        {
            if (cityBuildingSystem == null)
            {
                return 0;
            }

            float totalBase = cityBuildingSystem.GetPassiveIncomePerDayFromCsv();
            if (totalBase <= 0f)
            {
                return 0;
            }

            float residentialBase = cityBuildingSystem.GetResidentialPassiveIncomePerDayFromCsv();
            float nonResidentialBase = Mathf.Max(0f, totalBase - residentialBase);
            float waterScale = UtilityUbServicesAccessBridge.GetResidentialRevenueMultiplier();
            float scaledTotal = nonResidentialBase + residentialBase * waterScale;
            return Mathf.Max(0, Mathf.RoundToInt(scaledTotal * delinquencyPenalty * cityMultiplier * (1f + BuildingSynergyRuntimeStore.CityIncome)));
        }
    }
}
