using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmEnhancementD6RulesTests
    {
        private GameObject decoGo;
        private FarmDecorationSystem system;

        [SetUp]
        public void SetUp()
        {
            ClearSingleton(typeof(FarmDecorationSystem), "Instance");
            FarmDecorationSystem.AllowPlacementInAnySceneForTests = true;
            FarmDecorationTabInventoryBridge.ResetForTests();

            decoGo = new GameObject("FarmDecorationSystemD6Test");
            system = decoGo.AddComponent<FarmDecorationSystem>();
            AssignStaticInstance(typeof(FarmDecorationSystem), system);
        }

        [TearDown]
        public void TearDown()
        {
            FarmDecorationSystem.AllowPlacementInAnySceneForTests = false;
            FarmDecorationTabInventoryBridge.ResetForTests();
            ClearSingleton(typeof(FarmDecorationSystem), "Instance");

            if (decoGo != null)
            {
                Object.DestroyImmediate(decoGo);
                decoGo = null;
            }

            system = null;
        }

        [Test]
        public void SaveBridge_RoundTripsPlacedDecorationsAndTabInventory()
        {
            FarmDecorationTabInventoryBridge.GrantPurchased("FarmDecoSp01", 2);
            var placed = new[]
            {
                new FarmDecorationPlacedEntry
                {
                    instanceGuid = "guid-lt-01",
                    itemId = "FarmDecoLt01",
                    cellX = 3,
                    cellY = -2,
                    rotation = 90
                }
            };
            system.ReplacePlacedEntriesForTests(placed);

            var file = new GameSaveFile();
            FarmDecorationSaveBridge.PopulateCaptureFields(file);

            system.ReplacePlacedEntriesForTests(null);
            FarmDecorationTabInventoryBridge.ResetForTests();
            Assert.AreEqual(0, system.GetPlacedEntries().Count);
            Assert.AreEqual(0, FarmDecorationTabInventoryBridge.CountOwned("FarmDecoSp01"));

            FarmDecorationSaveBridge.ApplyFromSaveFile(file);

            Assert.AreEqual(1, system.GetPlacedEntries().Count);
            Assert.AreEqual("FarmDecoLt01", system.GetPlacedEntries()[0].itemId);
            Assert.AreEqual(3, system.GetPlacedEntries()[0].cellX);
            Assert.AreEqual(2, FarmDecorationTabInventoryBridge.CountOwned("FarmDecoSp01"));
        }

        [Test]
        public void SaveBridge_EmptySaveClearsRuntimeState()
        {
            system.ReplacePlacedEntriesForTests(new[]
            {
                new FarmDecorationPlacedEntry
                {
                    instanceGuid = "guid-wp-01",
                    itemId = "FarmDecoWp01",
                    cellX = 0,
                    cellY = 0,
                    rotation = 0
                }
            });
            FarmDecorationTabInventoryBridge.GrantPurchased("FarmDecoWp01", 1);

            FarmDecorationSaveBridge.ApplyFromSaveFile(new GameSaveFile());

            Assert.AreEqual(0, system.GetPlacedEntries().Count);
            Assert.AreEqual(0, FarmDecorationTabInventoryBridge.CountOwned("FarmDecoWp01"));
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