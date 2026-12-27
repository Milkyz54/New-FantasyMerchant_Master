using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// V9 round 6 A1 — building page line "Income/day · Opex/day · Payback (days)", read straight from the same
    /// BuildingDB fields the daily settlement pays/charges (incomePerDay / opexPerDay). Legacy hourly fields are not
    /// shown. Payback = ceil(npcBuyPrice / (income − opex)); no payback when net ≤ 0. Display only — no economy change.
    /// AM009 family-visitor bonus is excluded (variable, ≤ +25 %). A workshop earns goods instead; they count at their usual price.
    /// </summary>
    public static class BuildingDailyEconomicsDisplayRules
    {
        public const int NoPayback = -1;

        public static int ResolveNetPerDay(BuildingEntryJson def)
        {
            return def == null ? 0 : Mathf.Max(0, def.incomePerDay) + ResolveGoodsPerDay(def) - Mathf.Max(0, def.opexPerDay);
        }

        /// <summary>What a workshop makes in a day, in gold; 0 for every other building.</summary>
        public static int ResolveGoodsPerDay(BuildingEntryJson def)
        {
            return def != null && BuildingProduction.TryGet(def.id, out BuildingProduction.Round round) ? round.WorthPerDay : 0;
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
            int goods = ResolveGoodsPerDay(def);
            string earns = goods > 0 ? $"Goods/day {goods:N0} G" : $"Income/day {Mathf.Max(0, def.incomePerDay):N0} G";
            return $"{earns} · Opex/day {Mathf.Max(0, def.opexPerDay):N0} G · Payback {payback}";
        }
    }
}
