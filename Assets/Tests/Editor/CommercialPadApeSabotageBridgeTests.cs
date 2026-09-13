using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class CommercialPadApeSabotageBridgeTests
    {
        [Test]
        public void CollectCandidateBuildingIds_IncludesOnlyCommercialPadIds()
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
            Assert.IsTrue(city.Unlock("MARKET_HALL", "HEART_T1"));

            List<string> ids = CommercialPadApeSabotageBridge.CollectCandidateBuildingIds(city);
            Assert.Contains("AMUSEMENT_PARK", ids);
            Assert.Contains("MARKET_HALL", ids);
            Assert.AreEqual(2, ids.Count);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(inventoryGo);
            Object.DestroyImmediate(cityGo);
        }
    }
}
