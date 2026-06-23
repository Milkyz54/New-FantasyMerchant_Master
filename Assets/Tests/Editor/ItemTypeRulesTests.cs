using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-PF-4: ItemType + FarmToolSubType enums and category resolution.</summary>
    public sealed class ItemTypeRulesTests
    {
        [Test]
        public void ResolveItemType_SeedAndFarmTool()
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem("TomatoSeed", out ItemDbEntry seed));
            Assert.AreEqual(ItemType.Seed, ItemTypeRules.ResolveItemType(seed));

            Assert.IsTrue(ItemDatabase.TryGetItem("Hoe", out ItemDbEntry hoe));
            Assert.AreEqual(ItemType.FarmTool, ItemTypeRules.ResolveItemType(hoe));
        }

        [Test]
        public void TryGetFarmToolSubType_KnownTools()
        {
            Assert.IsTrue(ItemTypeRules.TryGetFarmToolSubType("Hoe", out FarmToolSubType hoe));
            Assert.AreEqual(FarmToolSubType.Hoe, hoe);

            Assert.IsTrue(ItemTypeRules.TryGetFarmToolSubType("WateringCan", out FarmToolSubType can));
            Assert.AreEqual(FarmToolSubType.WateringCan, can);

            Assert.IsFalse(ItemTypeRules.TryGetFarmToolSubType("TomatoSeed", out _));
        }
    }
}
