using UnityEngine;

namespace FantasyMerchant.Environment
{
    public enum SeasonType
    {
        Summer,
        Rainy,
        Winter
    }

    public class SeasonSystem : MonoBehaviour
    {
        private const int DaysPerSeason = 40;
        private const int SeasonCount = 3;
        public SeasonType CurrentSeason { get; private set; } = SeasonType.Summer;
        public int DayInSeason { get; private set; }
        public bool IsSeasonEndWarning => DayInSeason >= 38;

        public void Initialize(int currentDay)
        {
            RefreshSeason(currentDay);
        }

        public static SeasonType SeasonOn(int currentDay) =>
            (SeasonType)(Mathf.Max(0,currentDay-1)/DaysPerSeason % SeasonCount);

        public void RefreshSeason(int currentDay)
        {
            int cycleDay   = Mathf.Max(0, currentDay - 1) % (DaysPerSeason * SeasonCount);
            int seasonIndex = cycleDay / DaysPerSeason;
            DayInSeason     = cycleDay % DaysPerSeason + 1;
            CurrentSeason   = (SeasonType)seasonIndex;
        }

        public float GetGrowthMultiplier()
        {
            return CurrentSeason switch
            {
                SeasonType.Summer => 1.0f,
                SeasonType.Rainy  => 1.1f,
                SeasonType.Winter => 0.8f,
                _                 => 1f
            };
        }

        public float GetMarketMultiplier()
        {
            return CurrentSeason switch
            {
                SeasonType.Summer => 1.05f,
                SeasonType.Rainy  => 1.0f,
                SeasonType.Winter => 1.15f,
                _                 => 1f
            };
        }
    }
}
