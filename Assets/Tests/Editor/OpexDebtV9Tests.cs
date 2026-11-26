using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 K2 (Q15, §3.4 #6) — opex that cannot be paid becomes unpaidMaintenanceDebt, paid first the next day, saved, never negative.</summary>
    public class OpexDebtV9Tests
    {
        private GameObject ledgerGo, invGo, cityGo, dailyGo, financeGo, buildingGo, passiveGo;
        private LedgerSystem ledger;
        private InventorySystem inventory;
        private CityFinanceSystem finance;
        private BuildingSystem building;
        private PassiveIncomeSystem passive;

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
            buildingGo = new GameObject("building");
            passiveGo = new GameObject("passive");
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            finance = financeGo.AddComponent<CityFinanceSystem>();
            building = buildingGo.AddComponent<BuildingSystem>();
            passive = passiveGo.AddComponent<PassiveIncomeSystem>();
            ledger.SetStartingGold(0);
            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            finance.Initialize(ledger, city, daily);
            typeof(PassiveIncomeSystem).GetField("cityBuildingSystem", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(passive, city);
            passive.Initialize(ledger);

            inventory.AddItem("EC001", 1);
            Assert.IsTrue(building.TryPlaceFromInventory("EC001", Vector3.zero)); // +30 / −12 per day
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in new[] { ledgerGo, invGo, cityGo, dailyGo, financeGo, buildingGo, passiveGo })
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
        public void NotEnoughGold_OpexBecomesDebt_GoldNeverNegative()
        {
            DailySettlementCoordinator.Result r = DailySettlementCoordinator.Settle(1, passive, building, finance);

            Assert.AreEqual(0, ledger.Gold);
            Assert.AreEqual(12, r.opexUnpaidRecordedAsDebt);
            Assert.AreEqual(12, finance.UnpaidMaintenanceDebt);
        }

        [Test]
        public void NextDayWithGold_PaysDebtFirst_ThenNormalDay()
        {
            DailySettlementCoordinator.Settle(1, passive, building, finance);
            Assert.AreEqual(12, finance.UnpaidMaintenanceDebt);

            ledger.RecordIncome("seed", 100);
            DailySettlementCoordinator.Result r = DailySettlementCoordinator.Settle(2, passive, building, finance);

            Assert.IsTrue(r.debtPaidBeforeIncome);
            Assert.AreEqual(0, finance.UnpaidMaintenanceDebt);
            Assert.AreEqual(100 - 12 - 12, ledger.Gold, "yesterday's debt 12 + today's opex 12 (AFK day: no income)");
            int debtIdx = IndexOf("DebtPaydown");
            Assert.Less(debtIdx, IndexOf("Income"), "debt is paid before new income");
        }

        [Test]
        public void NotEnoughForWholeDebt_NothingHalfPaid()
        {
            DailySettlementCoordinator.Settle(1, passive, building, finance);
            DailySettlementCoordinator.Settle(2, passive, building, finance);
            Assert.AreEqual(24, finance.UnpaidMaintenanceDebt);

            ledger.RecordIncome("seed", 20); // < 24
            Assert.IsFalse(finance.TryPayUnpaidMaintenanceDebt());
            Assert.AreEqual(20, ledger.Gold);
            Assert.AreEqual(24, finance.UnpaidMaintenanceDebt);
        }

        [Test]
        public void Debt_SurvivesSaveLoad_AndIsNotChargedAgainOnReload()
        {
            DailySettlementCoordinator.Settle(1, passive, building, finance);
            var file = new GameSaveFile();
            finance.PopulateLoanFieldsForSave(file);
            EconomyV9SaveBridge.PopulateCaptureFields(file);
            Assert.AreEqual(12, file.loanUnpaidMaintenanceDebt);

            finance.RecordUnpaidOpexDebt(999); // runtime drift after the save
            finance.ApplyLoanFieldsFromSave(file);
            EconomyV9SaveBridge.ApplyFromSaveFile(file);
            Assert.AreEqual(12, finance.UnpaidMaintenanceDebt);

            Assert.IsFalse(DailySettlementCoordinator.Settle(1, passive, building, finance).settled, "same day after reload");
            Assert.AreEqual(12, finance.UnpaidMaintenanceDebt, "no second opex charge / debt for the reloaded day");
        }

        private static int IndexOf(string step)
        {
            for (int i = 0; i < DailySettlementCoordinator.LastOrder.Count; i++)
            {
                if (DailySettlementCoordinator.LastOrder[i] == step)
                {
                    return i;
                }
            }

            Assert.Fail("step missing: " + step);
            return -1;
        }

        private static void ResetSingleton(System.Type type)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
