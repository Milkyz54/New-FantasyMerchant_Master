using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P5-C — AM007 night ×1.5 passive income math (pure rules for tests + bridge).</summary>
    public static class Am007NightPassiveIncomeRules
    {
        public static int ApplyNightMultiplierToScaledIncome(
            int scaledDailyIncome,
            float am007PassiveBase,
            float delinquencyPenalty,
            float cityMultiplier,
            int hour,
            bool hasAm007Active)
        {
            if (scaledDailyIncome <= 0)
            {
                return 0;
            }

            if (!hasAm007Active
                || !Am007NightIncomeWindowRules.IsNightTheatreHour(hour)
                || am007PassiveBase <= 0f)
            {
                return scaledDailyIncome;
            }

            float waterScale = 1f;
            float am007Scaled = am007PassiveBase * delinquencyPenalty * cityMultiplier * waterScale;
            int bonus = Mathf.RoundToInt(am007Scaled * (Am007NightIncomeWindowRules.NightIncomeMultiplier - 1f));
            return scaledDailyIncome + Mathf.Max(0, bonus);
        }

        public static int ComputeNightHourlyPayout(int incomePerHour, int am007Copies)
        {
            if (am007Copies <= 0 || incomePerHour <= 0)
            {
                return 0;
            }

            return Mathf.RoundToInt(incomePerHour * am007Copies * Am007NightIncomeWindowRules.NightIncomeMultiplier);
        }
    }
}
