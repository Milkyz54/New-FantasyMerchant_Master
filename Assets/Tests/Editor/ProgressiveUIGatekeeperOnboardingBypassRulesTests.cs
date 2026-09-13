using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ProgressiveUIGatekeeperOnboardingBypassRulesTests
    {
        [Test]
        public void NpcShop_Day1_CoachStep2_Bypasses()
        {
            Assert.IsTrue(ProgressiveUIGatekeeperOnboardingBypassRules.TryBypassDayGate(
                ProgressiveUIGatekeeperRules.NpcShopPanelKey,
                1,
                2));
        }

        [Test]
        public void NpcShop_Day1_CoachStep1_NoBypass()
        {
            Assert.IsFalse(ProgressiveUIGatekeeperOnboardingBypassRules.TryBypassDayGate(
                ProgressiveUIGatekeeperRules.NpcShopPanelKey,
                1,
                1));
        }

        [Test]
        public void NpcShop_Day2_NoBypass()
        {
            Assert.IsFalse(ProgressiveUIGatekeeperOnboardingBypassRules.TryBypassDayGate(
                ProgressiveUIGatekeeperRules.NpcShopPanelKey,
                2,
                2));
        }
    }
}
