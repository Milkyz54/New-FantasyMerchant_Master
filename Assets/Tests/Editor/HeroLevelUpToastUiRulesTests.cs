using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroLevelUpToastUiRulesTests
    {
        [Test]
        public void ShouldShowHeroLevelUpToast_FalseAtMax()
        {
            Assert.IsFalse(HeroLevelUpToastUiRules.ShouldShowHeroLevelUpToast(20, 20));
        }

        [Test]
        public void ShouldShowHeroLevelUpToast_TrueBelowMax()
        {
            Assert.IsTrue(HeroLevelUpToastUiRules.ShouldShowHeroLevelUpToast(5, 20));
        }

        [Test]
        public void FormatHeroLevelUp_IncludesNameAndLevel()
        {
            string text = HeroLevelUpToastUiRules.FormatHeroLevelUp("Merchant", 3);
            StringAssert.Contains("Merchant", text);
            StringAssert.Contains("Lv.3", text);
        }

        [Test]
        public void FormatSkillToasts_AreEnglishWithoutEmoji()
        {
            Assert.AreEqual("Farming Skill Lv.4", HeroLevelUpToastUiRules.FormatFarmingSkillLevelUp(4));
            Assert.AreEqual("Fishing Skill Lv.2", HeroLevelUpToastUiRules.FormatFishingSkillLevelUp(2));
        }

        [Test]
        public void ShouldShowSkillLevelUpToast_FalseAtMax()
        {
            int max = SkillProgressionRules.GetMaxLevel(SkillTrack.Farming);
            Assert.IsFalse(HeroLevelUpToastUiRules.ShouldShowSkillLevelUpToast(max, SkillTrack.Farming));
        }

        [Test]
        public void FormatMerchantLevelUp_IncludesLevel()
        {
            StringAssert.Contains("Merchant", HeroLevelUpToastUiRules.FormatMerchantLevelUp(5));
            StringAssert.Contains("Lv.5", HeroLevelUpToastUiRules.FormatMerchantLevelUp(5));
        }
    }
}
