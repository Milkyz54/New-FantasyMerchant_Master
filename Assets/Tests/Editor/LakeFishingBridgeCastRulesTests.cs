using FantasyMerchant.Fishing;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LakeFishingBridgeCastRulesTests
    {
        [Test]
        public void BridgeCastCollider_CoversLastPlank()
        {
            Vector3 last = LakeZoneContentLayoutRules.BridgePlankLocalOffsets[
                LakeZoneContentLayoutRules.BridgePlankLocalOffsets.Length - 1];
            Vector3 zone = LakeFishingBridgeCastRules.ZoneLocalPosition;
            Vector2 half = LakeFishingBridgeCastRules.ZoneColliderSize * 0.5f;
            Assert.LessOrEqual(Mathf.Abs(last.x - zone.x), half.x);
            Assert.LessOrEqual(Mathf.Abs(last.y - zone.y), half.y);
        }

        [Test]
        public void ExitLocalPosition_IsInsidePatrolHalfExtents()
        {
            float hh = LakeNolandShopInteriorRules.PatrolHalfExtents.y;
            Assert.Greater(LakeNolandShopInteriorRules.ExitLocalPosition.y, -hh);
            Assert.Less(LakeNolandShopInteriorRules.ExitLocalPosition.y, hh);
        }
    }
}
