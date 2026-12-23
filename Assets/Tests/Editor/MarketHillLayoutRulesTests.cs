using System.Collections.Generic;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class MarketHillLayoutRulesTests
    {
        private static Rect Town
        {
            get
            {
                Vector2 size = CityIndoorCommercialZoneLayoutRules.ZoneScale;
                return new Rect((Vector2)CityIndoorCommercialZoneLayoutRules.ZoneCenter - size * .5f, size);
            }
        }

        private static Rect Walls(MarketHillLayoutRules.Home home)
        {
            Vector2 foot = MarketHillLayoutRules.HomeFoot;
            return new Rect(home.Door.x - foot.x * .5f, home.Door.y + .4f, foot.x, foot.y);
        }

        [Test]
        public void Homes_StandInTownWithRoomBetweenThem()
        {
            var homes = MarketHillLayoutRules.Homes;
            Assert.GreaterOrEqual(homes.Length, 25);
            var looks = new HashSet<int>();
            for (int i = 0; i < homes.Length; i++)
            {
                looks.Add(homes[i].Look);
                Rect walls = Walls(homes[i]);
                Assert.IsTrue(Town.Contains(walls.min) && Town.Contains(walls.max), $"home {i} is outside the town");
                for (float x = walls.xMin; x <= walls.xMax; x += .5f)
                    foreach (float y in new[] { walls.yMin, walls.yMax })
                    {
                        Assert.IsFalse(MarketHillLayoutRules.Paved(new Vector2(x, y)), $"home {i} stands on a lane");
                        Assert.IsFalse(MarketHillLayoutRules.OnWall(new Vector2(x, y)), $"home {i} stands on a terrace wall");
                        Assert.IsFalse(CityIndoorCommercialZoneLayoutRules.IsWorldPositionInBuildingPad(new Vector3(x, y)), $"home {i} takes up a lot");
                    }
                for (int k = 0; k < i; k++) Assert.IsFalse(walls.Overlaps(Walls(homes[k])), $"homes {i} and {k} overlap");
                float path = homes[i].Door.y - MarketHillLayoutRules.Gates[i].y;
                Assert.That(path, Is.InRange(.5f, 4f), $"home {i} has no way to its door");
                Assert.IsTrue(MarketHillLayoutRules.Paved(MarketHillLayoutRules.Gates[i]), $"the gate of home {i} leads nowhere");
            }
            Assert.AreEqual(MarketHillLayoutRules.Looks, looks.Count);
        }

        [Test]
        public void Flights_JoinALaneAboveToALaneBelow()
        {
            foreach (Vector3 flight in MarketHillLayoutRules.Flights)
            {
                int wall = (int)flight.y;
                float top = MarketHillLayoutRules.RimAt(wall, flight.x);
                Assert.AreEqual(top, MarketHillLayoutRules.RimAt(wall, flight.x - flight.z * .5f), .06f, "the wall is level beside the steps");
                Assert.AreEqual(top, MarketHillLayoutRules.RimAt(wall, flight.x + flight.z * .5f), .06f);
                Assert.IsTrue(MarketHillLayoutRules.OnFlight(new Vector2(flight.x, top - 1f)));
                Assert.IsFalse(MarketHillLayoutRules.OnWall(new Vector2(flight.x, top - 1f)));
                Assert.IsTrue(MarketHillLayoutRules.OnWall(new Vector2(flight.x + flight.z, top - 1f)));
                Assert.IsTrue(MarketHillLayoutRules.Paved(new Vector2(flight.x, top + .5f)));
                Assert.IsTrue(MarketHillLayoutRules.Paved(new Vector2(flight.x, top - MarketHillLayoutRules.WallHeight - .5f)));
            }
        }

        [Test]
        public void HillPictures_AreInTheAtlas()
        {
            for (int i = 0; i < MarketHillLayoutRules.Looks; i++) Assert.IsTrue(WorldArt.Has("home" + i), "home" + i);
            foreach (string id in new[] { "vegbed0", "vegbed1", "laundry0", "laundry1", "picket", "mailbox", "handcart", "gazebo", "duck-0", "duck-1", "hours_open", "hours_closed", "p_ready" })
                Assert.IsTrue(WorldArt.Has(id), id);
        }

        [Test]
        public void Residents_LeaveInTheMorningAndAreHomeAtNight()
        {
            for (int i = 0; i < MarketHillFolk.Residents; i++)
            {
                Assert.IsFalse(MarketHillFolk.IsOut(6 * 60, i));
                Assert.IsTrue(MarketHillFolk.IsOut(12 * 60, i));
                Assert.IsTrue(MarketHillFolk.IsOut(18 * 60 + 59, i));
                Assert.IsFalse(MarketHillFolk.IsOut(20 * 60, i));
                Assert.IsFalse(MarketHillFolk.IsOut(2 * 60, i));
            }
        }
    }
}
