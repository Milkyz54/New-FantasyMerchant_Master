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
        // Two places a gate might stand; MainZoneWarpBootstrap gives gates the scale (2.5, 2).
        private static readonly Vector3 CommerceGate = new Vector3(8f, -2f, 0f);
        private static readonly Vector3 ForestGate = new Vector3(-10f, 0f, 0f);
        private static readonly Vector2 GateTriggerWorldSize = new Vector2(2.5f, 2f);
        private const float BodyRadius = 0.5f;
        private const float Clearance = ZoneReturnAnchorRules.GateClearance;

        [Test]
        public void Anchor_StandsStraightBeforeTheGate()
        {
            foreach (Vector3 gate in new[] { CommerceGate, ForestGate, new Vector3(0f, 5f, 0f) })
            {
                Vector3 anchor = ZoneReturnAnchorRules.ResolveInFrontOfGate(gate);
                Assert.AreEqual(gate.x, anchor.x, 1e-4f, "beside the gate instead of before it");
                Assert.AreEqual(gate.y - Clearance, anchor.y, 1e-4f, "every gate is walked up to from below");
            }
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
        public void EveryGate_StandsAtTheEdgeOfItsLand_AndIsArrivedAtFromTheFront()
        {
            void Check(string name, Rect land, Vector2 gate, Vector2 trigger, Vector2 arrival)
            {
                float edge = Mathf.Min(gate.x - land.xMin, land.xMax - gate.x, gate.y - land.yMin, land.yMax - gate.y);
                Assert.Less(edge, 10f, name + " is not at the edge of the map");
                Assert.IsTrue(land.Contains(gate) && land.Contains(arrival + Vector2.down), name + " is off the map");
                Assert.AreEqual(gate.x, arrival.x, 1e-3f, name);
                Assert.Less(arrival.y, gate.y, name);
                Assert.IsTrue(ZoneReturnAnchorRules.ClearsGateTrigger(gate, arrival, trigger, BodyRadius), name + " sends whoever arrives straight back");
            }

            var town = new Rect((Vector2)CityIndoorCommercialZoneLayoutRules.ZoneCenter - (Vector2)CityIndoorCommercialZoneLayoutRules.ZoneScale * .5f, CityIndoorCommercialZoneLayoutRules.ZoneScale);
            Vector2 Before(Vector2 gate) => ZoneReturnAnchorRules.ResolveInFrontOfGate(gate);
            foreach (string gate in new[] { "ForestZoneGate", "CommerceHubGate" })
                Check(gate, HomeHillLayoutRules.Area, HomeYardLayoutRules.Spots[gate].Use, GateTriggerWorldSize, Before(HomeYardLayoutRules.Spots[gate].Use));
            Check("ForestExitPortal", ForestHillLayoutRules.Area, ForestZoneExpandedLayoutRules.ForestExitLocalPosition, GateTriggerWorldSize, ForestZoneExpandedLayoutRules.ForestSpawnInFrontOfMainExit);
            Check("LakeZoneGate", ForestHillLayoutRules.Area, ForestZoneExpandedLayoutRules.LakeGateLocalPosition, ForestZoneExpandedLayoutRules.LakeGateScale, ForestZoneExpandedLayoutRules.ForestSpawnInFrontOfLakeGate);
            Check("DungeonGate", ForestHillLayoutRules.Area, ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, GateTriggerWorldSize, Before(ForestZoneExpandedLayoutRules.DungeonGateLocalPosition));
            Check("LakeForestExitGate", LakeHillLayoutRules.Area, LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition, LakeZoneBiomeLayoutRules.ForestExitGateScale, Before(LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition));
            Check("CityExitDoor", town, CityIndoorCommercialZoneLayoutRules.CityExitDoorLocal, new Vector2(3f, 1.5f), CityIndoorCommercialZoneLayoutRules.CitySpawnInFrontOfMainExit);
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

            Assert.Less(anchor.y, CommerceGate.y, "A zero clearance must still move the player off the gate.");
        }
    }
}
