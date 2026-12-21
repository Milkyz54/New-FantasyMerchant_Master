using System;

namespace FantasyMerchant.City
{
    /// <summary>
    /// V9 §9.2 — the multipliers on daily BuildingDB income:
    /// <c>incomePerDay × tierMult × happinessMult × serviceFactor × delinquencyFactor</c>,
    /// each applied exactly once.
    ///
    /// <para>Until now this path paid a flat <c>incomePerDay</c>, so upgrading the city or keeping the
    /// townspeople happy changed nothing about what the player's own placed buildings earned. Two
    /// systems that should talk did not — which is the whole reason this was picked up.</para>
    ///
    /// <para>Pure arithmetic, no Unity types: the values it composes are gathered by the caller from
    /// systems that already compute them. Nothing here invents a multiplier — see
    /// BuildingDbIncomeMultiplierV9Tests for where each one comes from.</para>
    /// </summary>
    public static class BuildingDbIncomeMultiplierRules
    {
        /// <summary>The category whose income the water service scales, matching the CSV passive path.</summary>
        public const string ResidentialCategory = "Residential";

        /// <summary>
        /// A ceiling on the combined multiplier, so a tuning mistake in one CSV cannot multiply the
        /// economy out of the range §16.3 measures against. Well clear of the realistic maximum
        /// (~1.8 tier × 1.1 happiness × 1.1 service ≈ 2.2).
        /// </summary>
        public const float MaxCombined = 4f;

        /// <summary>True when the water service multiplier applies to this building.</summary>
        public static bool IsResidential(string category)
        {
            return string.Equals(category, ResidentialCategory, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Combines the four §9.2 factors. <paramref name="serviceFactor"/> is passed already decided
        /// by category, so this stays a plain product.
        /// </summary>
        public static float Combine(
            float tierMultiplier, float happinessMultiplier, float serviceFactor, float delinquencyFactor)
        {
            float combined =
                Safe(tierMultiplier)
                * Safe(happinessMultiplier)
                * Safe(serviceFactor)
                * Safe(delinquencyFactor);

            if (combined < 0f)
            {
                return 0f;
            }

            return combined > MaxCombined ? MaxCombined : combined;
        }

        /// <summary>
        /// The water service scales residential revenue only, exactly as the CSV passive path does.
        /// Anything else is unaffected, so this returns 1 for it.
        /// </summary>
        public static float ResolveServiceFactor(string category, float residentialRevenueMultiplier)
        {
            return IsResidential(category) ? Safe(residentialRevenueMultiplier) : 1f;
        }

        /// <summary>Use decimal rates through the final rounding step. 70 × 1.05 must pay 74.</summary>
        public static int ApplyWithSynergy(int incomePerDay, float factors, float bonus)
        {
            if (bonus <= 0f) return ApplyTo(incomePerDay, factors);
            if (incomePerDay <= 0 || factors <= 0f) return 0;
            decimal multiplier = Math.Min((decimal)MaxCombined, (decimal)factors * (1m + (decimal)bonus));
            return (int)Math.Round(incomePerDay * multiplier, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Gold actually paid for one building instance on one day.
        ///
        /// <para>Rounds away from zero, because a balance table that says ×1.1 means the obvious
        /// thing; C#'s default rounds halves to even and would shave a gold off certain values. Paying
        /// zero is allowed and deliberate: ten days delinquent drives the factor to 0, which is the
        /// same penalty the CSV passive path already applies.</para>
        /// </summary>
        public static int ApplyTo(int incomePerDay, float combinedMultiplier)
        {
            if (incomePerDay <= 0)
            {
                return 0;
            }

            float safe = combinedMultiplier < 0f ? 0f : combinedMultiplier;
            if (safe > MaxCombined)
            {
                safe = MaxCombined;
            }

            double paid = incomePerDay * (double)safe;
            int rounded = (int)Math.Round(paid, MidpointRounding.AwayFromZero);

            return rounded < 0 ? 0 : rounded;
        }

        /// <summary>
        /// A missing or nonsensical multiplier reads as "no effect" rather than wiping the income.
        /// An unwired scene must not be the reason a player earns nothing.
        /// </summary>
        private static float Safe(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value < 0f)
            {
                return 1f;
            }

            return value;
        }
    }
}
