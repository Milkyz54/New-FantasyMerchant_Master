using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroSelectLockedHintPopupUiRulesTests
    {
        [Test]
        public void DisplaySeconds_IsThree()
        {
            Assert.AreEqual(3f, HeroSelectLockedHintPopupUiRules.DisplaySeconds);
        }

        [Test]
        public void ResolveMessage_MentionsUnlockPath()
        {
            string msg = HeroSelectLockedHintPopupUiRules.ResolveMessage();
            StringAssert.Contains("Zincrae", msg);
            StringAssert.Contains("Boss Heart", msg);
        }
    }
}
