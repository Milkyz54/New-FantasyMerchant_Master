using FantasyMerchant.City;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class CityBuildingSystemTests
    {
        [Test]
        public void Unlock_ConsumesRequiredHeartFromInventory()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            city.Initialize(ledger, inventory);

            bool ok = city.Unlock("BUILDING_A", "HEART_T1", sinkValue: 10);

            Assert.IsTrue(ok);
            Assert.AreEqual(0, inventory.GetCount("HEART_T1"));
            Assert.AreEqual(10, ledger.Gold);

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void Unlock_AmusementPark_ImprovesPassiveIncomeMultiplier()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T2", 1);
            city.Initialize(ledger, inventory);

            float before = city.GetPassiveIncomeMultiplier();
            bool ok = city.Unlock("AMUSEMENT_PARK", "HEART_T2");
            float after = city.GetPassiveIncomeMultiplier();

            Assert.IsTrue(ok);
            Assert.Greater(after, before);

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void BuildingBuffsCsv_WatchTower_ImprovesDefenseMultiplier()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");

            var city = cityGo.AddComponent<CityBuildingSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T2", 1);
            city.Initialize(ledger, inventory);

            SetField(city, "buildingBonusCsv", new TextAsset(
                "BuildingId,Tier,PassiveIncomeMultiplier,DefenseMultiplier\n" +
                "WATCH_TOWER,1,1.00,1.10\n" +
                "WATCH_TOWER,2,1.00,1.30\n"));
            city.Initialize(ledger, inventory);

            float before = city.GetDefenseMultiplier();
            bool ok = city.Unlock("WATCH_TOWER", "HEART_T2");
            float tier1 = city.GetDefenseMultiplier();
            bool tierUpdated = city.SetBuildingTier("WATCH_TOWER", 2);
            float tier2 = city.GetDefenseMultiplier();

            Assert.IsTrue(ok);
            Assert.Greater(tier1, before);
            Assert.IsTrue(tierUpdated);
            Assert.Greater(tier2, tier1);

            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
