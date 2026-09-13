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
            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));
            delinquency.Initialize(city);
            delinquency.RegisterLoan();

            delinquency.Evaluate(3);
            string sabotaged = CommercialPadApeSabotageBridge.TryApply(city);
            Assert.AreEqual("AMUSEMENT_PARK", sabotaged);
            Assert.IsTrue(city.IsBuildingDamaged(sabotaged));

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(inventoryGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(delinquencyGo);
        }
    }
}
