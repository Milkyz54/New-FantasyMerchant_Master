using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.City;
using FantasyMerchant.Farm;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>No building stands on another one (owner 2026-12-26): how much ground each of them keeps for itself.</summary>
    public sealed class BuildingRoomTests
    {
        private static IEnumerable<BuildingEntryJson> InTown()
        {
            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.Database.buildings.Where(b => b != null && !BuildingPlacementSceneRules.IsFarmPlacementBuilding(b.id));
        }

        [Test]
        public void EveryBuilding_KeepsAllTheGroundOfItsCard_ItsWallsAndItsPicture()
        {
            var at = new Vector2(20f, -3f);
            int seen = 0;
            foreach (BuildingEntryJson building in InTown())
            {
                seen++;
                Rect plot = BuildingRoom.Plot(building.id, at), walls = BuiltGround.Foot(building.id, at);
                Assert.GreaterOrEqual(plot.width, building.gridW - .001f, building.id);
                Assert.AreEqual(Mathf.Max(1, building.gridH), plot.height, .001f, building.id);
                Assert.AreEqual(at.y, plot.center.y, .001f, building.id);
                Assert.IsTrue(plot.xMin <= walls.xMin && plot.xMax >= walls.xMax && plot.yMin <= walls.yMin + .001f && plot.yMax >= walls.yMax, building.id + ": its walls reach out of its plot");
                if (WorldArt.Get("b_" + building.id) is not { } picture) continue;
                Assert.LessOrEqual(plot.xMin, at.x + picture.bounds.min.x + .001f, building.id + ": its picture reaches out of its plot");
                Assert.GreaterOrEqual(plot.xMax, at.x + picture.bounds.max.x - .001f, building.id + ": its picture reaches out of its plot");
            }
            Assert.GreaterOrEqual(seen, 36);
        }

        [Test]
        public void TwoPlots_MayTouch_ButNotLieOnEachOther()
        {
            Rect one = new(0f, 0f, 3f, 3f);
            Assert.IsTrue(BuildingRoom.Share(one, one));
            Assert.IsTrue(BuildingRoom.Share(one, new Rect(2.5f, 0f, 3f, 3f)));
            Assert.IsTrue(BuildingRoom.Share(one, new Rect(2.5f, -2.5f, 3f, 3f)), "corner on corner");
            Assert.IsTrue(BuildingRoom.Share(one, new Rect(1f, 1f, .5f, .5f)), "one inside the other");
            Assert.IsFalse(BuildingRoom.Share(one, new Rect(3f, 0f, 3f, 3f)), "side by side");
            Assert.IsFalse(BuildingRoom.Share(one, new Rect(2.9f, 0f, 3f, 3f)), "nobody aims better with a mouse");
            Assert.IsFalse(BuildingRoom.Share(one, new Rect(0f, 3f, 3f, 3f)), "one behind the other");
            Assert.IsFalse(BuildingRoom.Share(one, new Rect(2.9f, 2.9f, 3f, 3f)));
        }

        [Test]
        public void Beds_LieEdgeToEdge_AndPensFenceToFence()
        {
            Rect At(string id, float x, float y) => BuildingRoom.Plot(id, new Vector2(x, y));
            const string bed = FarmPlotWorldInteract.FarmPlotBuildingId, pen = AnimalFarmSystem.LivestockPenBuildingId;
            Assert.IsFalse(BuildingRoom.Share(At(bed, 14f, -7f), At(bed, 16f, -7f)));
            Assert.IsFalse(BuildingRoom.Share(At(bed, 14f, -7f), At(bed, 14f, -9f)));
            Assert.IsTrue(BuildingRoom.Share(At(bed, 14f, -7f), At(bed, 15f, -7f)));
            // The paddocks that show where pens fit are eight wide: two pens each.
            foreach (Rect paddock in Map.HomeYardLayoutRules.AnimalClearings)
                Assert.IsFalse(BuildingRoom.Share(At(pen, paddock.xMin + 2f, paddock.center.y), At(pen, paddock.xMax - 2f, paddock.center.y)));
            Assert.IsTrue(BuildingRoom.Share(At(pen, 16f, 6f), At(pen, 19f, 6f)), "one pen in the other");
            Assert.IsTrue(BuildingRoom.Share(At(pen, 16f, 6f), At(bed, 16f, 6f)), "a bed in the pen");
        }

        [Test]
        public void OneOfEachBuilding_HasRoomOnTheLots()
        {
            Vector3 size = Map.CityIndoorCommercialZoneLayoutRules.BuildingPadScale;
            float needed = InTown().Sum(b => { Rect plot = BuildingRoom.Plot(b.id, Vector2.zero); return plot.width * plot.height; });
            Assert.Less(needed, size.x * size.y * .6f, "the lots are full before every building stood there once");
        }

        [Test]
        public void OnTheLots_StandsAllOfABuilding_NotOnlyItsMiddle()
        {
            Rect lots = Map.CityIndoorCommercialZoneLayoutRules.BuildingPad;
            Assert.AreEqual((Vector2)Map.CityIndoorCommercialZoneLayoutRules.BuildingPadScale, lots.size);
            foreach (BuildingEntryJson building in InTown())
            {
                bool Holds(Vector2 at) => BuildingPlacementCommercialPadRules.HoldsWholePlot(BuildingRoom.Plot(building.id, at));
                Rect plot = BuildingRoom.Plot(building.id, Vector2.zero);
                Vector2 low = lots.min - plot.min, high = lots.max - plot.max;                              // in the lower left and the upper right corner
                Assert.IsTrue(Holds(low) && Holds(high) && Holds(lots.center), building.id);
                Assert.IsFalse(Holds(low + Vector2.left * .3f), building.id + " stands on the avenue");
                Assert.IsFalse(Holds(low + Vector2.down * .3f), building.id);
                Assert.IsFalse(Holds(high + Vector2.right * .3f), building.id);
                Assert.IsFalse(Holds(high + Vector2.up * .3f), building.id);
            }
        }

        [Test]
        public void SideBySide_IsWallTowardsWall_WithLessThanATileBetween()
        {
            const string mansion = "RS003", cafe = "SV003";
            Rect a = BuildingRoom.Plot(mansion, Vector2.zero), b = BuildingRoom.Plot(cafe, Vector2.zero);
            float beside = a.xMax - b.xMin, behind = (a.height + b.height) * .5f;
            bool Side(float x, float y) => BuildingRoom.SideBySide(mansion, Vector2.zero, cafe, new Vector2(x, y));
            Assert.IsTrue(Side(beside, 0f) && Side(0f, behind) && Side(0f, -behind) && Side(b.xMin - a.xMax, 0f));
            Assert.IsTrue(Side(beside + .9f, behind - .5f), "at the end of the wall");
            Assert.IsTrue(BuildingRoom.SideBySide(cafe, new Vector2(beside, 0f), mansion, Vector2.zero), "from the other side");
            Assert.IsFalse(Side(beside + 1.1f, 0f), "there is a lane between them");
            Assert.IsFalse(Side(0f, behind + 1.1f));
            Assert.IsFalse(Side(beside + .1f, behind + .1f), "corner to corner");
        }

        [Test]
        public void EveryPairThatHelpsEachOther_IsNearEnough_WhereverTheirWallsMeet()
        {
            int farther = 0;
            foreach (BuildingSynergyPairJson pair in BuildingSynergyPairsCatalog.Pairs)
                foreach (string one in pair.buildingAIDs is { Length: > 0 } many ? many : new[] { pair.buildingAID })
                {
                    Rect a = BuildingRoom.Plot(one, Vector2.zero), b = BuildingRoom.Plot(pair.buildingBID, Vector2.zero);
                    var here = new BuildingSynergyPlacementSnapshot("a", one, 0f, 0f);
                    float wide = (a.width + b.width) * .5f - .3f, deep = (a.height + b.height) * .5f - .3f;
                    for (float along = -1f; along <= 1f; along += .25f)
                        foreach (Vector2 at in new[] { new Vector2(a.xMax - b.xMin + .5f, deep * along), new Vector2(b.xMin - a.xMax, deep * along), new Vector2(wide * along + a.center.x - b.center.x, deep + .8f), new Vector2(wide * along + a.center.x - b.center.x, -deep - .3f) })
                        {
                            Assert.IsFalse(BuildingRoom.Share(a, BuildingRoom.Plot(pair.buildingBID, at)), $"{one} and {pair.buildingBID} at {at}");
                            Assert.IsTrue(BuildingSynergyRangeRules.IsWithinSynergyRange(here, new BuildingSynergyPlacementSnapshot("b", pair.buildingBID, at.x, at.y)), $"{pair.synergyName}: {one} and {pair.buildingBID} at {at}");
                            if (BuildingSynergyRangeRules.ManhattanTileDistance(0f, 0f, at.x, at.y) > BuildingSynergyRangeRules.Reach(one, pair.buildingBID)) farther++;
                        }
                    Assert.IsFalse(BuildingSynergyRangeRules.IsWithinSynergyRange(here, new BuildingSynergyPlacementSnapshot("b", pair.buildingBID, a.xMax - b.xMin + 5f, 0f)), $"{one} and {pair.buildingBID} are far from each other");
                }
            Assert.Greater(farther, 0, "no pair needs this rule any more");
        }

        [Test]
        public void EveryPairThatHelpsEachOther_CanStandSideBySide_AndIsNearEnoughThen()
        {
            foreach (BuildingSynergyPairJson pair in BuildingSynergyPairsCatalog.Pairs)
                foreach (string one in pair.buildingAIDs is { Length: > 0 } many ? many : new[] { pair.buildingAID })
                {
                    string which = $"{pair.synergyName}: {one} and {pair.buildingBID}";
                    Rect a = BuildingRoom.Plot(one, Vector2.zero), b = BuildingRoom.Plot(pair.buildingBID, Vector2.zero);
                    var house = new BuildingSynergyPlacementSnapshot("a", one, 0f, 0f);
                    bool near = false;
                    foreach (Vector2 at in new[] { new Vector2(a.xMax - b.xMin, 0f), new Vector2(0f, (a.height + b.height) * .5f) })
                    {
                        Assert.IsFalse(BuildingRoom.Share(a, BuildingRoom.Plot(pair.buildingBID, at)), which);
                        near |= BuildingSynergyRangeRules.IsWithinSynergyRange(house, new BuildingSynergyPlacementSnapshot("b", pair.buildingBID, at.x, at.y));
                    }

                    Assert.IsTrue(near, which + " never come near enough to each other");
                    Assert.AreEqual(one == "RS003" ? 6 : BuildingSynergyRangeRules.MaxManhattanTiles, BuildingSynergyRangeRules.Reach(one, pair.buildingBID), which);
                }
        }
    }
}
