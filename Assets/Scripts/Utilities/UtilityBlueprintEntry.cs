using System;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    [Serializable]
    public sealed class UtilityBlueprintEntry
    {
        public string buildingCode = "UT001";
        public string displayName = "Utility Blueprint";
        public int blueprintPriceGold = 3000;
        public bool requiresUaComplete;
        public UtilityServiceId serviceId;
    }
}
