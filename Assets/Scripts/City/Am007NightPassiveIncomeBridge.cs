namespace FantasyMerchant.City
{
    /// <summary>§P5-C — applies AM007 night multiplier to daily passive income tick.</summary>
    public static class Am007NightPassiveIncomeBridge
    {
        public static int ComputeAdjustedDailyIncome(
            CityBuildingSystem cityBuildingSystem,
            float delinquencyPenalty,
            float cityMultiplier,
            int hour)
        {
            if (cityBuildingSystem == null)
            {
                return 0;
            }

            int scaled = CityPassiveIncomeUtilityWaterBridge.ComputeDailyPassiveIncome(
                cityBuildingSystem,
                delinquencyPenalty,
                cityMultiplier);
            float am007Base = cityBuildingSystem.GetPassiveIncomeContribution(Am007NightIncomeWindowRules.BuildingId);
            bool hasPlaced = Am007NightIncomeActiveRules.HasActiveAm007();
            bool hasUnlocked = am007Base > 0f;
            return Am007NightPassiveIncomeRules.ApplyNightMultiplierToScaledIncome(
                scaled,
                am007Base,
                delinquencyPenalty,
                cityMultiplier,
                hour,
                hasPlaced || hasUnlocked);
        }

        public static int ResolveCurrentHour()
        {
            return Am007NightIncomeGameTimeResolveRules.TryGetHour(out int hour) ? hour : 12;
        }
    }
}
