using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroDetailPanelUiRulesTests
    {
        [Test]
        public void FormatPercentLabel_MaxLevel_ShowsMax()
        {
            Assert.AreEqual("MAX", HeroDetailPanelUiRules.FormatPercentLabel(true, 1f));
        }

        [Test]
        public void FormatPercentLabel_MidProgress_RoundsDown()
        {
            Assert.AreEqual("62%", HeroDetailPanelUiRules.FormatPercentLabel(false, 0.625f));
        }

        [Test]
        public void FormatExpLine_MaxLevel_IsEmpty()
        {
            Assert.AreEqual(string.Empty, HeroDetailPanelUiRules.FormatExpLine(HeroDetailBarKind.HeroLevel, true, 0, 0));
        }

        [Test]
        public void FormatExpLine_HeroLevel_IncludesMonsterKillsNote()
        {
            string line = HeroDetailPanelUiRules.FormatExpLine(HeroDetailBarKind.HeroLevel, false, 50, 100);
            StringAssert.Contains("monster kills", line);
            StringAssert.Contains("50", line);
        }

        [Test]
        public void FormatTitleLine_UsesHeroLevelLabel_NotShopLevel()
        {
            string line = HeroDetailPanelUiRules.FormatTitleLine("Merchant", 1, "Common", 20);
            StringAssert.Contains("Hero Lv.1", line);
            StringAssert.Contains("Merchant", line);
        }

        [Test]
        public void GetSkillProgress_UsesCatalogThresholds()
        {
            HeroProgressionDataCatalog.ResetForTests();
            SkillProgressionRules.ExpProgress progress =
                HeroDetailPanelUiRules.GetSkillProgress(SkillTrack.Farming, 0);

            Assert.AreEqual(1, progress.level);
            Assert.Greater(progress.maxLevel, 1);
        }
    }
}
