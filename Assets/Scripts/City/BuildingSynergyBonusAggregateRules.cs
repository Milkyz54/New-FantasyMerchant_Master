using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Sums active synergy bonuses; legacy rare Crit data can bypass the normal cap.</summary>
    public static class BuildingSynergyBonusAggregateRules
    {
        public const int DefaultCritPercentCap = 15;

        public static int ComputeCritPercentBonus(
            IReadOnlyList<BuildingSynergyActiveEntry> active,
            int normalCap = DefaultCritPercentCap)
        {
            if (active == null || active.Count == 0)
            {
                return 0;
            }

            int cappedStack = 0;
            int rareStack = 0;
            for (int i = 0; i < active.Count; i++)
            {
                BuildingSynergyActiveEntry entry = active[i];
                BuildingSynergyPairJson pair = entry?.Pair;
                if (pair == null || !string.Equals(pair.bonusType, "CritRate", System.StringComparison.Ordinal))
                {
                    continue;
                }

                int percent = Mathf.RoundToInt(pair.bonusValue * 100f);
                if (pair.isRareSynergy)
                {
                    rareStack += percent;
                }
                else
                {
                    cappedStack += percent;
                }
            }

            cappedStack = Mathf.Min(cappedStack, Mathf.Max(0, normalCap));
            return cappedStack + rareStack;
        }

        public static float SumBonusValue(IReadOnlyList<BuildingSynergyActiveEntry> active, string bonusType)
        {
            if (active == null || string.IsNullOrWhiteSpace(bonusType))
            {
                return 0f;
            }

            float sum = 0f;
            for (int i = 0; i < active.Count; i++)
            {
                BuildingSynergyActiveEntry entry = active[i];
                BuildingSynergyPairJson pair = entry?.Pair;
                if (pair == null
                    || !string.Equals(pair.bonusType, bonusType.Trim(), System.StringComparison.Ordinal))
                {
                    continue;
                }

                sum += pair.bonusValue;
            }

            return sum;
        }
    }
}
