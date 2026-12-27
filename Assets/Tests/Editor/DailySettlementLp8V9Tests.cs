using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 LP8 (§24.8) / I1 — single daily settlement: real-play-day check → income → opex → installment
    /// → overdue days → Ape, once per day index (guard persisted).
    /// </summary>
    public class DailySettlementLp8V9Tests
    {
        private GameObject ledgerGo, invGo, cityGo, dailyGo, financeGo, passiveGo, buildingGo, ownerGo;
        private LedgerSystem ledger;
        private InventorySystem inventory;
        private CityBuildingSystem city;
        private DailyCycleSystem daily;
        private CityFinanceSystem finance;
        private PassiveIncomeSystem passive;
        private BuildingSystem building;

        [SetUp]
        public void SetUp()
        {
            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
            foreach (BuildingSystem stray in Object.FindObjectsByType<BuildingSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(stray.gameObject);
            }

            ResetSingleton(typeof(BuildingSystem));
            ResetSingleton(typeof(InventorySystem));
            ResetSingleton(typeof(LedgerSystem));

            ledgerGo = new GameObject("ledger");
            invGo = new GameObject("inventory");
            cityGo = new GameObject("city");
            dailyGo = new GameObject("daily");
            financeGo = new GameObject("finance");
            passiveGo = new GameObject("passive");
            buildingGo = new GameObject("building");

            ledger = ledgerGo.AddComponent<LedgerSystem>();
            inventory = invGo.AddComponent<InventorySystem>();
            city = cityGo.AddComponent<CityBuildingSystem>();
            daily = dailyGo.AddComponent<DailyCycleSystem>();
            finance = financeGo.AddComponent<CityFinanceSystem>();
            passive = passiveGo.AddComponent<PassiveIncomeSystem>();
            building = buildingGo.AddComponent<BuildingSystem>();

            ledger.SetStartingGold(0);
            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            inventory.AddItem("HEART_T1", 1);
            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1")); // passive income + CSV maintenance
            SetField(passive, "cityBuildingSystem", city);
            passive.Initialize(ledger);

            SetField(finance, "loanPlansCsv", new TextAsset(
                "PlanId,Principal,InterestRate,TermDays,MissPenaltyRate\n" +
                "TEST_LOAN,100,0.00,10,0.10\n"));
            finance.Initialize(ledger, city, daily);
            finance.SetLoansEnabled(true);
            Assert.IsTrue(finance.TryTakeLoan("TEST_LOAN"));

            inventory.AddItem("SV001", 1);
            Assert.IsTrue(building.TryPlaceFromInventory("SV001", Vector3.zero)); // SV001: +15 / −6 per day (K1)
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in new[] { ledgerGo, invGo, cityGo, dailyGo, financeGo, passiveGo, buildingGo, ownerGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
        }

        [Test]
        public void Order_IsActiveCheck_Income_Opex_Installment_Overdue_Ape()
        {
            DailySettlementCoordinator.Settle(1, passive, building, finance);
            CollectionAssert.AreEqual(
                new[] { "ActiveDayCheck", "DebtPaydown", "Income", "Opex", "Installment", "OverdueDays", "ApeCheck", "ResetDailyTallies" },
                DailySettlementCoordinator.LastOrder);
        }

        [Test]
        public void Sawmill_OnlyWorksOnceOnAnActiveDay_InNormalSettlementOrder()
        {
            HeroInventorySystem.ClearInstanceForTests();
            var bag = invGo.AddComponent<HeroInventorySystem>();
            bag.RegisterInstanceForEditModeTests();
            try
            {
                bag.ClearAllBags();
                inventory.AddItem("PR001", 1);
                Assert.IsTrue(building.TryPlaceFromInventory("PR001", new Vector3(12f, 0f, 0f)));
                ledger.RecordIncome("seed", 10000);
                Assert.IsFalse(DailySettlementCoordinator.Settle(1, passive, building, finance).realPlayDay);
                Assert.AreEqual(0, bag.CountItem("HR000", "WoodLog"));
                ledger.RecordIncome("MarketSell", ActivePlayDayTracker.ActiveDayIncomeThreshold);
                var played = DailySettlementCoordinator.Settle(2, passive, building, finance);
                Assert.IsTrue(played.realPlayDay);
                Assert.AreEqual(3, played.goodsProduced);
                CollectionAssert.AreEqual(
                    new[] { "ActiveDayCheck", "DebtPaydown", "Income", "Opex", "Installment", "OverdueDays", "ApeCheck", "ResetDailyTallies" },
                    DailySettlementCoordinator.LastOrder);
                Assert.AreEqual(3, bag.CountItem("HR000", "WoodLog"));
                ledger.RecordIncome("MarketSell", ActivePlayDayTracker.ActiveDayIncomeThreshold);
                Assert.IsFalse(DailySettlementCoordinator.Settle(2, passive, building, finance).settled);
                Assert.AreEqual(3, bag.CountItem("HR000", "WoodLog"));
            }
            finally
            {
                HeroInventorySystem.ClearInstanceForTests();
                BuildingProduction.Forget();
            }
        }

        [Test]
        public void EnoughGold_PaysEverything_NoOverdue()
        {
            ledger.RecordIncome("seed", 10000);
            ledger.RecordIncome("MarketSell", 200); // real play day
            int debtBefore = finance.OutstandingLoanDebt;

            DailySettlementCoordinator.Result r = DailySettlementCoordinator.Settle(1, passive, building, finance);

            Assert.IsTrue(r.settled);
            Assert.IsTrue(r.realPlayDay);
            Assert.AreEqual(6, r.opexCharged); // SV001 opexPerDay (K1)
            Assert.AreEqual(debtBefore - 10, finance.OutstandingLoanDebt);
            Assert.AreEqual(0, finance.DelinquentDays);
        }

        [Test]
        public void NotEnoughGoldForInstallment_OverduePlusOne_GoldNeverNegative()
        {
            ClearCityMaintenance();
            Assert.IsTrue(ledger.TryRecordExpense("drain", ledger.Gold));

            DailySettlementCoordinator.Settle(1, passive, building, finance);

            Assert.AreEqual(0, ledger.Gold);
            Assert.AreEqual(1, finance.DelinquentDays);
            Assert.AreEqual(6, finance.UnpaidMaintenanceDebt, "K2: unpaid SV001 opex recorded as debt");
        }

        [Test]
        public void AfkDay_NoIncome_ButOpexCharged()
        {
            ledger.RecordIncome("seed", 10000);

            // Active day
            ledger.RecordIncome("MarketSell", 200);
            int beforeActive = ledger.Gold;
            DailySettlementCoordinator.Settle(1, passive, building, finance);
            int activeDelta = ledger.Gold - beforeActive;

            // AFK day (no active income)
            int beforeAfk = ledger.Gold;
            DailySettlementCoordinator.Result afk = DailySettlementCoordinator.Settle(2, passive, building, finance);
            int afkDelta = ledger.Gold - beforeAfk;

            Assert.IsFalse(afk.realPlayDay);
            Assert.Greater(afk.opexCharged, 0, "AFK still pays opex");
            Assert.Greater(activeDelta, afkDelta, "active day received building income, AFK day did not");
        }

        [Test]
        public void DebtFullyPaid_ResetsOverdueDays()
        {
            ClearCityMaintenance();
            Assert.IsTrue(ledger.TryRecordExpense("drain", ledger.Gold));
            DailySettlementCoordinator.Settle(1, passive, building, finance);
            DailySettlementCoordinator.Settle(2, passive, building, finance);
            Assert.AreEqual(2, finance.DelinquentDays);

            ledger.RecordIncome("seed", 10000);
            Assert.IsTrue(finance.TryPayUnpaidMaintenanceDebt(), "K2: unpaid opex from the 2 dry days");
            Assert.IsTrue(finance.TryRepayOutstandingDebt(finance.OutstandingLoanDebt));

            Assert.IsFalse(finance.HasActiveLoan);
            Assert.AreEqual(0, finance.UnpaidMaintenanceDebt);
            Assert.AreEqual(0, finance.DelinquentDays, "full payoff resets overdue days (was −1 per payment)");
        }

        [Test]
        public void SameDayIndex_SettlesOnce_EvenAfterLoadingSaveMidDay()
        {
            ledger.RecordIncome("seed", 10000);
            DailySettlementCoordinator.Settle(1, passive, building, finance);

            ledger.RecordIncome("MarketSell", 120); // mid-day of day 1→2 period
            var file = new GameSaveFile();
            EconomyV9SaveBridge.PopulateCaptureFields(file);
            Assert.AreEqual(1, file.settlementLastDayIndex);
            Assert.AreEqual(120, file.activeIncomeToday);

            int gold = ledger.Gold;
            Assert.IsFalse(DailySettlementCoordinator.Settle(1, passive, building, finance).settled, "replayed day ignored");
            Assert.AreEqual(gold, ledger.Gold);

            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
            EconomyV9SaveBridge.ApplyFromSaveFile(file);

            Assert.AreEqual(1, DailySettlementCoordinator.LastSettledDayIndex);
            Assert.AreEqual(120, ActivePlayDayTracker.ActiveIncomeToday);
            Assert.IsFalse(DailySettlementCoordinator.Settle(1, passive, building, finance).settled);
            Assert.AreEqual(gold, ledger.Gold, "load mid-day must not charge again");
            Assert.IsTrue(DailySettlementCoordinator.Settle(2, passive, building, finance).settled);
        }

        [Test]
        public void LegacySave_WithoutEconomyFields_UsesSafeDefaults()
        {
            DailySettlementCoordinator.Settle(5, passive, building, finance);
            GameSaveFile legacy = JsonUtility.FromJson<GameSaveFile>("{\"saveDataVersion\":1,\"gold\":0}");
            Assert.IsFalse(legacy.hasEconomyV9State);
            Assert.AreEqual(-1, legacy.settlementLastDayIndex);

            EconomyV9SaveBridge.ApplyFromSaveFile(legacy);

            Assert.AreEqual(-1, DailySettlementCoordinator.LastSettledDayIndex);
            Assert.AreEqual(0, ActivePlayDayTracker.ActiveIncomeToday);
        }

        [Test]
        public void WhenCoordinatorActive_FinanceDoesNotSelfTickOnDayAdvance()
        {
            Assert.IsTrue(ledger.TryRecordExpense("drain", ledger.Gold));
            ownerGo = new GameObject("owner");
            DailySettlementCoordinator.Register(ownerGo);
            daily.AdvanceDay();
            Assert.AreEqual(0, finance.DelinquentDays, "finance tick must come only from the coordinator");

            DailySettlementCoordinator.Unregister(ownerGo);
            daily.AdvanceDay();
            Assert.GreaterOrEqual(finance.DelinquentDays, 1, "without coordinator the legacy self-tick still works");
        }

        private void ClearCityMaintenance()
        {
            FieldInfo field = typeof(CityBuildingSystem).GetField("buildingMaintenance", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field);
            field.SetValue(city, System.Activator.CreateInstance(field.FieldType));
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, fieldName);
            field.SetValue(target, value);
        }

        private static void ResetSingleton(System.Type type)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
