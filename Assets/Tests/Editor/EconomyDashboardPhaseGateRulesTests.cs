using FantasyMerchant.Core;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardPhaseGateRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
        }

        [Test]
        public void Phase3_AllowsDashboard()
        {
            Assert.IsTrue(EconomyDashboardPhaseGateRules.IsDashboardAllowed(GamePhase.Phase3));
        }

        [Test]
        public void Phase2_BlocksDashboard_WhenUaIncomplete()
        {
            Assert.IsFalse(EconomyDashboardPhaseGateRules.IsDashboardAllowed(GamePhase.Phase2));
        }

        [Test]
        public void Phase2_AllowsDashboard_WhenUaComplete()
        {
            UtilityBlueprintRegistry.MarkBuilt("UT001");
            UtilityBlueprintRegistry.MarkBuilt("UT002");
            Assert.IsTrue(EconomyDashboardPhaseGateRules.IsDashboardAllowed(GamePhase.Phase2));
        }
    }
}
