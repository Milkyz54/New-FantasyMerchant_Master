using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// V9 §15.2 — hands SY007's stamina regen to the system that already pays stamina regen.
    ///
    /// <para>SynergyPairs.json has carried <c>SY007 ผ่อนคลายริมทะเลสาบ</c> (AM004 + SE001,
    /// <c>StaminaRegenFlat +10</c>) since the catalog was written, and
    /// <see cref="BuildingSynergyBonusAggregateRules.SumBonusValue"/> has always been able to total it.
    /// Nothing ever asked. <see cref="CityBuffManager"/> pays stamina back every hour from the
    /// per-building rows in BuildingCityBuffData.json and stopped there, so placing the pair the
    /// catalog describes did exactly nothing.</para>
    ///
    /// <para>The bonus goes inside the existing <c>caps.staminaRegenFlat</c> ceiling rather than on top
    /// of it. That is the rule the codebase already follows:
    /// <see cref="BuildingSynergyBonusAggregateRules.ComputeCritPercentBonus"/> lets a synergy escape a
    /// cap only when <c>isRareSynergy</c> is set, and SY007 is not rare.</para>
    /// </summary>
    public static class BuildingSynergyStaminaRegenBridge
    {
        public const string BonusType = "StaminaRegenFlat";

        /// <summary>Flat stamina per hour from active synergies; 0 when no synergy system is alive.</summary>
        public static int GetHourlyFlatBonus()
        {
            BuildingSynergySystem system = BuildingSynergySystem.Instance;
            if (system == null)
            {
                return 0;
            }

            float sum = BuildingSynergyBonusAggregateRules.SumBonusValue(system.ActiveEntries, BonusType);
            return Mathf.Max(0, Mathf.RoundToInt(sum));
        }
    }
}
