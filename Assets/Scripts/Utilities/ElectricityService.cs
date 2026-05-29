namespace FantasyMerchant.Utilities
{
    public sealed class ElectricityService : UtilityService
    {
        public const float NightDemandBonusMultiplier = 1.3f;

        public ElectricityService(UtilityServiceDefinition definition)
            : base(definition)
        {
        }

        /// <summary>Night electricity demand +30% when Tier ≥ 1 (§U1-12).</summary>
        public float GetNightElectricityDemandMultiplier(bool isNight)
        {
            if (!isNight || Tier < 1)
            {
                return 1f;
            }

            return NightDemandBonusMultiplier;
        }

        public float GetNightMarketRevenueMultiplier()
        {
            return Tier >= 3 ? 1.3f : 1f;
        }

        public bool PowersStreetLamps()
        {
            return Tier >= 1;
        }
    }
}
