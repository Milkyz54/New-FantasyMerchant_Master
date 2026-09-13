using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmingSkillExpRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
        }

        [Test]
        public void ResolvePlantExp_GrowDays1_Returns3()
        {
            Assert.AreEqual(3, FarmingSkillExpRules.ResolvePlantExp("Tomato", 1, 1));
        }

        [Test]
        public void ResolveHarvestExp_MagicFruit_Returns40()
        {
            Assert.AreEqual(40, FarmingSkillExpRules.ResolveHarvestExp("MagicFruit", 8, 1));
        }

        [Test]
        public void ResolveHarvestExp_AtFarmingLv15_AppliesMultiplier()
        {
            int baseAt14 = FarmingSkillExpRules.ResolveHarvestExp("Tomato", 3, 14);
            int at15 = FarmingSkillExpRules.ResolveHarvestExp("Tomato", 3, 15);
            Assert.Greater(at15, baseAt14);
        }
    }
}
