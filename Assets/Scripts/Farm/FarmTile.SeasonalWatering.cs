using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public partial class FarmTile
    {
        private int consecutiveDryDays;
        private bool isWilted;

        public bool IsWilted => isWilted;
        public int ConsecutiveDryDays => consecutiveDryDays;

        public void AdvanceDaySeasonal(float envGrowthMultiplier, SeasonType season, WeatherType weather)
        {
            if (Crop == null)
            {
                return;
            }

            bool autoWater = SeasonalWateringRules.WeatherAutoWaters(weather);
            bool countedAsWatered = IsWateredToday || autoWater;

            if (isWilted)
            {
                if (countedAsWatered)
                {
                    isWilted = false;
                    consecutiveDryDays = 0;
                }

                IsWateredToday = false;
                RefreshVisual();
                return;
            }

            float growthMultiplier = Mathf.Max(0f, envGrowthMultiplier);
            if (Crop != null)
            {
                growthMultiplier *= SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier(Crop.CropId, season);
            }

            if (countedAsWatered)
            {
                consecutiveDryDays = 0;
            }
            else
            {
                consecutiveDryDays++;
                growthMultiplier *= SeasonalWateringRules.GetDryDayGrowthScale(season, consecutiveDryDays);
                if (SeasonalWateringRules.ShouldEnterWilt(season, consecutiveDryDays))
                {
                    isWilted = true;
                    IsWateredToday = false;
                    RefreshVisual();
                    return;
                }
            }

            if (growthMultiplier > 0f)
            {
                growthProgress += growthMultiplier;
                DaysGrown = Mathf.FloorToInt(growthProgress);
            }

            IsWateredToday = false;
            FarmTileState nextState = DaysGrown >= Crop.GrowDays ? FarmTileState.Ready : FarmTileState.Growing;
            if (nextState == FarmTileState.Ready && State != FarmTileState.Ready)
            {
                Debug.Log("[Farm] Crop ready to harvest: " + Crop.CropId + " (growDays=" + Crop.GrowDays + ", daysGrown=" + DaysGrown + ")");
            }

            State = nextState;
            RefreshVisual();
        }

        private void OnSeasonalWaterApplied()
        {
            if (isWilted)
            {
                isWilted = false;
                consecutiveDryDays = 0;
            }
        }
    }
}
