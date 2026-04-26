using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class MarketSystemTests
    {
        [Test]
        public void SellItem_RejectsOverflowingTransaction()
        {
            var marketGo = new GameObject("market");
            var inventoryGo = new GameObject("inventory");
            var ledgerGo = new GameObject("ledger");

            var market = marketGo.AddComponent<MarketSystem>();
            var inventory = inventoryGo.AddComponent<InventorySystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();

            inventory.Initialize();
            ledger.Initialize();
            inventory.AddItem("Turnip", int.MaxValue);
            market.Initialize(ledger, inventory);

            bool ok = market.SellItem("Turnip", int.MaxValue, 2);
            Assert.IsFalse(ok);
            Assert.AreEqual(0, ledger.Gold);

            Object.DestroyImmediate(marketGo);
            Object.DestroyImmediate(inventoryGo);
            Object.DestroyImmediate(ledgerGo);
        }
    }
}
