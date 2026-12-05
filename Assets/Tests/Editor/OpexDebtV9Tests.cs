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

            // WT002: +0 income / -400 opex per day.
            //
            // This file used to place EC001 (+30 / -12) and settle an AFK day, because opex was
            // charged on every day while income was not. Since 2026-12-05 both sit behind the same
            // §25 gate, so opex is only charged on a day the player sold 150 gold or more - and on
            // such a day income is paid first, at step (2), before opex at step (3). EC001 earns
            // more than its upkeep, so it can no longer leave anything unpaid, and K2 would never
            // trigger here again.
            //
            // A building whose upkeep exceeds what it earns still can, which is what K2 is for.
            // WT002 is the clean one to use: zero income, and no runtime code references it at all,
            // so nothing else reacts to placing one.
            inventory.AddItem("WT002", 1);
            Assert.IsTrue(building.TryPlaceFromInventory("WT002", Vector3.zero));
        }

        /// <summary>
        /// Opex is only charged on a real play day. Every test here is about the day the upkeep
        /// cannot be paid, so open that gate without handing the ledger the proceeds: record the
        /// sale, then spend exactly it. The tracker counts income only, so the spend does not close
        /// the gate again. <see cref="DailySettlementCoordinator"/> resets the tally per settled day,
        /// so call this once per day under test.
        /// </summary>
        private void OpenTheRealPlayDayGate()
        {
            int threshold = ActivePlayDayTracker.ActiveDayIncomeThreshold;
            ledger.RecordIncome("MarketSell", threshold);
            Assert.IsTrue(ledger.TryRecordExpense("GateSaleProceeds", threshold));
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
            OpenTheRealPlayDayGate();

            DailySettlementCoordinator.Result r = DailySettlementCoordinator.Settle(1, passive, building, finance);

            Assert.AreEqual(0, ledger.Gold);
            Assert.AreEqual(400, r.opexUnpaidRecordedAsDebt);
            Assert.AreEqual(400, finance.UnpaidMaintenanceDebt);
        }

        [Test]
        public void NextDayWithGold_PaysDebtFirst_ThenNormalDay()
        {
            OpenTheRealPlayDayGate();
            DailySettlementCoordinator.Settle(1, passive, building, finance);
            Assert.AreEqual(400, finance.UnpaidMaintenanceDebt);

            ledger.RecordIncome("seed", 1000);
            OpenTheRealPlayDayGate();
            DailySettlementCoordinator.Result r = DailySettlementCoordinator.Settle(2, passive, building, finance);

            Assert.IsTrue(r.debtPaidBeforeIncome);
            Assert.AreEqual(0, finance.UnpaidMaintenanceDebt);
            Assert.AreEqual(1000 - 400 - 400, ledger.Gold, "yesterday's debt 400 + today's opex 400 (WT002 earns nothing)");
            int debtIdx = IndexOf("DebtPaydown");
            Assert.Less(debtIdx, IndexOf("Income"), "debt is paid before new income");
        }

        [Test]
        public void NotEnoughForWholeDebt_NothingHalfPaid()
        {
            OpenTheRealPlayDayGate();
            DailySettlementCoordinator.Settle(1, passive, building, finance);
            OpenTheRealPlayDayGate();
            DailySettlementCoordinator.Settle(2, passive, building, finance);
            Assert.AreEqual(800, finance.UnpaidMaintenanceDebt);

            ledger.RecordIncome("seed", 500); // < 800
            Assert.IsFalse(finance.TryPayUnpaidMaintenanceDebt());
            Assert.AreEqual(500, ledger.Gold);
            Assert.AreEqual(800, finance.UnpaidMaintenanceDebt);
        }

        [Test]
        public void Debt_SurvivesSaveLoad_AndIsNotChargedAgainOnReload()
        {
            OpenTheRealPlayDayGate();
            DailySettlementCoordinator.Settle(1, passive, building, finance);
            var file = new GameSaveFile();
            finance.PopulateLoanFieldsForSave(file);
            EconomyV9SaveBridge.PopulateCaptureFields(file);
            Assert.AreEqual(400, file.loanUnpaidMaintenanceDebt);

            finance.RecordUnpaidOpexDebt(999); // runtime drift after the save
            finance.ApplyLoanFieldsFromSave(file);
            EconomyV9SaveBridge.ApplyFromSaveFile(file);
            Assert.AreEqual(400, finance.UnpaidMaintenanceDebt);

            Assert.IsFalse(DailySettlementCoordinator.Settle(1, passive, building, finance).settled, "same day after reload");
            Assert.AreEqual(400, finance.UnpaidMaintenanceDebt, "no second opex charge / debt for the reloaded day");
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
