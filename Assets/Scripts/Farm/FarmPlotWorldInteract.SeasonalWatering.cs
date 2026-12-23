using FantasyMerchant.Environment;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public partial class FarmPlotWorldInteract
    {
        private bool wateredForGrowthToday;
        private int consecutiveDryDays;
        private bool isWilted;
        private float plotGrowthProgress;
        private int lastGrowthDayIndex;

        public bool IsWilted => isWilted;

        private void TryWaterSeasonal()
        {
            if (FarmPlotHeroBagBridge.CountItem(WateringCanItemId) < 1)
            {
                UIManager.Instance?.ShowPrompt("Need a Watering Can");
                return;
            }

            DailyCycleEnvironmentSnapshot.GetForDailyCycle(dailyCycle, out _, out WeatherType weather);
            if (!WateringCanSeasonalConsume.TryConsumeForWeather(weather, out int remaining))
            {
                UIManager.Instance?.ShowPrompt("Watering can is empty! Refill at the well");
                return;
            }

            if (isWilted)
            {
                isWilted = false;
                consecutiveDryDays = 0;
            }

            wateredForGrowthToday = true;
            if (state == PlotState.Seeded)
            {
                state = PlotState.Growing;
                plotGrowthProgress = 0f;
                elapsedGrowthDays = 0;
            }

            RefreshVisual();
            TrackRuntimeSnapshot();
            HeroWork.Water(WateringCanToolRules.CanInUse(), gameObject);
            UIManager.Instance?.ShowPrompt($"Watered! (charge {remaining}/{WateringCanChargeRuntime.MaxCharge} remaining)");
        }

        private void HandleDayAdvancedSeasonal(int dayIndex)
        {
            if (state != PlotState.Growing)
            {
                return;
            }

            if (!FarmPlotPersistenceBridge.ShouldApplyGrowthTick(lastGrowthDayIndex, dayIndex))
            {
                return;
            }

            DailyCycleEnvironmentSnapshot.GetForDailyCycle(dailyCycle, out SeasonType season, out WeatherType weather);
            float envGrowth = FarmUtilityWaterGrowthMultiplier.Apply(
                FarmDayNightGrowthMultiplier.Apply(
                    dailyCycle != null ? dailyCycle.GetGrowthMultiplier() : 1f));
            bool autoWater = SeasonalWateringRules.WeatherAutoWaters(weather);
            bool countedAsWatered = wateredForGrowthToday || autoWater;

            if (isWilted)
            {
                if (countedAsWatered)
                {
                    isWilted = false;
                    consecutiveDryDays = 0;
                }

                wateredForGrowthToday = false;
                lastGrowthDayIndex = dayIndex;
                RefreshVisual();
                TrackRuntimeSnapshot();
                return;
            }

            float growthAdd = Mathf.Max(0f, envGrowth);
            if (CropCatalog.TryGetBySeedItemId(selectedSeedItemId, out CropDefinition cropDef))
            {
                growthAdd *= SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier(cropDef.CropId, season);
            }

            if (countedAsWatered)
            {
                consecutiveDryDays = 0;
            }
            else
            {
                consecutiveDryDays++;
                growthAdd *= SeasonalWateringRules.GetDryDayGrowthScale(season, consecutiveDryDays);
                if (SeasonalWateringRules.ShouldEnterWilt(season, consecutiveDryDays))
                {
                    isWilted = true;
                    wateredForGrowthToday = false;
                    lastGrowthDayIndex = dayIndex;
                    RefreshVisual();
                    TrackRuntimeSnapshot();
                    return;
                }
            }

            if (growthAdd > 0f)
            {
                plotGrowthProgress += growthAdd;
                elapsedGrowthDays = Mathf.Min(requiredGrowthDays, Mathf.FloorToInt(plotGrowthProgress));
            }

            wateredForGrowthToday = false;
            if (elapsedGrowthDays >= requiredGrowthDays)
            {
                state = PlotState.Ready;
                UIManager.Instance?.ShowPrompt("Ready to harvest! Press E to collect");
            }

            lastGrowthDayIndex = dayIndex;
            RefreshVisual();
            TrackRuntimeSnapshot();
        }

        private void ResetSeasonalWateringOnPlant()
        {
            wateredForGrowthToday = false;
            consecutiveDryDays = 0;
            isWilted = false;
            plotGrowthProgress = 0f;
            lastGrowthDayIndex = 0;
        }
    }
}
