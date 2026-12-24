using FantasyMerchant.Environment;
using FantasyMerchant.Ambient;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CityIndoorSidewalkPathLayoutRulesTests
    {
        [Test]
        public void Chatter_AllSeasonsAndWeatherHaveVarietyAndNoNighttimeSun()
        {
            foreach (WeatherType sky in System.Enum.GetValues(typeof(WeatherType)))
            foreach (SeasonType season in System.Enum.GetValues(typeof(SeasonType)))
            foreach (bool night in new[] { false, true })
            {
                var options = new System.Collections.Generic.HashSet<string>();
                for (int i = 0; i < 12; i++)
                {
                    string line = MarketChatter.Pick(sky, season, night, i);
                    Assert.IsNotEmpty(line);
                    if (night) StringAssert.DoesNotMatch("(?i)\\bsun", line);
                    options.Add(line);
                }
                Assert.GreaterOrEqual(options.Count, 3);
            }
            StringAssert.Contains("washing", MarketChatter.Pick(WeatherType.Rainy, SeasonType.Summer, false, 0));
            StringAssert.Contains("bonfire", MarketChatter.Pick(WeatherType.Freezing, SeasonType.Rainy, false, 1));
            StringAssert.Contains("heat", MarketChatter.Pick(WeatherType.Scorching, SeasonType.Winter, false, 0));
        }

        [Test]
        public void BrowsingSpots_AreInsideSlotsAndBesideEntrances()
        {
            var lane = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            int count = 0;
            for (int i = 0; i < 30; i++)
            {
                var slot = CityIndoorSidewalkPathLayoutRules.GetPatrolSlot(lane, i);
                if (!CityIndoorSidewalkPathLayoutRules.TryShopStop(slot, out var point)) continue;
                Assert.IsTrue(slot.Contains(point));
                bool near = false;
                foreach (var shop in ShopInteriorRegistry.Interiors)
                {
                    if (!CityIndoorCommercialZoneLayoutRules.TryGetShopDoorWorldPosition(shop.DoorName, out var door)) continue;
                    Assert.Greater(Vector3.Distance(door, point), 1.5f);
                    near |= Vector3.Distance(door, point) < 2.8f;
                }
                Assert.IsTrue(near);
                count++;
            }
            Assert.GreaterOrEqual(count, 10);
            Assert.Less(count, 30);
        }

        [Test]
        public void MarketSlots_ClearDoorsAndStaySeparatedWithinVisibleStreets()
        {
            Bounds lane = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            var paths = CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths();
            for (int i = 0; i < 30; i++)
            {
                Bounds slot = CityIndoorSidewalkPathLayoutRules.GetPatrolSlot(lane, i);
                slot.Expand(new Vector3(1, 1, 0));
                Vector3[] row = paths[i % 3];
                Assert.GreaterOrEqual(slot.min.x, row[0].x);
                Assert.LessOrEqual(slot.max.x, row[1].x);
                Assert.LessOrEqual(Mathf.Abs(slot.center.y - row[0].y) + slot.extents.y,
                    CityIndoorSidewalkPathLayoutRules.PavementWidth / 2);
                foreach (float doorY in new[] { 7.3f, -1.3f, -9.9f })
                    Assert.Greater(Mathf.Abs(slot.center.y - doorY), slot.extents.y + 0.5f);
                Vector3 entry = PedestrianTransitionLayoutRules.GetEntryWorldPoint(lane, i);
                Assert.AreEqual(row[0].y, entry.y);
                Assert.Greater(Mathf.Abs(slot.center.y - entry.y), slot.extents.y + .5f);
                Assert.GreaterOrEqual(entry.x - 0.5f, -36f);
                for (int j = 0; j < i; j++)
                {
                    Bounds other = CityIndoorSidewalkPathLayoutRules.GetPatrolSlot(lane, j);
                    other.Expand(new Vector3(1, 1, 0));
                    Assert.IsFalse(slot.Intersects(other));
                }
            }
        }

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
