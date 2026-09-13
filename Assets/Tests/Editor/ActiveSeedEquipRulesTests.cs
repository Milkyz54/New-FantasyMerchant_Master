using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>C-1: plantable seed detection + active seed selection store.</summary>
    public sealed class ActiveSeedEquipRulesTests
    {
        [Test]
        public void IsPlantableSeed_TrueForCropDataRegistry()
        {
            CropCatalog.EnsureLoaded();
            Assert.IsTrue(ActiveSeedEquipRules.IsPlantableSeed("TomatoSeed"));
            Assert.IsTrue(ActiveSeedEquipRules.IsPlantableSeed("tomatoseed"));
        }

        [Test]
        public void IsPlantableSeed_FalseForNonSeeds()
        {
            Assert.IsFalse(ActiveSeedEquipRules.IsPlantableSeed("Hoe"));
            Assert.IsFalse(ActiveSeedEquipRules.IsPlantableSeed("Tomato"));
            Assert.IsFalse(ActiveSeedEquipRules.IsPlantableSeed(""));
            Assert.IsFalse(ActiveSeedEquipRules.IsPlantableSeed(null));
        }

        [Test]
        public void ActiveSeedStore_SetAndQuery()
        {
            ActiveSeedStore.ResetForTests();
            Assert.IsTrue(string.IsNullOrEmpty(ActiveSeedStore.EquippedSeedId));

            ActiveSeedStore.SetEquipped("TomatoSeed");
            Assert.AreEqual("TomatoSeed", ActiveSeedStore.EquippedSeedId);
            Assert.IsTrue(ActiveSeedStore.IsEquipped("tomatoseed"));
            Assert.IsFalse(ActiveSeedStore.IsEquipped("CucumberSeed"));
        }

        [Test]
        public void ActiveSeedStore_ClearUnequips()
        {
            ActiveSeedStore.ResetForTests();
            ActiveSeedStore.SetEquipped("GrassSeed");
            ActiveSeedStore.Clear();
            Assert.IsTrue(string.IsNullOrEmpty(ActiveSeedStore.EquippedSeedId));
            Assert.IsFalse(ActiveSeedStore.IsEquipped("GrassSeed"));
        }
    }
}
