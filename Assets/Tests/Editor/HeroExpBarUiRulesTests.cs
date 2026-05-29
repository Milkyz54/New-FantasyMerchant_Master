using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroExpBarUiRulesTests
    {
        [Test]
        public void FormatLevelLabel_Max_ShowsMax()
        {
            Assert.AreEqual("MAX", HeroExpBarUiRules.FormatLevelLabel(20, 20, true));
        }

        [Test]
        public void FormatLevelLabel_NotMax_ShowsLv()
        {
            Assert.AreEqual("Lv.5", HeroExpBarUiRules.FormatLevelLabel(5, 20, false));
        }

        [Test]
        public void BottomBarInsets_ArePositive()
        {
            Assert.Greater(HeroExpBarUiRules.BottomInsetPixels, 0f);
            Assert.Greater(HeroExpBarUiRules.SideInsetPixels, 0f);
        }

        [Test]
        public void FormatPercentSuffix_DelegatesToDetailRules()
        {
            Assert.AreEqual("MAX", HeroExpBarUiRules.FormatPercentSuffix(true, 1f));
            Assert.AreEqual("38%", HeroExpBarUiRules.FormatPercentSuffix(false, 0.384f));
        }
    }
}
