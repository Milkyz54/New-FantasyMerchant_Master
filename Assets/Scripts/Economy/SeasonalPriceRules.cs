using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>§10 seasonal sell-price multipliers (SeasonSystem_FarmAndCraft.md).</summary>
    public static class SeasonalPriceRules
    {
        private readonly struct SeasonMultipliers
        {
            public readonly float Summer;
            public readonly float Rainy;
            public readonly float Winter;

            public SeasonMultipliers(float summer, float rainy, float winter)
            {
                Summer = summer;
                Rainy = rainy;
                Winter = winter;
            }

            public float For(SeasonType season) => season switch
            {
                SeasonType.Summer => Summer,
                SeasonType.Rainy => Rainy,
                SeasonType.Winter => Winter,
                _ => 1f
            };
        }

        private static readonly Dictionary<string, SeasonMultipliers> Table =
            new Dictionary<string, SeasonMultipliers>(StringComparer.OrdinalIgnoreCase)
            {
                { "Tomato", new SeasonMultipliers(0.9f, 1f, 1f) },
                { "Chili", new SeasonMultipliers(0.9f, 1f, 1f) },
                { "BellPepper", new SeasonMultipliers(0.9f, 1f, 1f) },
                { "Grape", new SeasonMultipliers(0.9f, 1f, 1f) },
                { "MagicFruit", new SeasonMultipliers(1f, 1f, 1f) },
                { "Cucumber", new SeasonMultipliers(1f, 0.9f, 1f) },
                { "RedBean", new SeasonMultipliers(1f, 0.9f, 1f) },
                { "Lettuce", new SeasonMultipliers(1f, 0.92f, 1.12f) },
                { "Apple", new SeasonMultipliers(1f, 1f, 1.15f) },
                { "FishMeat", new SeasonMultipliers(1f, 1f, 1.3f) },
                { "IceFish", new SeasonMultipliers(1f, 1f, 1f) },
                { "Pork", new SeasonMultipliers(1f, 1f, 1.25f) },
                { "ChickenMeat", new SeasonMultipliers(1f, 1f, 1.2f) },
                { "Milk", new SeasonMultipliers(1f, 1f, 1.25f) },
            };

        public static float GetMultiplier(string itemId, SeasonType season)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 1f;
            }

            if (Table.TryGetValue(itemId.Trim(), out SeasonMultipliers row))
            {
                return Mathf.Max(0f, row.For(season));
            }

            return 1f;
        }

        /// <summary>Plan §24.6: whatever the table above says, a season moves what shops and the market pay by no more than a tenth.</summary>
        public const float LeastPaid = .90f, MostPaid = 1.10f;

        /// <summary>What today's season does to the price at which the town buys this (plan §4.1, step 3). 1 for goods that no season changes.</summary>
        public static float Paid(string itemId, DailyCycleSystem dailyCycle = null)
        {
            var cycle = dailyCycle != null ? dailyCycle : DailyCycleSystem.Instance;
            if (!cycle) return 1f;
            var season = Farm.DailyCycleEnvironmentResolver.ResolveSeasonSystem(cycle);
            return season ? Mathf.Clamp(GetMultiplier(itemId, season.CurrentSeason), LeastPaid, MostPaid) : 1f;
        }

        // A float 0.9 becomes 0.899999976 as a double. Restore the table precision before flooring gold.
        internal static double SaleFactor(string itemId, DailyCycleSystem cycle, PriceVolatilitySystem pricing,
            bool softIntro = true, float introPercent = .1f)
        {
            cycle = cycle != null ? cycle : DailyCycleSystem.Instance;
            float factor = Core.GamePhaseManager.Current >= Core.GamePhase.Phase3 && pricing
                ? pricing.SaleMultiplier(itemId) : Paid(itemId, cycle);
            int day = cycle != null ? cycle.TotalDaysElapsed + 1 : 1;
            return Math.Round(MarketPriceRules.MarketFactor(factor, 1f, day, softIntro, introPercent), 6);
        }

        public static SeasonType ResolveCurrentSeason(DailyCycleSystem dailyCycle = null)
        {
            dailyCycle ??= DailyCycleSystem.Instance;
            if (dailyCycle == null)
            {
                return SeasonType.Summer;
            }

            SeasonSystem seasonSystem = FantasyMerchant.Farm.DailyCycleEnvironmentResolver.ResolveSeasonSystem(dailyCycle);
            return seasonSystem != null ? seasonSystem.CurrentSeason : SeasonType.Summer;
        }

        public static int ApplyToBasePrice(string itemId, int basePrice, SeasonType season)
        {
            if (basePrice <= 0)
            {
                return 0;
            }

            float mult = GetMultiplier(itemId, season);
            return Mathf.Max(0, Mathf.RoundToInt(basePrice * mult));
        }
    }
}
