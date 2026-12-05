using FantasyMerchant.City;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 J1 / Q11 — AM007 = 81/day per undamaged copy, once per day, hourly payer off, no double night bonus.</summary>
    public class Am007DailyIncomeV9Tests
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
            FieldInfo cityField = typeof(PassiveIncomeSystem).GetField("cityBuildingSystem", BindingFlags.Instance | BindingFlags.NonPublic);
            cityField.SetValue(passive, city);
            passive.Initialize(ledger);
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

        [Test]
        public void DailyIncome_Is81_FromBase54TimesOnePointFive()
        {
            Assert.AreEqual(81, Am007DailyIncomeRules.DailyIncomePerCopy);
            Assert.AreEqual(Mathf.RoundToInt(Am007DailyIncomeRules.BaseDailyIncome * Am007NightIncomeWindowRules.NightIncomeMultiplier),
                Am007DailyIncomeRules.DailyIncomePerCopy);
            Assert.AreEqual(162, Am007DailyIncomeRules.ComputeDailyIncome(2));
            Assert.AreEqual(0, Am007DailyIncomeRules.ComputeDailyIncome(0));
        }

        [Test]
        public void HourlyPayout_IsDisabled()
        {
            Assert.IsFalse(Am007DailyIncomeRules.HourlyPayoutEnabled);
            var go = new GameObject("am007-hourly");
            try
            {
                PlaceAm007(2);
                var bridge = go.AddComponent<Am007NightPassiveIncomeHourTickBridge>();
                MethodInfo pay = typeof(Am007NightPassiveIncomeHourTickBridge).GetMethod("TryPayNightHour", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(pay);
                int before = ledger.Gold;
                pay.Invoke(bridge, new object[] { 20 });
                Assert.AreEqual(before, ledger.Gold, "no hourly AM007 income (would be 120×1.5 per hour)");
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void DailyTick_PaysPerUndamagedCopy_Once()
        {
            PlaceAm007(2);
            building.SetPlacedDamaged(building.GetPlacedBuildings()[0].instanceGuid, true);

            int paid = passive.TickBuildingDbDailyIncome(building);

            Assert.AreEqual(81, paid);
            Assert.AreEqual(81, ledger.Gold);
        }

        [Test]
        public void Settlement_PaysAm007OnlyOnRealPlayDay_AndOncePerDay()
        {
            PlaceAm007(1);
            ledger.RecordIncome("seed", 10000);
            int opexPerDay = 32; // AM007 opexPerDay (K1)

            int beforeAfk = ledger.Gold;
            DailySettlementCoordinator.Settle(1, passive, building, null);
            // Opex follows the same §25 gate as income since 2026-12-05, so an AFK day is a no-op.
            Assert.AreEqual(beforeAfk, ledger.Gold, "AFK: no AM007 income and no opex either");

            ledger.RecordIncome("MarketSell", 150);
            int beforeActive = ledger.Gold;
            DailySettlementCoordinator.Settle(2, passive, building, null);
            Assert.AreEqual(beforeActive + 81 - opexPerDay, ledger.Gold, "real play day: +81 once");

            int afterActive = ledger.Gold;
            DailySettlementCoordinator.Settle(2, passive, building, null);
            Assert.AreEqual(afterActive, ledger.Gold, "same day not paid twice");
        }

        private void PlaceAm007(int count)
        {
            for (int i = 0; i < count; i++)
            {
                inventory.AddItem("AM007", 1);
                Assert.IsTrue(building.TryPlaceFromInventory("AM007", new Vector3(i * 6f, 0f, 0f)));
            }
        }

        private static void ResetSingleton(System.Type type)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
