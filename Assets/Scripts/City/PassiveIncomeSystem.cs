using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    public class PassiveIncomeSystem : MonoBehaviour
    {
        [SerializeField] private CityBuildingSystem cityBuildingSystem;
        private ILedgerSystem ledger;

        public void Initialize(ILedgerSystem ledgerSystem)
        {
            ledger = ledgerSystem;
        }

        public void TickIncome()
        {
            if (ledger == null)
            {
                return;
            }

            if (CityScoreManager.Instance != null && CityScoreManager.Instance.BlocksProduction())
            {
                return;
            }

            if (cityBuildingSystem == null)
            {
                return;
            }

            float baseIncomeFromCsv = cityBuildingSystem.GetPassiveIncomePerDayFromCsv();
            if (baseIncomeFromCsv <= 0f)
            {
                return;
            }

            float delinquencyPenalty = cityBuildingSystem.GetDelinquencyPenaltyMultiplier();
            float cityMult = CityScoreManager.Instance != null ? CityScoreManager.Instance.GetPassiveIncomeMultiplier() : 1f;
            int income = Mathf.Max(
                0,
                Mathf.RoundToInt(baseIncomeFromCsv * delinquencyPenalty * cityMult));
            ledger.RecordIncome("PassiveIncome", income);
        }
    }
}
