using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroSelectPanelUiRulesTests
    {
        [Test]
        public void FormatHeader_WithCooldown_AppendsTimer()
        {
            string text = HeroSelectPanelUiRules.FormatHeader(7, 1, 125f);
            StringAssert.Contains("Heroes 7", text);
            StringAssert.Contains("CD", text);
        }

        [Test]
        public void FormatLockedNameLine_HasLockPrefix()
        {
            var entry = new HeroRosterEntryJson { id = "HR002", name = "Archer" };
            StringAssert.StartsWith("🔒", HeroSelectPanelUiRules.FormatLockedNameLine(entry));
            StringAssert.Contains("Archer", HeroSelectPanelUiRules.FormatLockedNameLine(entry));
        }

        [Test]
        public void LockedHeroHint_IsEnglish()
        {
            StringAssert.Contains("Zincrae", HeroSelectPanelUiRules.LockedHeroHintEnglish);
            StringAssert.Contains("Boss Heart", HeroSelectPanelUiRules.LockedHeroHintEnglish);
        }
    }
}
