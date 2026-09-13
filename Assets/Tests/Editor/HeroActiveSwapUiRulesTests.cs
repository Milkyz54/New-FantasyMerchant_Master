using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroActiveSwapUiRulesTests
    {
        [Test]
        public void FormatHeader_ShowsTotalAndUnlocked()
        {
            Assert.AreEqual("Heroes 7 · Unlocked 1/7", HeroActiveSwapUiRules.FormatHeader(7, 1));
        }

        [Test]
        public void FormatHeroNameLine_LockedSuffix()
        {
            var entry = new HeroRosterEntryJson { id = "HR001", name = "Warrior", grade = "Common" };
            Assert.AreEqual("Warrior  (Locked)", HeroActiveSwapUiRules.FormatHeroNameLine(entry, false));
            Assert.AreEqual("Warrior", HeroActiveSwapUiRules.FormatHeroNameLine(entry, true));
        }
    }
}
