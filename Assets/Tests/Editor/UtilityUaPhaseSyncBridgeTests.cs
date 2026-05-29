using FantasyMerchant.Core;
using FantasyMerchant.Utilities;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class UtilityUaPhaseSyncBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            UtilityBlueprintRegistry.ResetForTests();
            GamePhaseManager.SetPhase(GamePhase.Phase1);
        }

        [Test]
        public void UaComplete_AdvancesToPhase2_ForTier2Upgrade()
        {
            UtilityBlueprintRegistry.MarkBuilt("UT001");
            Assert.AreEqual(GamePhase.Phase1, GamePhaseManager.Current);

            UtilityBlueprintRegistry.MarkBuilt("UT002");
            Assert.AreEqual(GamePhase.Phase2, GamePhaseManager.Current);

            UtilitiesManager manager = UtilitiesManager.GetOrCreateForTests();
            manager.Electricity.SetTierForTesting(1);
            Assert.IsTrue(manager.Electricity.CanUpgradeTier(out string reason), reason);
        }
    }
}
