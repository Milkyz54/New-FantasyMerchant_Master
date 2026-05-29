using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentUpgradeRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
        }

        [Test]
        public void GetUpgradeCostGold_Tier0_Returns50()
        {
            Assert.AreEqual(50, EquipmentUpgradeRules.GetUpgradeCostGold(0));
        }

        [Test]
        public void CanUpgrade_AtMaxTier_ReturnsFalse()
        {
            Assert.IsFalse(EquipmentUpgradeRules.CanUpgrade(10));
        }

        [Test]
        public void ComputeAttackBonus_Tier1_SteelSwordBase15_Returns17()
        {
            int scaled = EquipmentUpgradeRules.ComputeAttackBonus(15, 1);
            Assert.AreEqual(17, scaled);
        }

        [Test]
        public void FormatDisplayName_Tier2_AppendsSuffix()
        {
            Assert.AreEqual("Steel Sword +2", EquipmentUpgradeRules.FormatDisplayName("Steel Sword", 2));
        }
    }
}
