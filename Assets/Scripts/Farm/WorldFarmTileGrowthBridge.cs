using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Mutable growth fields for a <see cref="WorldFarmTile"/> — passed through pure tick logic.</summary>
    public struct WorldFarmTileGrowthData
    {
        public WorldFarmTileState state;
        public string cropId;
        public int requiredGrowthDays;
        public int elapsedGrowthDays;
        public float plotGrowthProgress;
        public bool wateredForGrowthToday;
        public int consecutiveDryDays;
        public bool isWilted;
        public int lastGrowthDayIndex;

        public static WorldFarmTileGrowthData ResetForNewCrop(int growDays, string cropId)
        {
            return new WorldFarmTileGrowthData
            {
                state = WorldFarmTileState.Seeded,
                cropId = cropId ?? string.Empty,
                requiredGrowthDays = Mathf.Max(1, growDays),
                elapsedGrowthDays = 0,
                plotGrowthProgress = 0f,
                wateredForGrowthToday = false,
                consecutiveDryDays = 0,
                isWilted = false,
                lastGrowthDayIndex = 0
            };
        }
    }

    /// <summary>
    /// C-2: seasonal growth tick for free-form world tiles — mirrors legacy
    /// <see cref="FarmPlotWorldInteract"/> watering/growth without touching FP001.
    /// </summary>
    public static class WorldFarmTileGrowthBridge
    {
        public static void ApplyManualWater(ref WorldFarmTileGrowthData data)
        {
            if (!ActiveWateringRules.CanWater(data.state))
            {
                return;
            }

            if (data.isWilted)
            {
                data.isWilted = false;
                data.consecutiveDryDays = 0;
            }

            data.wateredForGrowthToday = true;
            if (data.state == WorldFarmTileState.Seeded)
            {
                data.state = WorldFarmTileState.Growing;
                data.plotGrowthProgress = 0f;
                data.elapsedGrowthDays = 0;
            }
        }

        public static void AdvanceDay(ref WorldFarmTileGrowthData data, int dayIndex, DailyCycleSystem dailyCycle)
        {
            if (data.state != WorldFarmTileState.Growing)
            {
                return;
            }

            if (!FarmPlotPersistenceBridge.ShouldApplyGrowthTick(data.lastGrowthDayIndex, dayIndex))
            {
                return;
            }

            DailyCycleEnvironmentSnapshot.GetForDailyCycle(dailyCycle, out SeasonType season, out WeatherType weather);
            float envGrowth = FarmUtilityWaterGrowthMultiplier.Apply(
                FarmDayNightGrowthMultiplier.Apply(
                    dailyCycle != null ? dailyCycle.GetGrowthMultiplier() : 1f));
            bool autoWater = SeasonalWateringRules.WeatherAutoWaters(weather);
            bool countedAsWatered = data.wateredForGrowthToday || autoWater;

            if (data.isWilted)
            {
                if (countedAsWatered)
                {
                    data.isWilted = false;
                    data.consecutiveDryDays = 0;
                }

                data.wateredForGrowthToday = false;
                data.lastGrowthDayIndex = dayIndex;
                return;
            }

            float growthAdd = Mathf.Max(0f, envGrowth) * FarmGrowthAndHarvestBonusRules.GrowthSpeedNow();
            if (!string.IsNullOrWhiteSpace(data.cropId))
            {
                growthAdd *= SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier(data.cropId, season);
            }

            if (countedAsWatered)
            {
                data.consecutiveDryDays = 0;
            }
            else
            {
                data.consecutiveDryDays++;
                growthAdd *= SeasonalWateringRules.GetDryDayGrowthScale(season, data.consecutiveDryDays);
                if (SeasonalWateringRules.ShouldEnterWilt(season, data.consecutiveDryDays))
                {
                    data.isWilted = true;
                    data.wateredForGrowthToday = false;
                    data.lastGrowthDayIndex = dayIndex;
                    return;
                }
            }

            if (growthAdd > 0f)
            {
                data.plotGrowthProgress += growthAdd;
                data.elapsedGrowthDays = Mathf.Min(
                    data.requiredGrowthDays,
                    Mathf.FloorToInt(data.plotGrowthProgress));
            }

            data.wateredForGrowthToday = false;
            if (data.elapsedGrowthDays >= data.requiredGrowthDays)
            {
                data.state = WorldFarmTileState.Ready;
            }

            data.lastGrowthDayIndex = dayIndex;
        }
    }
}
