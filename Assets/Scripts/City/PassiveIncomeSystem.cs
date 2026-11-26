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
        /// V9 J1 / K1 — daily BuildingDB income paid by DailySettlementCoordinator step 2 (real play days only):
        /// BuildingDB <c>incomePerDay</c> once per undamaged placed instance (AM007 = 81). Returns gold paid.
        /// Multipliers of §9.2 (tier/happiness/service/delinquency) are not applied yet — VERIFY.
        /// </summary>
        public int TickBuildingDbDailyIncome(BuildingSystem buildings)
        {
            if (ledger == null || buildings == null)
            {
                return 0;
            }

            if (CityScoreManager.Instance != null && CityScoreManager.Instance.BlocksProduction())
            {
                return 0;
            }

            BuildingDataCatalog.EnsureLoaded();
            int total = 0;
            int am007 = 0;
            System.Collections.Generic.IReadOnlyList<BuildingSystem.PlacedBuilding> placed = buildings.GetPlacedBuildings();
            for (int i = 0; i < placed.Count; i++)
            {
                BuildingSystem.PlacedBuilding p = placed[i];
                if (p == null || p.isDamaged
                    || !BuildingDataCatalog.TryGetBuilding(p.buildingId, out BuildingEntryJson def)
                    || def == null || def.incomePerDay <= 0)
                {
                    continue;
                }

                bool isAm007 = string.Equals(def.id, Am007NightIncomeWindowRules.BuildingId, System.StringComparison.OrdinalIgnoreCase);
                ledger.RecordIncome(isAm007 ? "Am007NightTheatre" : "BuildingIncome_" + def.id, def.incomePerDay);
                total += def.incomePerDay;
                if (isAm007)
                {
                    am007 += def.incomePerDay;
                }
            }

            if (am007 > 0)
            {
                Am007NightIncomeToastBridge.TryShow();
            }

            return total;
        }
    }
}
