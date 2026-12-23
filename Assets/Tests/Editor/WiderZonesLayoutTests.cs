using System.Collections.Generic;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Home, forest and lake are as large as the market and laid out so that lanes, steps, bridges and falls meet.</summary>
    public sealed class WiderZonesLayoutTests
    {
        private static IEnumerable<TestCaseData> Zones()
        {
            yield return new TestCaseData(HomeHillLayoutRules.Land, HomeHillLayoutRules.ZoneScale, new Vector2[0], new WorldPath[0], new Vector2[0]).SetName("Home");
            yield return new TestCaseData(ForestHillLayoutRules.Land, ForestHillLayoutRules.ZoneScale, ForestHillLayoutRules.Bridges, ForestHillLayoutRules.Streams, ForestHillLayoutRules.Falls).SetName("Forest");
            yield return new TestCaseData(LakeHillLayoutRules.Land, LakeHillLayoutRules.ZoneScale, LakeHillLayoutRules.Bridges, LakeHillLayoutRules.Streams, LakeHillLayoutRules.Falls).SetName("Lake");
        }

        [TestCaseSource(nameof(Zones))]
        public void Zone_IsAsLargeAsTheMarket_AndEverythingMeets(WorldTerraces land, Vector2 size, Vector2[] bridges, WorldPath[] streams, Vector2[] falls)
        {
            Assert.AreEqual((Vector2)CityIndoorCommercialZoneLayoutRules.ZoneScale, size);
            foreach (Vector3 flight in land.Flights)
            {
                int wall = (int)flight.y;
                float top = land.RimAt(wall, flight.x);
                Assert.AreEqual(top, land.RimAt(wall, flight.x - flight.z * .5f), .08f, $"the wall is not level beside the steps at {flight.x}");
                Assert.AreEqual(top, land.RimAt(wall, flight.x + flight.z * .5f), .08f, $"the wall is not level beside the steps at {flight.x}");
                Assert.IsFalse(land.OnWall(new Vector2(flight.x, top - 1f)));
                Assert.IsTrue(land.OnWall(new Vector2(flight.x + flight.z, top - 1f)));
                Assert.IsTrue(land.OnLane(new Vector2(flight.x, top + .5f)), $"no lane above the steps at {flight.x}");
                Assert.IsTrue(land.OnLane(new Vector2(flight.x, top - WorldTerraces.WallHeight - .5f)), $"no lane below the steps at {flight.x}");
            }
            foreach (Vector2 bridge in bridges)
            {
                Assert.IsTrue(land.OnLane(bridge), $"the bridge at {bridge} is on no lane");
                Assert.IsTrue(System.Array.Exists(streams, stream => stream.Near(bridge, .1f)), $"the bridge at {bridge} crosses no water");
            }
            foreach (WorldPath stream in streams)
                foreach (Vector2 drop in stream.Line)
                    if (land.OnLane(drop, -.2f)) Assert.IsTrue(WorldStream.OnDeck(drop, .2f, bridges), $"a lane runs into the stream at {drop}");
            foreach (Vector2 fall in falls) Assert.IsFalse(System.Array.Exists(land.Flights, f => (int)f.y == (int)fall.y && Mathf.Abs(f.x - fall.x) < 4f), "a fall runs over the steps");
        }

        [Test]
        public void HomeHill_LeavesThePlayersFieldsAndPensAlone()
        {
            foreach (Rect[] grounds in new[] { HomeYardLayoutRules.PlotClearings, HomeYardLayoutRules.AnimalClearings })
                foreach (Rect ground in grounds)
                    for (float x = ground.xMin; x <= ground.xMax; x += .5f)
                        for (float y = ground.yMin; y <= ground.yMax; y += .5f)
                        {
                            var spot = new Vector2(x, y);
                            Assert.IsFalse(HomeHillLayoutRules.Land.OnWall(spot), $"a wall runs through the clearing at {spot}");
                            Assert.IsFalse(WorldTerraces.InPond(spot, HomeHillLayoutRules.PondMiddle, HomeHillLayoutRules.PondSize, 0f), $"the pond floods the clearing at {spot}");
                        }
        }

        [Test]
        public void Lake_HasItsWaterEastOfThePier_AndACoveInTheSouth()
        {
            Vector3 sea = LakeZoneBiomeLayoutRules.SeaZoneLocalPosition, half = LakeZoneBiomeLayoutRules.SeaZoneScale * .5f;
            Rect area = LakeHillLayoutRules.Area;
            Assert.GreaterOrEqual(sea.x + half.x, area.xMax, "the hero can walk round the sea in the east");
            Assert.LessOrEqual(sea.y - half.y, area.yMin, "the hero can walk round the sea in the south");
            float before = float.MaxValue;
            for (float x = 7f; x > area.xMin; x -= 1f)
            {
                float edge = LakeHillLayoutRules.CoastAt(x);
                Assert.LessOrEqual(edge, before + .01f, "the cove falls away to the west");
                Assert.Greater(edge, area.yMin, "there is water to look at all along the cove");
                before = edge;
            }
        }

        [Test]
        public void ZonePictures_AreInTheAtlas()
        {
            foreach (string id in new[]
            {
                "windmill", "sails-0", "sails-3", "appletree", "orangetree", "sunflowers", "wheat0", "wheat1", "hive", "scarecrow", "cascade", "falls", "tent", "logpile",
                "hollowlog", "torii", "lookout", "hut0", "hut1", "fishrack", "hammock", "eldertree",
            }) Assert.IsTrue(WorldArt.Has(id), id);
        }
    }
}
