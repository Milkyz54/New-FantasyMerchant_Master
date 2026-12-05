using FantasyMerchant.City;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 K1 (C10, §9.3–9.4) — BuildingDB incomePerDay / opexPerDay read once per day (no ×24 of hourly data).</summary>
    public class BuildingDailyIncomeOpexV9Tests
    {
        private GameObject ledgerGo, invGo, buildingGo, passiveGo, cityGo;
        private LedgerSystem ledger;
        private InventorySystem inventory;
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
            buildingGo = new GameObject("building");
            passiveGo = new GameObject("passive");
            cityGo = new GameObject("city");
            ledger = ledgerGo.AddComponent<LedgerSystem>();
            inventory = invGo.AddComponent<InventorySystem>();
            building = buildingGo.AddComponent<BuildingSystem>();
            passive = passiveGo.AddComponent<PassiveIncomeSystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            ledger.SetStartingGold(0);
            ledger.Initialize();
            inventory.Initialize();
            city.Initialize(ledger, inventory);
            typeof(PassiveIncomeSystem).GetField("cityBuildingSystem", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(passive, city);
            passive.Initialize(ledger);
            ledger.RecordIncome("seed", 10000);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in new[] { ledgerGo, invGo, buildingGo, passiveGo, cityGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
        }

        [TestCase("EC001", 30, 12)]
        [TestCase("SV001", 15, 6)]
        [TestCase("AM006", 160, 64)]
        [TestCase("AM007", 81, 32)]
        [TestCase("RS001", 200, 80)]
        [TestCase("RS003", 1800, 720)]
        // V9 §9.4 said these earn nothing because their payoff is the material they make.
        // Nothing makes it: PR001-003 and WT001 appear in no runtime code at all, so buying one
        // was pure loss. Owner decision 2026-12-05 - give them 70% of the §9.3 rate, which lands
        // payback at 22-28 days against 16-21 for a building that only earns.
        [TestCase("PR001", 14, 6)]
        [TestCase("PR002", 27, 10)]
        [TestCase("PR003", 49, 20)]
        // AF001 keeps 0: the pen is wired to AnimalFarmSystem and already pays in produce.
        [TestCase("AF001", 0, 24)]
        [TestCase("RD001", 0, 0)]
        [TestCase("WT001", 33, 10)]   // opex Q17: floor(2% × 500); income per the 2026-12-05 decision
        [TestCase("WT002", 0, 400)]   // Q17
        [TestCase("WT003", 0, 1000)]  // Q17
        [TestCase("UT001", 0, 0)]     // Q17: UT stays 0
        public void BuildingDb_HasPerDayColumns_FromSection93And94(string id, int income, int opex)
        {
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson def), id);
            Assert.AreEqual(income, def.incomePerDay, id + " incomePerDay");
            Assert.AreEqual(opex, def.opexPerDay, id + " opexPerDay");
        }

        [Test]
        public void Am007_DbIncome_MatchesDailyRule81()
        {
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("AM007", out BuildingEntryJson def));
            Assert.AreEqual(Am007DailyIncomeRules.DailyIncomePerCopy, def.incomePerDay);
        }

        [TestCase("EC001", 30, 12)]
        [TestCase("AM007", 81, 32)]
        public void RealPlayDay_OneDay_IsPlusIncomeMinusOpex(string id, int income, int opex)
        {
            Place(id);
            ledger.RecordIncome("MarketSell", 150);
            int before = ledger.Gold;

            DailySettlementCoordinator.Settle(1, passive, building, null);

            Assert.AreEqual(before + income - opex, ledger.Gold);
        }

        [Test]
        public void NotRealPlayDay_NoIncome_AndNoOpexEither()
        {
            Place("EC001");
            int before = ledger.Gold;

            DailySettlementCoordinator.Result r = DailySettlementCoordinator.Settle(1, passive, building, null);

            Assert.IsFalse(r.realPlayDay);

            // Owner decision 2026-12-05: opex follows the same §25 gate as income. It used to be
            // charged here, which made a day under the threshold pure loss - the owner's own session
            // went 5,000 to 27 gold in three days buying the opening set without selling anything.
            Assert.AreEqual(0, r.opexCharged);
            Assert.AreEqual(before, ledger.Gold);
        }

        [Test]
        public void DamagedBuilding_NoIncome_NoOpex()
        {
            string guid = Place("EC001");
            building.SetPlacedDamaged(guid, true);
            ledger.RecordIncome("MarketSell", 150);
            int before = ledger.Gold;

            DailySettlementCoordinator.Settle(1, passive, building, null);

            Assert.AreEqual(before, ledger.Gold);
        }

        private string Place(string id)
        {
            inventory.AddItem(id, 1);
            int index = building.GetPlacedBuildings().Count;
            Assert.IsTrue(building.TryPlaceFromInventory(id, new Vector3(index * 6f, 0f, 0f)), id);
            return building.GetPlacedBuildings()[index].instanceGuid;
        }

        private static void ResetSingleton(System.Type type)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
