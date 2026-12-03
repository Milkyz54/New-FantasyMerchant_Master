namespace FantasyMerchant.Environment
{
    /// <summary>
    /// V9 C07 / §20.6 — weather to walking-speed multiplier. Pure rule, no Unity state.
    /// Weather never changes collision: a storm slows the hero down, it does not build a wall.
    /// Sheltered places (see <see cref="WeatherOutdoorScopeRules"/>) always return 1.
    /// </summary>
    public static class WeatherMovementSpeedRules
    {
        public const float Neutral = 1f;

        /// <summary>§20.6 table, all eleven WeatherType values. Freezing only rolls in Winter, which
        /// WeatherSystem already decides - this rule does not need the season.</summary>
        public static float ResolveSpeedMultiplier(WeatherType weather, bool outdoor)
        {
            if (!outdoor)
            {
                return Neutral;
            }

            return weather switch
            {
                WeatherType.Sunny => 1.00f,
                WeatherType.Cloudy => 1.00f,
                WeatherType.Brisk => 1.00f,
                WeatherType.Foggy => 1.00f,   // visibility only, the hero walks at full speed
                WeatherType.Drizzle => 0.97f,
                WeatherType.Rainy => 0.97f,
                WeatherType.SteadyRain => 0.97f,
                WeatherType.Scorching => 0.95f,
                WeatherType.HeavyRain => 0.92f,
                WeatherType.Freezing => 0.90f,
                WeatherType.Storm => 0.85f,
                _ => Neutral,
            };
        }
    }
}
