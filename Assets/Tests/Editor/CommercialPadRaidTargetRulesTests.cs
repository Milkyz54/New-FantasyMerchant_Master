using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Raid scope — only what the player built on the commercial building pad may take siege damage and be
    /// repaired. The boss attacks that one zone, so a shop dropped on the farm must not inherit siege
    /// durability just because it shares a building id.
    /// </summary>
    public class CommercialPadRaidTargetRulesTests
    {
        [Test]
        public void ShouldBeRaidTarget_PlayerBuildingOnPad_IsTargeted()
        {
            Assert.IsTrue(CommercialPadRaidTargetRules.ShouldBeRaidTarget(
                "SV003",
                isInCommerceScene: true,
                isOnBuildingPad: true));
        }

        [Test]
        public void ShouldBeRaidTarget_SameBuildingOutsideThePad_IsIgnored()
        {
            Assert.IsFalse(
                CommercialPadRaidTargetRules.ShouldBeRaidTarget("SV003", isInCommerceScene: true, isOnBuildingPad: false),
                "A café standing off the pad is not part of the siege.");
        }

        [Test]
        public void ShouldBeRaidTarget_OutsideCommerceScene_IsIgnored()
        {
            Assert.IsFalse(
                CommercialPadRaidTargetRules.ShouldBeRaidTarget("AM006", isInCommerceScene: false, isOnBuildingPad: true),
                "The boss only raids the commerce zone — other scenes must not gain siege durability.");
        }

        [Test]
        public void ShouldBeRaidTarget_MarkerWithoutBuildingId_IsIgnored()
        {
            Assert.IsFalse(CommercialPadRaidTargetRules.ShouldBeRaidTarget(
                string.Empty, isInCommerceScene: true, isOnBuildingPad: true));
            Assert.IsFalse(CommercialPadRaidTargetRules.ShouldBeRaidTarget(
                "   ", isInCommerceScene: true, isOnBuildingPad: true));
            Assert.IsFalse(CommercialPadRaidTargetRules.ShouldBeRaidTarget(
                null, isInCommerceScene: true, isOnBuildingPad: true));
        }
    }
}
