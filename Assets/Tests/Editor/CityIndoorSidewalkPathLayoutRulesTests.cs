using FantasyMerchant.Ambient;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CityIndoorSidewalkPathLayoutRulesTests
    {
        [Test]
        public void GetShopLaneWorldBounds_IsOnLeftSideOfZone()
        {
            Bounds lane = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            Assert.Less(lane.center.x, CityIndoorCommercialZoneLayoutRules.ZoneCenter.x);
        }

        [Test]
        public void Waypoints_InsideShopLane_NotBuildingPad()
        {
            var paths = CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths();
            Assert.GreaterOrEqual(paths.Count, 3);
            for (int p = 0; p < paths.Count; p++)
            {
                Vector3[] path = paths[p];
                for (int i = 0; i < path.Length; i++)
                {
                    Assert.IsTrue(CityIndoorSidewalkPathLayoutRules.IsInsideShopLane(path[i]));
                    Assert.IsFalse(CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(path[i]));
                }
            }
        }
    }
}
