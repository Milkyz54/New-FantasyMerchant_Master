using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Applies <see cref="DayNightMultiplierType.ForestSpawn"/> (night = 1.3×) to daily spawn counts.</summary>
    public static class ForestDayNightSpawnMultiplier
    {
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
