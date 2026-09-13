using FantasyMerchant.Core;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardHotkeyAccessBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
        }

        [Test]
        public void Phase3_AlwaysAccessible()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase3);
            Assert.IsTrue(EconomyDashboardPhaseGateRules.IsDashboardAllowedNow());
        }

        [Test]
        public void Phase2_BlockedUntilUaComplete()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase2);
            Assert.IsFalse(EconomyDashboardPhaseGateRules.IsDashboardAllowedNow());
            UtilityBlueprintRegistry.MarkBuilt("UT001");
            UtilityBlueprintRegistry.MarkBuilt("UT002");
            Assert.IsTrue(EconomyDashboardPhaseGateRules.IsDashboardAllowedNow());
        }

        [Test]
        public void Phase1_BlockedEvenWithUaBuilt()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            UtilityBlueprintRegistry.MarkBuilt("UT001");
            UtilityBlueprintRegistry.MarkBuilt("UT002");
            Assert.IsFalse(EconomyDashboardPhaseGateRules.IsDashboardAllowed(GamePhase.Phase1));
        }
    }
}
