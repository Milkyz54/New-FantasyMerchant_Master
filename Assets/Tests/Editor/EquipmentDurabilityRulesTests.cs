using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentDurabilityRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroProgressionDataCatalog.EnsureLoaded();
        }

        [Test]
        public void ComputeDamagePercent_FullDurability_ReturnsZero()
        {
            Assert.AreEqual(0, EquipmentDurabilityRules.ComputeDamagePercent(100, 100));
        }

        [Test]
        public void TryGetRepairTier_MidDamage_ReturnsTier()
        {
            Assert.IsTrue(EquipmentDurabilityRules.TryGetRepairTier(40, out DurabilityRepairTierJson tier));
            Assert.IsNotNull(tier);
            Assert.Greater(tier.gold, 0);
        }
    }
}
