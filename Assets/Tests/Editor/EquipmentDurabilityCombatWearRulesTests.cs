using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentDurabilityCombatWearRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
        }

        [Test]
        public void GetWeaponAttackWear_DefaultsToOne()
        {
            Assert.GreaterOrEqual(EquipmentDurabilityCombatWearRules.GetWeaponAttackWear(), 1);
        }

        [Test]
        public void GetRingDecayIntervalSeconds_DefaultsTo600()
        {
            Assert.AreEqual(600, EquipmentDurabilityCombatWearRules.GetRingDecayIntervalSeconds());
        }
    }
}
