using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class CityFinanceSystemTests
    {
        [Test]
        public void TickDailyFinance_UnpaidMaintenance_IncreasesDelinquency()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            daily.Initialize();
            city.Initialize(ledger, inventory);
            SetField(city, "buildingMaintenanceCsv", new TextAsset(
                "BuildingId,Tier,DailyMaintenanceCost\n" +
                "AMUSEMENT_PARK,1,50\n"));
            city.Initialize(ledger, inventory);
            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));

            finance.Initialize(ledger, city, daily);
            finance.TickDailyFinance();

            Assert.Greater(finance.DelinquentDays, 0);
            Assert.Less(city.GetDelinquencyPenaltyMultiplier(), 1f);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
        }

        [Test]
        public void TryTakeLoan_DisbursesGold_AndCreatesOutstandingDebt()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            SetField(finance, "loanPlansCsv", new TextAsset(
                "PlanId,Principal,InterestRate,TermDays,MissPenaltyRate\n" +
                "TEST_LOAN,300,0.10,3,0.10\n"));
            finance.Initialize(ledger, city, daily);

            bool taken = finance.TryTakeLoan("TEST_LOAN");

            Assert.IsTrue(taken);
            Assert.GreaterOrEqual(ledger.Gold, 300);
            Assert.IsTrue(finance.HasActiveLoan);
            Assert.Greater(finance.OutstandingLoanDebt, 0);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
        }

        [Test]
        public void TryTakeLoanFromApeNpc_UsesSameLoanFlow()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            SetField(finance, "loanPlansCsv", new TextAsset(
                "PlanId,Principal,InterestRate,TermDays,MissPenaltyRate\n" +
                "APE_LOAN,150,0.05,3,0.10\n"));
            finance.Initialize(ledger, city, daily);

            bool taken = finance.TryTakeLoanFromApeNpc("APE_LOAN");

            Assert.IsTrue(taken);
            Assert.GreaterOrEqual(ledger.Gold, 150);
            Assert.IsTrue(finance.HasActiveLoan);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
        }

        [Test]
        public void DelinquentMoreThanThreeDays_TriggersApeSabotage()
        {
            // V9 §21.2 / owner Q1 (rev 63): Ape threshold is "> 3" overdue days (was "> 5").
            // Isolation: the Ape executor resolves BuildingSystem globally; remove leftovers from other tests.
            foreach (BuildingSystem stray in Object.FindObjectsByType<BuildingSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(stray.gameObject);
            }

            typeof(BuildingSystem).GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)
                ?.GetSetMethod(true)?.Invoke(null, new object[] { null });

            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            city.Initialize(ledger, inventory);
            daily.Initialize();
            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));

            SetField(city, "buildingMaintenanceCsv", new TextAsset(
                "BuildingId,Tier,DailyMaintenanceCost\n" +
                "AMUSEMENT_PARK,1,100\n"));
            city.Initialize(ledger, inventory);

            finance.Initialize(ledger, city, daily);
            for (int i = 0; i < 3; i++)
            {
                finance.TickDailyFinance();
            }

            Assert.AreEqual(3, finance.DelinquentDays);
            Assert.IsFalse(city.IsBuildingDamaged("AMUSEMENT_PARK"), "overdue 3 → no Ape yet");

            finance.TickDailyFinance();

            Assert.AreEqual(4, finance.DelinquentDays);
            Assert.IsTrue(city.IsBuildingDamaged("AMUSEMENT_PARK"), "overdue 4 (> 3) → Ape damages the only building");

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
        }

        [Test]
        public void TryRepayOutstandingDebt_ReducesDebt_AndCanCloseLoan()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            SetField(finance, "loanPlansCsv", new TextAsset(
                "PlanId,Principal,InterestRate,TermDays,MissPenaltyRate\n" +
                "PAYOFF_LOAN,100,0.00,2,0.10\n"));
            finance.Initialize(ledger, city, daily);
            Assert.IsTrue(finance.TryTakeLoan("PAYOFF_LOAN"));

            bool repaid = finance.TryRepayOutstandingDebt(1000);
            Assert.IsTrue(repaid);
            Assert.IsFalse(finance.HasActiveLoan);
            Assert.AreEqual(0, finance.OutstandingLoanDebt);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
