using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WarehouseStoragePersistRulesTests
    {
        [Test]
        public void LivestockProducts_RemainInMerchantWarehouse()
        {
            Assert.IsTrue(WarehouseStoragePersistRules.ShouldRemainInMerchantWarehouse("ChickenEgg"));
            Assert.IsTrue(WarehouseStoragePersistRules.ShouldRemainInMerchantWarehouse("Milk"));
            Assert.IsTrue(WarehouseStoragePersistRules.ShouldRemainInMerchantWarehouse("Honey"));
        }

        [Test]
        public void NonLivestockProduct_ReturnsFalse()
        {
            Assert.IsFalse(WarehouseStoragePersistRules.ShouldRemainInMerchantWarehouse("StrawFeed"));
        }
    }

    public sealed class AnimalFeedHeldNotifyRulesTests
    {
        [Test]
        public void PreFeedHint_IsNonEmpty()
        {
            StringAssert.Contains("RMB", AnimalFeedReadinessRules.PreFeedHintEn);
        }
    }
}
