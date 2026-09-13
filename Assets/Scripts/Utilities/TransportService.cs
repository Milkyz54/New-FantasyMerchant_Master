using UnityEngine;

namespace FantasyMerchant.Utilities
{
    public sealed class TransportService : UtilityService
    {
        public TransportService(UtilityServiceDefinition definition)
            : base(definition)
        {
        }

        public float GetTourismMultiplier()
        {
            if (Tier < 1)
            {
                return Definition != null ? Definition.tier0TourismMultiplier : 0.7f;
            }

            return Tier switch
            {
                2 => 1.2f,
                3 => 1.5f,
                _ => 1f
            };
        }

        public float GetTradeHarborRevenueMultiplier()
        {
            if (Tier < 1)
            {
                return Definition != null ? Definition.tier0HarborRevenueMultiplier : 0.85f;
            }

            return Tier switch
            {
                2 => 1.1f,
                3 => 1.2f,
                _ => 1f
            };
        }

        public float GetPedestrianRespawnSpeedMultiplier()
        {
            if (Tier < 1)
            {
                return 1f;
            }

            return Tier switch
            {
                2 => 1.2f,
                3 => 1.4f,
                _ => 1f
            };
        }
    }
}
