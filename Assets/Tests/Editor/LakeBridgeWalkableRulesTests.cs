using FantasyMerchant.Map;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LakeBridgeWalkableRulesTests
    {
        private GameObject rootGo;

        [TearDown]
        public void TearDown()
        {
            if (rootGo != null)
            {
                Object.DestroyImmediate(rootGo);
            }
        }

        [Test]
        public void BlocksHeroMovement_SeaWithoutBridge_BlocksCenter()
        {
            rootGo = new GameObject("ForestRoot");
            Transform root = rootGo.transform;

            GameObject sea = new GameObject("SeaZone");
            sea.transform.SetParent(root, false);
            sea.transform.localPosition = LakeZoneBiomeLayoutRules.SeaZoneLocalPosition;
            sea.transform.localScale = LakeZoneBiomeLayoutRules.SeaZoneScale;

            Vector3 seaWorld = root.TransformPoint(LakeZoneBiomeLayoutRules.SeaZoneLocalPosition);
            Assert.IsTrue(LakeBridgeWalkableRules.BlocksHeroMovement(seaWorld));
        }

        [Test]
        public void BlocksHeroMovement_BridgePlank_AllowsStand()
        {
            rootGo = new GameObject("ForestRoot");
            Transform root = rootGo.transform;

            GameObject sea = new GameObject("SeaZone");
            sea.transform.SetParent(root, false);
            sea.transform.localPosition = LakeZoneBiomeLayoutRules.SeaZoneLocalPosition;
            sea.transform.localScale = LakeZoneBiomeLayoutRules.SeaZoneScale;

            GameObject bridge = new GameObject(LakeZoneContentLayoutRules.BridgeRootName);
            bridge.transform.SetParent(root, false);
            bridge.transform.localPosition = LakeZoneContentLayoutRules.BridgeRootLocalPosition;

            Vector3 plankLocal = LakeZoneContentLayoutRules.BridgeRootLocalPosition
                + LakeZoneContentLayoutRules.BridgePlankLocalOffsets[0];
            Vector3 plankWorld = root.TransformPoint(plankLocal);

            Assert.IsFalse(LakeBridgeWalkableRules.BlocksHeroMovement(plankWorld));
            Assert.IsTrue(LakeBridgeWalkableRules.IsOnBridgeAtWorld(plankWorld));
        }
    }
}
