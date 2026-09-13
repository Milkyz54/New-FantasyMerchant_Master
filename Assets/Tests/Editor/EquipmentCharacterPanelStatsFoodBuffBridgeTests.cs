using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentCharacterPanelStatsFoodBuffBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            FoodBuffRuntimeBridge.ClearForTests();
        }

        [Test]
        public void BuildStatusLine_WithActiveBuff_UsesMultipleLines()
        {
            FoodBuffRuntimeBridge.ApplyFoodBuffs("WarriorMeal");
            string block = FoodBuffRuntimeBridge.BuildStatusLineEnglish();
            Assert.IsTrue(block.Contains("Food buffs:"));
            Assert.IsTrue(block.Contains("ATK"));
            Assert.IsTrue(block.Contains("DEF"));
            Assert.IsTrue(block.Contains("\n"));
        }
    }
}
