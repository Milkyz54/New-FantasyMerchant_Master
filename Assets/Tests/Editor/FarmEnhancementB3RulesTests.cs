using System.Reflection;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmEnhancementB3RulesTests
    {
        private GameObject decoGo;
        private FarmDecorationSystem system;

        [SetUp]
        public void SetUp()
        {
            ClearSingleton(typeof(FarmDecorationSystem), "Instance");
            FarmDecorationSystem.AllowPlacementInAnySceneForTests = true;
            FarmDecorationTabInventoryBridge.ResetForTests();

            decoGo = new GameObject("FarmDecorationSystemB3Test");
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
        public void CanAttemptRemove_BlocksInsideHouse()
        {
            Assert.IsFalse(FarmShovelDecorationRemoveRules.CanAttemptRemove(true, true));
        }

        [Test]
        public void ShouldBlockForUi_BlocksPendingPlacement()
        {
            Assert.IsTrue(FarmShovelDecorationRemoveRules.ShouldBlockForUi(false, false, true));
        }

        [Test]
        public void ShouldHandleRemoveClick_RequiresLmbDown()
        {
            Assert.IsTrue(FarmShovelDecorationRemoveRules.ShouldHandleRemoveClick(true, 0));
            Assert.IsFalse(FarmShovelDecorationRemoveRules.ShouldHandleRemoveClick(false, 0));
            Assert.IsFalse(FarmShovelDecorationRemoveRules.ShouldHandleRemoveClick(true, 1));
        }

        [Test]
        public void TryRemoveAtCell_StillReturnsItemToTabInventory()
        {
            const string itemId = "FarmDecoWp01";
            FarmDecorationTabInventoryRules.Add(itemId, 1);
            Assert.IsTrue(system.TryPlaceDecoration(itemId, new Vector2(2f, 3f)));

            Assert.IsTrue(system.TryRemoveAtCell(new Vector2Int(2, 3)));
            Assert.AreEqual(0, system.GetPlacedEntries().Count);
            Assert.AreEqual(1, FarmDecorationTabInventoryRules.Count(itemId));
        }

        [Test]
        public void ResolveOutcomeToast_ReturnsMessagesForBlockedOutcomes()
        {
            Assert.IsFalse(string.IsNullOrEmpty(
                FarmShovelDecorationRemoveRules.ResolveOutcomeToast(FarmGatherOutcome.NoTool)));
            Assert.IsFalse(string.IsNullOrEmpty(
                FarmShovelDecorationRemoveRules.ResolveOutcomeToast(FarmGatherOutcome.ToolBroken)));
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
