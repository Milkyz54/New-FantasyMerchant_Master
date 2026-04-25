using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class ItemSinkSystemTests
    {
        [Test]
        public void ConsumeForSink_RemovesItem_AndRecordsSinkValue()
        {
            var sinkGo = new GameObject("sink");
            var ledgerGo = new GameObject("ledger");
            var inventoryGo = new GameObject("inventory");

            var sink = sinkGo.AddComponent<ItemSinkSystem>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = inventoryGo.AddComponent<InventorySystem>();
            ledger.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 2);
            sink.Initialize(ledger, inventory);

            bool ok = sink.ConsumeForSink("HEART_T1", 1, 25, "UnlockSink");

            Assert.IsTrue(ok);
            Assert.AreEqual(1, inventory.GetCount("HEART_T1"));
            Assert.AreEqual(25, ledger.Gold);

            Object.DestroyImmediate(sinkGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(inventoryGo);
        }
    }
}
