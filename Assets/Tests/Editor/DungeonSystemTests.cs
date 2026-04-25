using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class DungeonSystemTests
    {
        [Test]
        public void TryGrantItemDropsForCurrentFloor_AddsItems_WhenRateIsGuaranteed()
        {
            var dungeonGo = new GameObject("dungeon");
            var inventoryGo = new GameObject("inventory");

            var dungeon = dungeonGo.AddComponent<DungeonSystem>();
            var inventory = inventoryGo.AddComponent<InventorySystem>();
            inventory.Initialize();

            SetField(dungeon, "inventory", inventory);
            SetField(dungeon, "dungeonItemDropCsv", new TextAsset(
                "Floor,ItemId,MinAmount,MaxAmount,DropRate\n" +
                "1,TEST_LOOT,2,2,1.0\n"));
            dungeon.Initialize();
            dungeon.SetFloor(1);

            bool dropped = dungeon.TryGrantItemDropsForCurrentFloor();

            Assert.IsTrue(dropped);
            Assert.AreEqual(2, inventory.GetCount("TEST_LOOT"));

            Object.DestroyImmediate(dungeonGo);
            Object.DestroyImmediate(inventoryGo);
        }

        [Test]
        public void TryGrantItemDropsForCurrentFloor_DoesNotAddItems_WhenRateIsZero()
        {
            var dungeonGo = new GameObject("dungeon");
            var inventoryGo = new GameObject("inventory");

            var dungeon = dungeonGo.AddComponent<DungeonSystem>();
            var inventory = inventoryGo.AddComponent<InventorySystem>();
            inventory.Initialize();

            SetField(dungeon, "inventory", inventory);
            SetField(dungeon, "dungeonItemDropCsv", new TextAsset(
                "Floor,ItemId,MinAmount,MaxAmount,DropRate\n" +
                "1,TEST_LOOT,1,1,0.0\n"));
            dungeon.Initialize();
            dungeon.SetFloor(1);

            bool dropped = dungeon.TryGrantItemDropsForCurrentFloor();

            Assert.IsFalse(dropped);
            Assert.AreEqual(0, inventory.GetCount("TEST_LOOT"));

            Object.DestroyImmediate(dungeonGo);
            Object.DestroyImmediate(inventoryGo);
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
