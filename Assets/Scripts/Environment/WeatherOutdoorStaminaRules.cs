namespace FantasyMerchant.Environment
{
    /// <summary>
    /// V9 C07 / §20.6 — weather to outdoor stamina-cost multiplier. Pure rule, no Unity state.
    /// §20.6 lists farming, fishing and gathering, but only farming charges stamina today
    /// (StaminaCost.csv holds Plant, Water, Harvest, Dungeon, BossFight, CityBuild), so this
    /// reaches the farm actions and nothing else.
    /// Attacking is deliberately excluded: §22 fixes that at 1 stamina per connected hit.
    /// </summary>
    public static class WeatherOutdoorStaminaRules
    {
        public const float Neutral = 1f;

        /// <summary>§20.6 table. Bad weather makes outdoor work cost more, never less.</summary>
        public static float ResolveStaminaMultiplier(WeatherType weather, bool outdoor)
        {
            if (!outdoor)
            {
                return Neutral;
            }

            return weather switch
            {
                WeatherType.Storm => 1.20f,
                WeatherType.Scorching => 1.20f,
                WeatherType.Freezing => 1.15f,
                WeatherType.HeavyRain => 1.10f,
                _ => Neutral,   // sunny, cloudy, brisk, foggy and all three light rains
            };
        }
    }
}
