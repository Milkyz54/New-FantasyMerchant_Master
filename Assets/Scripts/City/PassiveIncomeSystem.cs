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
            // V9 J1: the AM007 night ×1.5 is already inside its flat daily 81 (TickBuildingDbDailyIncome);
            // no second night multiplier on the CSV passive tick.
            int income = scaledBase;
            ledger.RecordIncome("PassiveIncome", income);
        }

        /// <summary>
        /// V9 J1 — daily BuildingDB income paid by DailySettlementCoordinator step 2 (real play days only):
        /// AM007 = 81 per undamaged copy. Returns gold paid.
        /// </summary>
        public int TickBuildingDbDailyIncome(BuildingSystem buildings)
        {
            if (ledger == null)
            {
                return 0;
            }

            if (CityScoreManager.Instance != null && CityScoreManager.Instance.BlocksProduction())
            {
                return 0;
            }

            int am007 = Am007DailyIncomeRules.ComputeDailyIncome(Am007DailyIncomeRules.CountUndamagedPlaced(buildings));
            if (am007 > 0)
            {
                ledger.RecordIncome("Am007NightTheatre", am007);
                Am007NightIncomeToastBridge.TryShow();
            }

            return am007;
        }
    }
}
