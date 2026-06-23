using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardProgressiveDayGateBridgeTests
    {
        [Test]
        public void AllowsDashboard_WhenDayCurvePasses_RegardlessOfPhase()
        {
            UiGateCondition gate = ProgressiveUIGatekeeperRules.DayGate(3);
            Assert.IsTrue(ProgressiveUIGatekeeperRules.TryEvaluate(
                ProgressiveUIGatekeeperRules.EconomyDashboardKey,
                gate,
                3,
                1,
                out bool allowed,
                out _,
                out _));
            Assert.IsTrue(allowed);
        }
    }
}
