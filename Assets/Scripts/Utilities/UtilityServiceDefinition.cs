using System;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    [Serializable]
    public sealed class UtilityServiceDefinition
    {
        public UtilityServiceId serviceId;
        public string buildingCode = "UT001";
        public string displayName = "Utility";
        public int tier0HappinessPenalty;
        public float tier0PedestrianMultiplier = 1f;
        public float tier0TourismMultiplier = 1f;
        public float tier0HarborRevenueMultiplier = 0.85f;
        public UtilityTierEntry[] tiers = Array.Empty<UtilityTierEntry>();
    }
}
