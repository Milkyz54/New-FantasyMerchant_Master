using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.Core
{
    public class DelinquencySystem : MonoBehaviour
    {
        [SerializeField, Min(1)] private int blockActionsThresholdDays = 3;
        [SerializeField, Min(1)] private int severeSabotageThresholdDays = 6;
        [SerializeField] private CityBuildingSystem cityBuildingSystem;

        public int CurrentDelinquentDays { get; private set; }
        public bool IsActionBlocked => CurrentDelinquentDays >= blockActionsThresholdDays;
        public bool IsSevere => CurrentDelinquentDays >= severeSabotageThresholdDays;

        public void Initialize(CityBuildingSystem city)
        {
            cityBuildingSystem = city;
        }

        public string Evaluate(int delinquentDays)
        {
            CurrentDelinquentDays = Mathf.Max(0, delinquentDays);
            if (!IsSevere || cityBuildingSystem == null)
            {
                return string.Empty;
            }

            return cityBuildingSystem.ApplyApeSabotage();
        }
    }
}
