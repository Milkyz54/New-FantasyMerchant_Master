using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class BuildingCityBuffActiveDisplayRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            BuildingCityBuffP2RuntimeStore.ClearForTests();
        }

        [Test]
        public void BuildHeroSpecialBuffBlock_WithAtk_ShowsStarHeader()
        {
            BuildingCityBuffP2RuntimeStore.Set(new BuildingCityBuffTotals { AtkPercent = 16 });
            string block = BuildingCityBuffActiveDisplayRules.BuildHeroSpecialBuffBlock();
            Assert.IsTrue(block.Contains("★ City buffs"));
            Assert.IsTrue(block.Contains("ATK +16%"));
        }

        [Test]
        public void BuildDashboardBlock_WithTourism_ShowsVisitorsScale()
        {
            BuildingCityBuffP2RuntimeStore.Set(new BuildingCityBuffTotals { TourismPercent = 30 });
            string block = BuildingCityBuffActiveDisplayRules.BuildDashboardBlock();
            Assert.IsTrue(block.Contains("Tourism visitors"));
        }
    }
}
