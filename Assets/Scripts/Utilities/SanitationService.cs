namespace FantasyMerchant.Utilities
{
    public sealed class SanitationService : UtilityService
    {
        public SanitationService(UtilityServiceDefinition definition)
            : base(definition)
        {
        }

        public float GetPedestrianDensityMultiplier()
        {
            if (Tier < 1)
            {
                return Definition != null ? Definition.tier0PedestrianMultiplier : 0.7f;
            }

            return Tier >= 3 ? 1.1f : 1f;
        }

        public float GetTourismMultiplier()
        {
            if (Tier < 1)
            {
                return Definition != null ? Definition.tier0TourismMultiplier : 0.8f;
            }

            return Tier switch
            {
                2 => 1.05f,
                3 => 1.15f,
                _ => 1f
            };
        }
    }
}
