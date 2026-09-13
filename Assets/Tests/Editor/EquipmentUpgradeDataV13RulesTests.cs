using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentUpgradeDataV13RulesTests
    {
        [Test]
        public void SchemaV3_MaxTier_Is10()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            Assert.IsTrue(EquipmentUpgradeDataV13Rules.UsesSchemaV3());
            Assert.AreEqual(10, EquipmentUpgradeDataV13Rules.GetMaxTier());
        }

        [Test]
        public void Common_WP_WR01_Step0_Cost50()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            Assert.AreEqual(50, EquipmentUpgradeDataV13Rules.GetUpgradeCostGold("WP-WR01", 0));
        }

        [Test]
        public void RiskTier_Step5_SuccessRate80Percent()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            Assert.IsTrue(EquipmentUpgradeDataV13Rules.IsRiskTier(5));
            Assert.AreEqual(0.8f, EquipmentUpgradeDataV13Rules.GetSuccessRate(5), 0.001f);
        }

        [Test]
        public void FailRegression_Step7_GoesTo6()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            Assert.AreEqual(6, EquipmentUpgradeDataV13Rules.GetTierAfterFailure(7));
        }
    }
}
