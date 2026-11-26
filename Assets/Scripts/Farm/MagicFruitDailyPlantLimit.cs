using FantasyMerchant.Environment;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// V9 §26.4 #2 (owner-approved) — at most <see cref="MaxPerDay"/> Magic Fruit planted per game day while its
    /// price stays 200 (until simulation). Counted at the shared post-plant points (FarmingSkillExpBridge.NotifyPlanted
    /// for plots/world tiles, FarmSystem.PlantCrop for legacy tiles); enforced in SeasonalCropPlantingRules. Saved.
    /// </summary>
    public static class MagicFruitDailyPlantLimit
    {
        public const int MaxPerDay = 1;

        public static int DayIndex { get; private set; } = -1;
        public static int PlantedToday { get; private set; }

        public static bool IsLimitReached()
        {
            return IsLimitReached(CurrentDayIndex());
        }

        public static bool IsLimitReached(int dayIndex)
        {
            return DayIndex == dayIndex && PlantedToday >= MaxPerDay;
        }

        public static void RecordPlanted(string cropId)
        {
            RecordPlanted(cropId, CurrentDayIndex());
        }

        public static void RecordPlanted(string cropId, int dayIndex)
        {
            if (string.IsNullOrWhiteSpace(cropId)
                || !string.Equals(cropId.Trim(), SeasonalCropPlantingRules.MagicFruitCropId, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (DayIndex != dayIndex)
            {
                DayIndex = dayIndex;
                PlantedToday = 0;
            }

            PlantedToday++;
        }

        public static void RestoreFromSave(int dayIndex, int plantedToday)
        {
            DayIndex = dayIndex;
            PlantedToday = plantedToday < 0 ? 0 : plantedToday;
        }

        public static void ResetForTests()
        {
            DayIndex = -1;
            PlantedToday = 0;
        }

        private static int CurrentDayIndex()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            return cycle != null ? cycle.TotalDaysElapsed : 0;
        }
    }
}
