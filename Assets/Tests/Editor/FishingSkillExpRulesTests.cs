using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingSkillExpRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void ResolveCatchExp_CommonFish_Returns5()
        {
            Assert.AreEqual(5, FishingSkillExpRules.ResolveCatchExp("fish_red", 1));
        }

        [Test]
        public void ResolveFishTypeId_LegendaryMapsCorrectly()
        {
            Assert.AreEqual("LegendaryFish", FishingSkillExpRules.ResolveFishTypeId("fish_dragon"));
        }
    }
}
