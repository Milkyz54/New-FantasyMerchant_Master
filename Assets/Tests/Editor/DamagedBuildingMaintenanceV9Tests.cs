using FantasyMerchant.City;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 §21.3 (C03): a damaged building has no income and no daily maintenance until repaired.</summary>
    public class DamagedBuildingMaintenanceV9Tests
    {
        [Test]
        public void DamagedBuilding_IsExcludedFromDailyMaintenance_UntilRepaired()
        {
            var cityGo = new GameObject("city");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            try
            {
                var city = cityGo.AddComponent<CityBuildingSystem>();
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                var inventory = invGo.AddComponent<InventorySystem>();
                ledger.Initialize();
                inventory.Initialize();
                inventory.AddItem("HEART_T1", 2);

                SetField(city, "buildingMaintenanceCsv", new TextAsset(
                    "BuildingId,Tier,DailyMaintenanceCost\n" +
                    "AMUSEMENT_PARK,1,100\n" +
                    "WATCH_TOWER,1,40\n"));
                city.Initialize(ledger, inventory);
                Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));
                Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));
                Assert.AreEqual(140, city.GetDailyMaintenanceCost());

                Assert.IsTrue(city.MarkBuildingDamaged("AMUSEMENT_PARK"));
                Assert.AreEqual(40, city.GetDailyMaintenanceCost());
                Assert.AreEqual(0f, city.GetPassiveIncomeContribution("AMUSEMENT_PARK"));

                Assert.IsTrue(city.RepairDamagedBuilding("AMUSEMENT_PARK"));
                Assert.AreEqual(140, city.GetDailyMaintenanceCost());
            }
            finally
            {
                Object.DestroyImmediate(cityGo);
                Object.DestroyImmediate(ledgerGo);
                Object.DestroyImmediate(invGo);
            }
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, fieldName);
            field.SetValue(target, value);
        }
    }
}
