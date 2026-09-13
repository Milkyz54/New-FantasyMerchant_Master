using System;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    [Serializable]
    public sealed class UtilityTierEntry
    {
        public int tier = 1;
        public string displayName = "Basic";
        public int happinessBonus;
        public int dailyCostGold;
        public int buildOrUpgradeCostGold;
        public string materialItemId;
        public int materialCount;
    }
}
