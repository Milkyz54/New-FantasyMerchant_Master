using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmDecorationGridRulesTests
    {
        [Test]
        public void WorldToCell_RoundsToIntegerGrid()
        {
            Vector2Int a = FarmDecorationGridRules.WorldToCell(new Vector2(3.4f, -1.6f));
            Assert.AreEqual(3, a.x);
            Assert.AreEqual(-2, a.y);

            Vector2Int b = FarmDecorationGridRules.WorldToCell(new Vector2(2.6f, -2.4f));
            Assert.AreEqual(3, b.x);
            Assert.AreEqual(-2, b.y);
        }

        [Test]
        public void CellToWorldCenter_MatchesTillGrid()
        {
            Vector2Int cell = new Vector2Int(5, 1);
            Assert.AreEqual(new Vector2(5f, 1f), FarmDecorationGridRules.CellToWorldCenter(cell));
        }
    }

    public sealed class FarmDecorationPlacementRulesTests
    {
        [Test]
        public void IsFarmDecorationItemId_MatchesFarmDecoPrefix()
        {
            Assert.IsTrue(FarmDecorationPlacementRules.IsFarmDecorationItemId("FarmDecoSp01"));
            Assert.IsFalse(FarmDecorationPlacementRules.IsFarmDecorationItemId("Hoe"));
        }

        [Test]
        public void CanPlaceAt_BlocksOccupiedCell()
        {
            HashSet<Vector2Int> occupied = new HashSet<Vector2Int> { new Vector2Int(1, 1) };
            Assert.IsTrue(FarmDecorationPlacementRules.CanPlaceAt(
                "FarmDecoSp01",
                new Vector2Int(0, 0),
                occupied,
                sceneAllowed: true));
            Assert.IsFalse(FarmDecorationPlacementRules.CanPlaceAt(
                "FarmDecoSp01",
                new Vector2Int(1, 1),
                occupied,
                sceneAllowed: true));
        }

        [Test]
        public void CanPlaceAt_RequiresAllowedSceneFlag()
        {
            Assert.IsFalse(FarmDecorationPlacementRules.CanPlaceAt(
                "FarmDecoSp01",
                Vector2Int.zero,
                new HashSet<Vector2Int>(),
                sceneAllowed: false));
        }
    }

    public sealed class FarmDecorationSystemTests
    {
        private GameObject decoGo;
        private GameObject heroGo;
        private FarmDecorationSystem system;

        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            FarmDecorationTabInventoryBridge.ResetForTests();
            ClearSingleton(typeof(FarmDecorationSystem), "Instance");
            FarmDecorationSystem.AllowPlacementInAnySceneForTests = true;

            heroGo = new GameObject("HeroInventoryTest");
            heroGo.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();

            decoGo = new GameObject("FarmDecorationSystemTest");
            system = decoGo.AddComponent<FarmDecorationSystem>();
            AssignStaticInstance(typeof(FarmDecorationSystem), system);
        }

        [TearDown]
        public void TearDown()
        {
            FarmDecorationSystem.AllowPlacementInAnySceneForTests = false;
            ClearSingleton(typeof(FarmDecorationSystem), "Instance");
            ClearSingleton(typeof(HeroInventorySystem), "Instance");

            if (decoGo != null)
            {
                Object.DestroyImmediate(decoGo);
            }

            if (heroGo != null)
            {
                Object.DestroyImmediate(heroGo);
            }
        }

        [Test]
        public void TryPlaceDecoration_ConsumesTabInventoryAndOccupiesCell()
        {
            const string itemId = "FarmDecoSp01";
            FarmDecorationTabInventoryRules.Add(itemId, 1);

            Assert.IsTrue(system.TryPlaceDecoration(itemId, new Vector2(4f, -2f)));
            Assert.AreEqual(0, FarmDecorationTabInventoryRules.Count(itemId));
            Assert.AreEqual(1, system.GetPlacedEntries().Count);
            Assert.IsTrue(system.TryGetEntryAtCell(new Vector2Int(4, -2), out FarmDecorationPlacedEntry entry));
            Assert.AreEqual(itemId, entry.itemId);
        }

        [Test]
        public void TryPlaceDecoration_FailsWhenTabInventoryEmpty()
        {
            Assert.IsFalse(system.TryPlaceDecoration("FarmDecoSp01", Vector2.zero));
            Assert.AreEqual(0, system.GetPlacedEntries().Count);
        }

        [Test]
        public void TryPlaceDecoration_FailsWhenCellOccupied()
        {
            const string itemId = "FarmDecoSp01";
            FarmDecorationTabInventoryRules.Add(itemId, 2);

            Assert.IsTrue(system.TryPlaceDecoration(itemId, new Vector2(1f, 0f)));
            Assert.IsFalse(system.TryPlaceDecoration(itemId, new Vector2(1.2f, 0.1f)));
            Assert.AreEqual(1, FarmDecorationTabInventoryRules.Count(itemId));
            Assert.AreEqual(1, system.GetPlacedEntries().Count);
        }

        [Test]
        public void TryRemoveAtCell_ReturnsItemToTabInventory()
        {
            const string itemId = "FarmDecoWp01";
            FarmDecorationTabInventoryRules.Add(itemId, 1);
            Assert.IsTrue(system.TryPlaceDecoration(itemId, new Vector2(2f, 3f)));

            Assert.IsTrue(system.TryRemoveAtCell(new Vector2Int(2, 3)));
            Assert.AreEqual(0, system.GetPlacedEntries().Count);
            Assert.AreEqual(1, FarmDecorationTabInventoryRules.Count(itemId));
        }

        [Test]
        public void PendingPlacement_ClearsAfterSuccessfulPlace()
        {
            const string itemId = "FarmDecoLt01";
            FarmDecorationTabInventoryRules.Add(itemId, 1);

            system.SetPendingPlacementItem(itemId);
            Assert.IsTrue(system.HasPendingPlacementItem);
            Assert.IsTrue(system.TryPlacePendingAt(new Vector2(-1f, 0f)));
            Assert.IsFalse(system.HasPendingPlacementItem);
        }

        private static void AssignStaticInstance(System.Type type, object value)
        {
            PropertyInfo prop = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            prop?.SetValue(null, value);
        }

        private static void ClearSingleton(System.Type type, string propertyName)
        {
            PropertyInfo prop = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            prop?.SetValue(null, null);
        }
    }
}
