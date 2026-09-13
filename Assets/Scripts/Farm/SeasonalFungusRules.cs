using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§9 fungus roll, severity, yield (SeasonSystem_FarmAndCraft.md).</summary>
    public static class SeasonalFungusRules
    {
        public const string FungicideItemId = "TL002";
        public const int BaseInfectionChancePercent = 30;
        public const int ElevatedInfectionChancePercent = 50;

        public static bool IsRainySeasonFungusContext(SeasonType season) => season == SeasonType.Rainy;

        public static bool WasHeavyRainDay(WeatherType previousDayWeather) =>
            previousDayWeather == WeatherType.HeavyRain;

        public static int GetInfectionChancePercent(bool anyPlotHasActiveFungus) =>
            anyPlotHasActiveFungus ? ElevatedInfectionChancePercent : BaseInfectionChancePercent;

        public static bool RollInfects(int rollPercent0To99, int chancePercent) =>
            rollPercent0To99 < chancePercent;

        public static FungusSeverity GetSeverityForDays(int daysSinceInfection)
        {
            if (daysSinceInfection <= 0)
            {
                return FungusSeverity.None;
            }

            if (daysSinceInfection <= 2)
            {
                return FungusSeverity.Initial;
            }

            if (daysSinceInfection <= 4)
            {
                return FungusSeverity.Spreading;
            }

            return FungusSeverity.Severe;
        }

        public static bool ShouldKillCrop(FungusSeverity severity) => severity == FungusSeverity.Severe;

        public static float GetHarvestYieldMultiplier(FungusSeverity severity) =>
            severity == FungusSeverity.Spreading ? 0.5f : 1f;

        public static int ScaleYield(int baseYield, FungusSeverity severity)
        {
            int safeBase = baseYield < 1 ? 1 : baseYield;
            float mult = GetHarvestYieldMultiplier(severity);
            return mult >= 1f ? safeBase : Mathf.Max(1, Mathf.FloorToInt(safeBase * mult));
        }
    }
}
