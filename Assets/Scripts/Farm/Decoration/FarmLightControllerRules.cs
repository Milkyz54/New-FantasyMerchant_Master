using System;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-5 — path-light schedule: ON at 20:00 · OFF at 06:00.</summary>
    public static class FarmLightControllerRules
    {
        public const int TurnOnHour = 20;
        public const int TurnOffHour = 6;

        public static bool IsPathLightItemId(string itemId)
        {
            return !string.IsNullOrWhiteSpace(itemId)
                && itemId.Trim().StartsWith("FarmDecoLt", StringComparison.OrdinalIgnoreCase);
        }

        public static bool ShouldTurnOnAtHour(int hour)
        {
            return hour == TurnOnHour;
        }

        public static bool ShouldTurnOffAtHour(int hour)
        {
            return hour == TurnOffHour;
        }

        /// <summary>Night window for initial sync after scene load (20:00–05:59).</summary>
        public static bool ShouldLightsBeOnAtHour(int hour)
        {
            return hour >= TurnOnHour || hour < TurnOffHour;
        }
    }
}
