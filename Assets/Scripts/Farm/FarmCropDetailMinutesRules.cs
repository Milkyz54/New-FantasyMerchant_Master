using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Estimates real-time minutes until harvest from in-game grow days and <see cref="Environment.GameClock"/> scale.
    /// Growth still advances on sleep/day tick; this is a player-facing estimate at default clock speed.
    /// </summary>
    public static class FarmCropDetailMinutesRules
    {
        private const int GameMinutesPerDay = 24 * 60;
        private const float DefaultTimeScale = Environment.GameClock.DefaultTimeScale; // V9 R7 Q24 (was 60)

        public static int ResolveMinutesUntilHarvest(
            float requiredGrowDays,
            float elapsedGrowDays,
            bool readyToHarvest,
            float timeScale)
        {
            if (readyToHarvest || requiredGrowDays <= 0f)
            {
                return 0;
            }

            float scale = timeScale > 0f ? timeScale : DefaultTimeScale;
            float remainingDays = Mathf.Max(0f, requiredGrowDays - Mathf.Max(0f, elapsedGrowDays));
            float realMinutesPerGameDay = GameMinutesPerDay / scale;
            return Mathf.Max(0, Mathf.CeilToInt(remainingDays * realMinutesPerGameDay));
        }
    }
}
