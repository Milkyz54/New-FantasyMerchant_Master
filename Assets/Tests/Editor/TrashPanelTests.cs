using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class TrashPanelTests
    {
        [SetUp]
        public void SetUp()
        {
            ResetInventoryInstance();
        }

        [TearDown]
        public void TearDown()
        {
            ResetInventoryInstance();
        }

        [Test]
        public void TryDiscardFromInventory_RemovesSelectedQuantity()
        {
            GameObject inventoryGo = new GameObject("Inventory");
            InventorySystem inventory = inventoryGo.AddComponent<InventorySystem>();
            inventory.Initialize();
            inventory.AddItem("TestTrashItem", 5);

            bool ok = TrashPanel.TryDiscardFromInventory("TestTrashItem", 3);

            Assert.IsTrue(ok);
            Assert.AreEqual(2, inventory.GetCount("TestTrashItem"));

            Object.DestroyImmediate(inventoryGo);
        }

        [Test]
        public void TryDiscardFromInventory_ReturnsFalse_WhenQuantityTooHigh()
        {
            GameObject inventoryGo = new GameObject("Inventory");
            InventorySystem inventory = inventoryGo.AddComponent<InventorySystem>();
            inventory.Initialize();
            inventory.AddItem("TestTrashItem", 1);

            bool ok = TrashPanel.TryDiscardFromInventory("TestTrashItem", 2);

            Assert.IsFalse(ok);
            Assert.AreEqual(1, inventory.GetCount("TestTrashItem"));

            Object.DestroyImmediate(inventoryGo);
        }

        private static void ResetInventoryInstance()
        {
            var property = typeof(InventorySystem).GetProperty("Instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            var setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
