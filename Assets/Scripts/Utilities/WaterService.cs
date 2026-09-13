using UnityEngine;

namespace FantasyMerchant.Utilities
{
    public sealed class WaterService : UtilityService
    {
        public WaterService(UtilityServiceDefinition definition)
            : base(definition)
        {
        }

        public float GetFarmYieldMultiplier()
        {
            if (Tier < 1)
            {
                return 0.8f;
            }

            return Tier switch
            {
                2 => 1.1f,
                3 => 1.2f,
                _ => 1f
            };
        }

        public float GetLakeLegendaryBonus()
        {
            return Tier >= 3 ? 0.02f : 0f;
        }

        public float GetResidentialRevenueMultiplier()
        {
            if (Tier < 1)
            {
                return 1f;
            }

            return Tier switch
            {
                2 => 1.05f,
                3 => 1.1f,
                _ => 1f
            };
        }
    }
}
