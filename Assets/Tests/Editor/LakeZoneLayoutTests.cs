using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LakeZoneLayoutTests
    {
        [TearDown]
        public void TearDown()
        {
            GameObject lakeGate = GameObject.Find("LakeZoneGate");
            if (lakeGate != null)
            {
                Object.DestroyImmediate(lakeGate);
            }

            GameObject forestExit = GameObject.Find("LakeForestExitGate");
            if (forestExit != null)
            {
                Object.DestroyImmediate(forestExit);
            }

            GameObject root = GameObject.Find("ForestRoot");
            if (root != null)
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ForestExpandedLayoutRules_LakeGate_IsCenterBottom()
        {
            // At the southern edge, past the glade.
            Assert.Less(Mathf.Abs(ForestZoneExpandedLayoutRules.LakeGateLocalPosition.x), 10f);
            Assert.Less(ForestZoneExpandedLayoutRules.LakeGateLocalPosition.y, ForestHillLayoutRules.Area.yMin + 6f);
            Assert.Greater(ForestZoneExpandedLayoutRules.ForestTrailScale.x, 50f);
        }

        [Test]
        public void LakeBiomeLayoutRules_HasDesertAndSeaTuning()
        {
            Assert.Greater(LakeZoneBiomeLayoutRules.DesertGroundScale.x, 40f);
            Assert.Greater(LakeZoneBiomeLayoutRules.SeaZoneScale.x, 10f);
            Assert.Greater(LakeZoneBiomeLayoutRules.SeaZoneColor.b, LakeZoneBiomeLayoutRules.DesertGroundColor.b);
        }

        [Test]
        public void ExpandedLayoutThenGate_PlacesGateUnderForestRoot()
        {
            var root = new GameObject("ForestRoot");
            var trail = new GameObject("ForestTrail");
            trail.transform.SetParent(root.transform, false);

            ForestZoneExpandedLayoutBootstrap.ApplyExpandedForestLayout();
            ForestLakeZoneEntryBootstrap.EnsureLakeEntryGate();

            GameObject gate = GameObject.Find("LakeZoneGate");
            Assert.IsNotNull(gate);
            Assert.AreEqual(root.transform, gate.transform.parent);
            Assert.AreEqual(
                ForestZoneExpandedLayoutRules.LakeGateLocalPosition,
                gate.transform.localPosition);
        }

        [Test]
        public void ForestSpawnInFrontOfLakeGate_StandsOnTheLaneClearOfTheGate()
        {
            Vector3 spawn = ForestZoneExpandedLayoutRules.ForestSpawnInFrontOfLakeGate, gate = ForestZoneExpandedLayoutRules.LakeGateLocalPosition;
            Assert.IsTrue(ForestHillLayoutRules.Land.OnLane(spawn), "beside the lane");
            Assert.IsTrue(ZoneReturnAnchorRules.ClearsGateTrigger(gate, spawn, ForestZoneExpandedLayoutRules.LakeGateScale, .5f), "back into the lake at once");
        }

        [Test]
        public void ResolveForestFromLake_UsesLakeZoneGatePosition()
        {
            var root = new GameObject("ForestRoot");
            var gate = new GameObject("LakeZoneGate");
            gate.transform.SetParent(root.transform, false);
            gate.transform.localPosition = ForestZoneExpandedLayoutRules.LakeGateLocalPosition;

            Vector3 world = ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.ForestFromLake);
            Assert.AreEqual(ForestZoneExpandedLayoutRules.ForestSpawnInFrontOfLakeGate.x, world.x, 0.001f);
            Assert.AreEqual(ForestZoneExpandedLayoutRules.ForestSpawnInFrontOfLakeGate.y, world.y, 0.001f);
        }

        [Test]
        public void ResolveLakeFromForest_UsesForestExitGatePosition()
        {
            var root = new GameObject("ForestRoot");
            var gate = new GameObject("LakeForestExitGate");
            gate.transform.SetParent(root.transform, false);
            gate.transform.localPosition = LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition;

            Vector3 world = ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.LakeFromForest);
            // The gate stands on the upper terrace at the northern edge: the hero arrives straight before it.
            Assert.AreEqual(LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition.x, world.x, 0.001f);
            Assert.AreEqual(LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition.y - ZoneReturnAnchorRules.GateClearance, world.y, 0.001f);
        }

        [Test]
        public void ResolveForestFromMain_IsInFrontOfForestExitPortal()
        {
            var root = new GameObject("ForestRoot");
            var portal = new GameObject("ForestExitPortal");
            portal.transform.SetParent(root.transform, false);
            portal.transform.localPosition = ForestZoneExpandedLayoutRules.ForestExitLocalPosition;

            Vector3 world = ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.ForestFromMain);
            Assert.AreEqual(ForestZoneExpandedLayoutRules.ForestExitLocalPosition.x, world.x, 0.05f);
            Assert.AreEqual(ForestZoneExpandedLayoutRules.ForestExitLocalPosition.y - ZoneReturnAnchorRules.GateClearance, world.y, 0.05f);
        }

        [Test]
        public void ResolveForestFromLake_MatchesForestSpawnInFrontOfLakeGate()
        {
            var root = new GameObject("ForestRoot");
            var gate = new GameObject("LakeZoneGate");
            gate.transform.SetParent(root.transform, false);
            gate.transform.localPosition = new Vector3(0f, 0f, 0f);

            Vector3 world = ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.ForestFromLake);
            Assert.AreEqual(
                ForestZoneExpandedLayoutRules.ForestSpawnInFrontOfLakeGate.y,
                world.y,
                0.001f);
        }

        [Test]
        public void LakeForestExitBootstrap_CreatesExitGateOnce()
        {
            var root = new GameObject("ForestRoot");
            LakeForestExitBootstrap.EnsureForestExitGate();
            GameObject first = GameObject.Find("LakeForestExitGate");
            Assert.IsNotNull(first);
            Assert.IsNotNull(first.GetComponent<LakeForestExitWarp>());

            LakeForestExitBootstrap.EnsureForestExitGate();
            LakeForestExitWarp[] gates =
                Object.FindObjectsByType<LakeForestExitWarp>(FindObjectsSortMode.None);
            Assert.AreEqual(1, gates.Length);
        }
    }
}
