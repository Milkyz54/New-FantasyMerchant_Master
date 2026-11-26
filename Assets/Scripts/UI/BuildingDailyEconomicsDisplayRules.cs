using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// V9 round 6 A1 — building page line "Income/day · Opex/day · Payback (days)", read straight from the same
    /// BuildingDB fields the daily settlement pays/charges (incomePerDay / opexPerDay). Legacy hourly fields are not
    /// shown. Payback = ceil(npcBuyPrice / (income − opex)); no payback when net ≤ 0. Display only — no economy change.
    /// AM009 family-visitor bonus is excluded (variable, ≤ +25 %).
    /// </summary>
    public static class BuildingDailyEconomicsDisplayRules
    {
        public const int NoPayback = -1;

        public static int ResolveNetPerDay(BuildingEntryJson def)
        {
            return def == null ? 0 : Mathf.Max(0, def.incomePerDay) - Mathf.Max(0, def.opexPerDay);
        }

        /// <summary>Whole days to recover npcBuyPrice; <see cref="NoPayback"/> when net ≤ 0 or no price.</summary>
        public static int ResolvePaybackDays(BuildingEntryJson def)
        {
            int net = ResolveNetPerDay(def);
            if (def == null || net <= 0 || def.npcBuyPrice <= 0)
            {
                return NoPayback;
            }

            return Mathf.CeilToInt(def.npcBuyPrice / (float)net);
        }

        public static bool HasDailyEconomics(BuildingEntryJson def)
        {
            return def != null && (def.incomePerDay > 0 || def.opexPerDay > 0);
        }

        /// <summary>Empty when the building has neither daily income nor daily opex.</summary>
        public static string FormatLine(BuildingEntryJson def)
        {
            if (!HasDailyEconomics(def))
            {
                return string.Empty;
            }

            int days = ResolvePaybackDays(def);
            string payback = days == NoPayback ? "no payback" : $"{days:N0} days";
            return $"Income/day {Mathf.Max(0, def.incomePerDay):N0} G · Opex/day {Mathf.Max(0, def.opexPerDay):N0} G · Payback {payback}";
        }
    }
}
