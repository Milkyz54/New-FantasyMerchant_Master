using FantasyMerchant.Economy;
using FantasyMerchant.UI;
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
            int scaledBase = CityPassiveIncomeUtilityWaterBridge.ComputeDailyPassiveIncome(
                cityBuildingSystem,
                delinquencyPenalty,
                cityMult);
            int income = Am007NightPassiveIncomeBridge.ComputeAdjustedDailyIncome(
                cityBuildingSystem,
                delinquencyPenalty,
                cityMult,
                Am007NightPassiveIncomeBridge.ResolveCurrentHour());
            ledger.RecordIncome("PassiveIncome", income);
            if (income > scaledBase)
            {
                Am007NightIncomeToastBridge.TryShow();
            }
        }
    }
}
