using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>FT-2b: which items are equippable farm tools + the active-tool selection store.</summary>
    public sealed class FarmToolEquipRulesTests
    {
        [Test]
        public void IsEquippableFarmTool_TrueForGatherTools()
        {
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool("Axe"));
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool("Shovel"));
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool("Sickle"));
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool("Hoe"));
        }

        [Test]
        public void IsEquippableFarmTool_IsCaseInsensitive()
        {
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool("axe"));
        }

        [Test]
        public void IsEquippableFarmTool_FalseForNonGatherTools()
        {
            Assert.IsFalse(FarmToolEquipRules.IsEquippableFarmTool("WateringCan"));
            Assert.IsFalse(FarmToolEquipRules.IsEquippableFarmTool("WoodLog"));
            Assert.IsFalse(FarmToolEquipRules.IsEquippableFarmTool(""));
            Assert.IsFalse(FarmToolEquipRules.IsEquippableFarmTool(null));
        }

        [Test]
        public void ActiveFarmToolStore_SetAndQuery()
        {
            ActiveFarmToolStore.ResetForTests();
            Assert.IsTrue(string.IsNullOrEmpty(ActiveFarmToolStore.EquippedToolId));

            ActiveFarmToolStore.SetEquipped("Axe");
            Assert.AreEqual("Axe", ActiveFarmToolStore.EquippedToolId);
            Assert.IsTrue(ActiveFarmToolStore.IsEquipped("axe"));
            Assert.IsFalse(ActiveFarmToolStore.IsEquipped("Shovel"));
        }

        [Test]
        public void ActiveFarmToolStore_ClearUnequips()
        {
            ActiveFarmToolStore.ResetForTests();
            ActiveFarmToolStore.SetEquipped("Hoe");
            ActiveFarmToolStore.Clear();
            Assert.IsTrue(string.IsNullOrEmpty(ActiveFarmToolStore.EquippedToolId));
            Assert.IsFalse(ActiveFarmToolStore.IsEquipped("Hoe"));
        }
    }
}
