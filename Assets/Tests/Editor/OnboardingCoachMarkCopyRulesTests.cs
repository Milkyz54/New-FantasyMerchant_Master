using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class OnboardingCoachMarkCopyRulesTests
    {
        [Test]
        public void Step1_MentionsTradeZoneAndShops()
        {
            string msg = OnboardingCoachMarkCopyRules.GetMessage(1);
            Assert.That(msg, Does.Contain("farm"));
            Assert.That(msg, Does.Contain("Trade Zone"));
        }

        [Test]
        public void Step2_MentionsSeedAndMaterialsShop()
        {
            string msg = OnboardingCoachMarkCopyRules.GetMessage(2);
            Assert.That(msg, Does.Contain("Seed Shop"));
            Assert.That(msg, Does.Contain("Materials Shop"));
        }

        [Test]
        public void Step3_MentionsBagEquipControls()
        {
            string msg = OnboardingCoachMarkCopyRules.GetMessage(3);
            Assert.That(msg, Does.Contain("[I]"));
            Assert.That(msg, Does.Contain("RMB"));
            Assert.That(msg, Does.Contain("Hoe"));
        }
    }
}
