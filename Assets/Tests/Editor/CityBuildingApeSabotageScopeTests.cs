using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class CityBuildingApeSabotageScopeTests
    {
        [Test]
        public void ApplyApeSabotage_OnlyHitsCommercialPadBuilding()
        {
            var ledgerGo = new GameObject("ledger");
            var inventoryGo = new GameObject("inventory");
            var cityGo = new GameObject("city");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = inventoryGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();

            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 2);
            city.Initialize(ledger, inventory);
            Assert.IsTrue(city.Unlock("AMUSEMENT_PARK", "HEART_T1"));
            Assert.IsTrue(city.Unlock("WATCH_TOWER", "HEART_T1"));

            string sabotaged = city.ApplyApeSabotage();
            Assert.AreEqual("AMUSEMENT_PARK", sabotaged);
            Assert.IsTrue(city.IsBuildingDamaged("AMUSEMENT_PARK"));
            // V9 §21.2 (owner-approved expected-value change): Ape now damages every owned building at once.
            Assert.IsTrue(city.IsBuildingDamaged("WATCH_TOWER"));

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(inventoryGo);
            Object.DestroyImmediate(cityGo);
        }
    }
}
