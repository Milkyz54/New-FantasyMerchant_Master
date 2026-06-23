using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ProgressiveUIGatekeeperRulesTests
    {
        [Test]
        public void EconomyDashboard_Day1_Blocked_Day3_Allowed()
        {
            UiGateCondition gate = ProgressiveUIGatekeeperRules.DayGate(3);
            Assert.IsTrue(ProgressiveUIGatekeeperRules.TryEvaluate(
                ProgressiveUIGatekeeperRules.EconomyDashboardKey,
                gate,
                1,
                1,
                out bool allowedDay1,
                out _,
                out _));
            Assert.IsFalse(allowedDay1);

            Assert.IsTrue(ProgressiveUIGatekeeperRules.TryEvaluate(
                ProgressiveUIGatekeeperRules.EconomyDashboardKey,
                gate,
                3,
                1,
                out bool allowedDay3,
                out _,
                out _));
            Assert.IsTrue(allowedDay3);
        }

        [Test]
        public void HeroSwap_Day2Level1_Blocked_Day3OrLevel2_Allowed()
        {
            UiGateCondition gate = ProgressiveUIGatekeeperRules.HeroSwapProgressGate(3, 2);
            Assert.IsTrue(ProgressiveUIGatekeeperRules.TryEvaluate(
                ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey,
                gate,
                2,
                1,
                out bool blocked,
                out _,
                out _));
            Assert.IsFalse(blocked);

            Assert.IsTrue(ProgressiveUIGatekeeperRules.TryEvaluate(
                ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey,
                gate,
                2,
                2,
                out bool byLevel,
                out _,
                out _));
            Assert.IsTrue(byLevel);

            Assert.IsTrue(ProgressiveUIGatekeeperRules.TryEvaluate(
                ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey,
                gate,
                3,
                1,
                out bool byDay,
                out _,
                out _));
            Assert.IsTrue(byDay);
        }

        [Test]
        public void NpcShop_Day2_Allowed()
        {
            UiGateCondition gate = ProgressiveUIGatekeeperRules.DayGate(2);
            Assert.IsTrue(ProgressiveUIGatekeeperRules.TryEvaluate(
                ProgressiveUIGatekeeperRules.NpcShopPanelKey,
                gate,
                2,
                1,
                out bool allowed,
                out _,
                out _));
            Assert.IsTrue(allowed);
        }
    }
}
