using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    public class PassiveIncomeSystem : MonoBehaviour
    {
        [SerializeField] private int incomePerTick = 10;
        [SerializeField] private int incomeTier = 1;
        [SerializeField] private CityBuildingSystem cityBuildingSystem;
        private ILedgerSystem ledger;

        public void Initialize(ILedgerSystem ledgerSystem)
        {
            ledger = ledgerSystem;
            if (cityBuildingSystem == null)
            {
                cityBuildingSystem = FindAnyObjectByType<CityBuildingSystem>();
            }
        }

        public void SetTier(int tier)
        {
            incomeTier = Mathf.Max(1, tier);
        }

        public void TickIncome()
        {
            if (ledger == null)
            {
                return;
            }

            float cityMultiplier = cityBuildingSystem != null ? cityBuildingSystem.GetPassiveIncomeMultiplier() : 1f;
            float delinquencyPenalty = cityBuildingSystem != null ? cityBuildingSystem.GetDelinquencyPenaltyMultiplier() : 1f;
            int income = Mathf.Max(0, Mathf.RoundToInt(incomePerTick * incomeTier * cityMultiplier * delinquencyPenalty));
            ledger.RecordIncome("PassiveIncome", income);
        }
    }
}
