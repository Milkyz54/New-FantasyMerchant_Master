using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC — returning from a zone must leave the player standing in front of the Main gate they used,
    /// and clear of its trigger, or arriving would warp them straight back into the zone.
    /// </summary>
    public class ZoneReturnAnchorRulesTests
    {
        // MainZoneWarpBootstrap: CommerceHubGate (8, -2), ForestZoneGate (-10, 0), gate scale (2.5, 2).
        private static readonly Vector3 CommerceGate = new Vector3(8f, -2f, 0f);
        private static readonly Vector3 ForestGate = new Vector3(-10f, 0f, 0f);
        private static readonly Vector2 GateTriggerWorldSize = new Vector2(2.5f, 2f);
        private const float BodyRadius = 0.5f;
        private const float Clearance = ZoneReturnAnchorRules.GateClearance;

        [Test]
        public void Anchor_StepsBackTowardTheMiddleOfTheMap()
        {
            Vector3 commerce = ZoneReturnAnchorRules.ResolveInFrontOfGate(CommerceGate, Clearance);
            Assert.AreEqual(6f, commerce.x, 1e-4f, "Commerce gate is to the right, so step left.");
            Assert.AreEqual(-2f, commerce.y, 1e-4f, "Stay level with the gate.");

            Vector3 forest = ZoneReturnAnchorRules.ResolveInFrontOfGate(ForestGate, Clearance);
            Assert.AreEqual(-8f, forest.x, 1e-4f, "Forest gate is to the left, so step right.");
            Assert.AreEqual(0f, forest.y, 1e-4f);
        }

        [Test]
        public void Anchor_ClearsTheGateTrigger_SoArrivingDoesNotReWarp()
        {
            Vector3 commerce = ZoneReturnAnchorRules.ResolveInFrontOfGate(CommerceGate, Clearance);
            Assert.IsTrue(
                ZoneReturnAnchorRules.ClearsGateTrigger(CommerceGate, commerce, GateTriggerWorldSize, BodyRadius),
                "Landing on the commerce gate would send the player straight back.");

            Vector3 forest = ZoneReturnAnchorRules.ResolveInFrontOfGate(ForestGate, Clearance);
            Assert.IsTrue(
                ZoneReturnAnchorRules.ClearsGateTrigger(ForestGate, forest, GateTriggerWorldSize, BodyRadius));
        }

        [Test]
        public void GateOnTheCentreLine_StepsDownInstead()
        {
            Vector3 anchor = ZoneReturnAnchorRules.ResolveInFrontOfGate(new Vector3(0f, 5f, 0f), Clearance);

            Assert.AreEqual(0f, anchor.x, 1e-4f);
            Assert.AreEqual(5f - Clearance, anchor.y, 1e-4f);
        }

        [Test]
        public void StandingOnTheGate_IsReportedAsNotClear()
        {
            // Guard for the check itself.
            Assert.IsFalse(
                ZoneReturnAnchorRules.ClearsGateTrigger(
                    CommerceGate, CommerceGate, GateTriggerWorldSize, BodyRadius));
        }

        [Test]
        public void SnapBack_CorrectsATeleport_ButNotWalking()
        {
            Vector3 target = new Vector3(6f, -2f, 0f);

            // What actually happened: the saved-position restore dragged the hero to (18.28, -1.95).
            Assert.IsTrue(
                ZoneReturnAnchorRules.ShouldSnapBack(
                    new Vector3(18.28f, -1.95f, 0f), target, ZoneReturnAnchorRules.SnapBackRadius),
                "Another bridge teleporting the player away must be corrected.");

            // One frame of walking at base speed 4 is about 0.07 units.
            Assert.IsFalse(
                ZoneReturnAnchorRules.ShouldSnapBack(
                    target + new Vector3(0.07f, 0f, 0f), target, ZoneReturnAnchorRules.SnapBackRadius),
                "Holding the arrival point must never fight the player's own movement.");

            Assert.IsFalse(
                ZoneReturnAnchorRules.ShouldSnapBack(target, target, ZoneReturnAnchorRules.SnapBackRadius));
        }

        [Test]
        public void ZeroClearance_IsFloored_SoTheAnchorNeverSitsOnTheGate()
        {
            Vector3 anchor = ZoneReturnAnchorRules.ResolveInFrontOfGate(CommerceGate, 0f);

            Assert.Less(anchor.x, CommerceGate.x, "A zero clearance must still move the player off the gate.");
        }
    }
}
