using UnityEngine;

namespace FantasyMerchant.Environment
{
    public enum SeasonType
    {
        Spring,
        Summer,
        Autumn,
        Winter
    }

    public class SeasonSystem : MonoBehaviour
    {
        [SerializeField] private int daysPerSeason = 14;
        public SeasonType CurrentSeason { get; private set; } = SeasonType.Spring;

        public void Initialize(int currentDay)
        {
            RefreshSeason(currentDay);
        }

        public void RefreshSeason(int currentDay)
        {
            int seasonLength = Mathf.Max(1, daysPerSeason);
            int seasonIndex = Mathf.Max(0, currentDay - 1) / seasonLength % 4;
            CurrentSeason = (SeasonType)seasonIndex;
        }

        public float GetGrowthMultiplier()
        {
            return CurrentSeason switch
            {
                SeasonType.Spring => 1.1f,
                SeasonType.Summer => 1.0f,
                SeasonType.Autumn => 0.95f,
                SeasonType.Winter => 0.8f,
                _ => 1f
            };
        }

        public float GetMarketMultiplier()
        {
            return CurrentSeason switch
            {
                SeasonType.Spring => 1.0f,
                SeasonType.Summer => 1.05f,
                SeasonType.Autumn => 1.1f,
                SeasonType.Winter => 1.15f,
                _ => 1f
            };
        }
    }
}
