using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class DelinquencySystemTests
    {
        [Test]
        public void SevereDelinquency_TriggersSabotage()
        {
            var ledgerGo = new GameObject("ledger");
            var inventoryGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var delinquencyGo = new GameObject("delinquency");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = inventoryGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var delinquency = delinquencyGo.AddComponent<DelinquencySystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            city.Initialize(ledger, inventory);
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(city.Unlock("AM001", "HEART_T1"));
            delinquency.Initialize(city);
            delinquency.RegisterLoan();

            string sabotaged = delinquency.Evaluate(7);
            Assert.IsFalse(string.IsNullOrWhiteSpace(sabotaged));
            Assert.IsTrue(city.IsBuildingDamaged(sabotaged));

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(inventoryGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(delinquencyGo);
        }
    }
}
