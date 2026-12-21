using UnityEngine;
using FantasyMerchant.Environment;

namespace FantasyMerchant.Farm
{
    /// <summary>Applies <see cref="DayNightMultiplierType.ForestSpawn"/> (night = 1.3×) to daily spawn counts.</summary>
    public static class ForestDayNightSpawnMultiplier
    {
        // Mix each slot independently. No global RNG draws or rerolls on scene load.
        public static int RollSlot(int dayIndex, int slot, bool mushrooms, WeatherType weather)
        {
            uint x;
            unchecked
            {
                x = (uint)dayIndex * 0x9e3779b9u + (uint)slot + (mushrooms ? 12345u : 67890u);
                x = (x ^ (x >> 16)) * 0x7feb352du;
                x = (x ^ (x >> 15)) * 0x846ca68bu;
                x ^= x >> 16;
            }
            int roll = (int)(x % 100);
            // Exchange five common outcomes for rare ones, leaving poison and deer unchanged.
            if (mushrooms && weather == WeatherType.HeavyRain && roll < 5) return 95 + roll;
            if (!mushrooms && weather == WeatherType.Freezing && roll >= 82 && roll < 87) return roll + 5;
            return roll;
        }

        public static int ScaleSpawnCount(int baseCount)
        {
            if (baseCount <= 0)
            {
                return 0;
            }

            float scale = ForestDayNightSpawnAuthority.GetForestSpawnScale();
            return Mathf.Max(1, Mathf.RoundToInt(baseCount * scale));
        }
    }
}
