using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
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

        /// <summary>
        /// V9 §9.2 - finds the live CityBuildingSystem when the scene did not hand one over.
        ///
        /// <para>Main.unity has never filled this field: GameBootstrapper creates both systems with
        /// EnsureComponent and calls <c>Initialize(ledger)</c>, which carries no city reference, and the
        /// scene setup tool wires <c>bootstrapper.passiveIncome</c> without wiring this. So the field was
        /// null in every real session, which silently turned off the whole CSV passive path and pinned
        /// the §9.2 tier and delinquency factors at 1 - the city the player paid to upgrade, and the
        /// debt they let run, changed nothing about their income.</para>
        ///
        /// <para>Resolved here rather than in GameBootstrapper because that file is owner-locked, and
        /// AGENTS.md asks for fallbacks on missing scene references. Same shape EconomyDashboard already
        /// uses. Cached on first success; called once per day, so the search cost is irrelevant.</para>
        /// </summary>
        private CityBuildingSystem ResolveCityBuildingSystem()
        {
            if (cityBuildingSystem == null)
            {
                cityBuildingSystem = Object.FindFirstObjectByType<CityBuildingSystem>(
                    FindObjectsInactive.Include);
            }

            return cityBuildingSystem;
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

            if (ResolveCityBuildingSystem() == null)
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
        /// V9 J1 / K1 / §9.2 — daily BuildingDB income paid by DailySettlementCoordinator step 2 (real
        /// play days only): BuildingDB <c>incomePerDay</c> once per undamaged placed instance
        /// (AM007 = 81), scaled by the §9.2 multipliers. Returns gold paid.
        ///
        /// <para>The multipliers were missing until 2026-12-04, so the city tier the player paid to
        /// raise, and the mood of the townspeople, did nothing to what their own buildings earned.
        /// Every factor below is read from the system that already owns it — none is invented here,
        /// and the CSV passive path uses the same three of them.</para>
        /// </summary>
        public int TickBuildingDbDailyIncome(BuildingSystem buildings, int closingDay = -1)
        {
            if (ledger == null || buildings == null)
            {
                return 0;
            }

            if (CityScoreManager.Instance != null && CityScoreManager.Instance.BlocksProduction())
            {
                Debug.Log(
                    "[BuildingIncome] blocked - city sentiment "
                    + $"({CityScoreManager.Instance.GetLastSentimentScore():0}%) is in the Riot band, "
                    + "so no building is paid today.");
                return 0;
            }

            // V9 §9.2: read once per day, not per building - "แต่ละตัวคูณใช้ครั้งเดียว". Every one of
            // these falls back to 1 when its system is absent, so an unwired scene pays exactly what
            // it paid before this change rather than nothing.
            _ = ResolveCityBuildingSystem();
            float tierMultiplier = cityBuildingSystem != null
                ? cityBuildingSystem.GetPassiveIncomeMultiplier()
                : 1f;
            float happinessMultiplier = CityScoreManager.Instance != null
                ? CityScoreManager.Instance.GetPassiveIncomeMultiplier()
                : 1f;
            float residentialRevenue = UtilityUbServicesAccessBridge.GetResidentialRevenueMultiplier();
            float delinquencyFactor = cityBuildingSystem != null
                ? cityBuildingSystem.GetDelinquencyPenaltyMultiplier()
                : 1f;

            // V9 §9.2-DIAG: what each building is paid is not readable anywhere in game. The sleep
            // summary snapshots the ledger before settlement runs, so it always reads +0, and
            // "Income today" counts the SaveLoadSync entry a load writes for the whole balance. One
            // line a day, and only on a real play day, so it stays cheap to leave in.
            Debug.Log(
                $"[BuildingIncome] factors tier={tierMultiplier:0.00} happy={happinessMultiplier:0.00} "
                + $"water={residentialRevenue:0.00} debt={delinquencyFactor:0.00}");

            BuildingDataCatalog.EnsureLoaded();
            int total = 0;
            int am007 = 0;
            long gross = 0;
            var payouts = new System.Collections.Generic.List<(string id, int gold)>();
            var copies = new System.Collections.Generic.Dictionary<string, int>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var building in buildings.GetPlacedBuildings())
            {
                if (building == null || building.isDamaged || string.IsNullOrWhiteSpace(building.buildingId)) continue;
                copies.TryGetValue(building.buildingId, out int count);
                copies[building.buildingId] = count + 1;
            }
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

                // V9 §9.2: the water service scales residential revenue only, same as the CSV path.
                float serviceFactor = BuildingDbIncomeMultiplierRules.ResolveServiceFactor(
                    def.category, residentialRevenue);
                float combined = BuildingDbIncomeMultiplierRules.Combine(
                    tierMultiplier, happinessMultiplier, serviceFactor, delinquencyFactor);
                float bonus = BuildingSynergyRuntimeStore.IncomeBonus(p.instanceGuid);
                int paid = BuildingDbIncomeMultiplierRules.ApplyWithSynergy(def.incomePerDay, combined * LocalDemand(copies[p.buildingId]), bonus);
                if (paid <= 0) continue;
                payouts.Add((def.id, paid));
                gross += paid;
            }

            // Apply the city-wide curve once, after local demand and Synergy. Each
            // entry gets its proportional share, carrying the fractional gold forward.
            long budget = StormFlood.Adjust(DailyOutletRevenue(gross), closingDay);
            long carry = 0;
            foreach (var row in payouts)
            {
                long scaled = row.gold * budget + carry;
                int paid = (int)(scaled / gross);
                carry = scaled % gross;
                if (paid <= 0) continue;
                Debug.Log($"[BuildingIncome] {row.id} beforeCityDemand={row.gold} paid={paid}");
                bool isAm007 = string.Equals(row.id, Am007NightIncomeWindowRules.BuildingId, System.StringComparison.OrdinalIgnoreCase);
                ledger.RecordIncome(isAm007 ? "Am007NightTheatre" : "BuildingIncome_" + row.id, paid);
                total += paid;
                if (isAm007)
                {
                    am007 += paid;
                }
            }

            if (am007 > 0)
            {
                Am007NightIncomeToastBridge.TryShow();
            }

            return total;
        }
        // First 1,200 G (one mansion at base output) intact. Each further
        // two gold bring one extra gold. Never take money away for building more.
        public static long DailyOutletRevenue(long gross) =>
            gross <= 1200 ? System.Math.Max(0L, gross) : 1200 + (gross - 1200) / 2;

        // First three outlets earn full revenue. Share the remaining local demand evenly
        // so placement order and save/load cannot move a synergy onto a preferred outlet.
        public static float LocalDemand(int count) => count <= 3 ? 1f : .55f + 1.35f / count;
    }
}
