using System.Linq;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class MiniMapRulesTests
    {
        [Test]
        public void EveryZone_HasAMap_AndNoRoomHas()
        {
            foreach (string scene in new[] { "Main", "CityIndoor", "ForestZone", "LakeZone", "Dungeon", "OpenSea", "Pearlmere", Pawprint.PawHarbor.Scene }) Assert.IsTrue(MiniMapRules.HasMap(scene), scene);
            foreach (string scene in new[] { "ShopInterior_Seed", "Barn", "", null }) Assert.IsFalse(MiniMapRules.HasMap(scene), scene);
        }

        [Test]
        public void ZonePictures_AreDrawnToTheScaleOfTheLand()
        {
            foreach (var (scene, area) in new[]
            {
                ("Main", HomeHillLayoutRules.Area), ("ForestZone", ForestHillLayoutRules.Area), ("LakeZone", LakeHillLayoutRules.Area),
                ("OpenSea", Sea.SeaMap.Painted), ("Pearlmere", Pearlmere.PearlMap.Painted), (Pawprint.PawHarbor.Scene, Pawprint.PawMap.Painted),
            })
            {
                Assert.IsTrue(MiniMapRules.TryZone(scene, out MiniMapRules.Zone zone));
                var picture = Resources.Load<Texture2D>(zone.Picture);
                Assert.IsNotNull(picture, zone.Picture);
                // The sea, Pearlmere and Pawprint Harbor have a scale of their own; their pictures are as wide as the others and as high as the land asks for.
                int high = scene is "OpenSea" or "Pearlmere" or Pawprint.PawHarbor.Scene ? Mathf.RoundToInt(MiniMapRules.DotsWide * area.height / area.width) : MiniMapRules.DotsHigh;
                Assert.AreEqual(new Vector2Int(MiniMapRules.DotsWide, high), new Vector2Int(picture.width, picture.height), scene);
                Assert.AreEqual(FilterMode.Point, picture.filterMode, scene);
                Assert.AreEqual(area.width, zone.Land.width, .5f, scene);
                Assert.AreEqual(area.height, zone.Land.height, .5f, scene);
            }
            Assert.IsTrue(MiniMapRules.TryZone("CityIndoor", out MiniMapRules.Zone city));
            Assert.IsNotNull(Resources.Load<Texture2D>(city.Picture));
        }

        [Test]
        public void EveryMark_HasAPicture_AndGatesFallInsideTheMap()
        {
            foreach (string scene in new[] { "Main", "CityIndoor", "ForestZone", "LakeZone" })
            {
                MiniMapRules.TryZone(scene, out MiniMapRules.Zone zone);
                foreach (var (_, mark) in zone.Gates) Assert.IsTrue(WorldArt.Has(mark), mark);
            }
            foreach (string mark in new[] { "map_hero", "map_foe", "map_boat", "map_fish", "map_mermaid", "map_air", "map_shell", "map_bowl", "map_star" }) Assert.IsTrue(WorldArt.Has(mark), mark);
            MiniMapRules.TryZone("ForestZone", out MiniMapRules.Zone forest);
            Assert.IsTrue(forest.Land.Contains((Vector2)ForestZoneExpandedLayoutRules.DungeonGateLocalPosition));
            Vector2 dungeon = MiniMapRules.OnMap(forest.Land, ForestZoneExpandedLayoutRules.DungeonGateLocalPosition), lake = MiniMapRules.OnMap(forest.Land, ForestZoneExpandedLayoutRules.LakeGateLocalPosition);
            Assert.Greater(dungeon.x, .85f, "the dungeon lies in the far east");
            Assert.Less(lake.y, .15f, "the lake lies in the far south");
        }

        [Test]
        public void OnMap_KeepsWhateverIsOutsideAtTheEdge()
        {
            var land = new Rect(-10f, -5f, 20f, 10f);
            Assert.AreEqual(new Vector2(.5f, .5f), MiniMapRules.OnMap(land, Vector2.zero));
            Assert.Less(MiniMapRules.OnMap(land, new Vector2(99f, 0f)).x, 1f);
            Assert.IsFalse(MiniMapRules.Shows(land, new Vector2(400f, 0f)), "a room apart from the zone is not on its map");
            MiniMapRules.TryZone("Main", out MiniMapRules.Zone home);
            Assert.IsFalse(MiniMapRules.Shows(home.Land, new Vector2(0f, 418f)), "inside the house there is no map of the yard");
            Assert.Less(MiniMapRules.OnMap(home.Land, new Vector2(HomeYardLayoutRules.ForestGateX, 1f)).x, .1f);
            Assert.Greater(MiniMapRules.OnMap(home.Land, new Vector2(HomeYardLayoutRules.MarketGateX, 1f)).x, .9f);
        }

        [Test]
        public void EveryFloor_HasAPlanThatFits_WithItsWayOnAndItsBoss()
        {
            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows));
                Color32[] plan = MiniMapRules.Plan(rows, out int width, out int height);
                Assert.LessOrEqual(width, MiniMapRules.DotsWide, "floor " + floor);
                Assert.LessOrEqual(height, MiniMapRules.DotsHigh, "floor " + floor);
                Assert.AreEqual(width * height, plan.Length);
                Assert.Greater(plan.Distinct().Count(), 4, "floor " + floor + " is empty");
                Rect land = MiniMapRules.FloorLand(rows);
                var marks = rows.SelectMany((line, row) => line.Select((c, col) => (Mark: MiniMapRules.MarkOf(DungeonFloorAsciiLayoutRules.ParseCell(c)), At: (Vector2)DungeonFloorAsciiLayoutRules.CellToWorld(rows, col, row)))).Where(m => m.Mark != null).ToArray();
                Assert.IsTrue(marks.Any(m => m.Mark == "map_boss"), "floor " + floor + " hides its boss");
                foreach (var (mark, at) in marks)
                {
                    Assert.IsTrue(WorldArt.Has(mark), mark);
                    Assert.IsTrue(land.Contains(at), $"floor {floor}: {mark} at {at} off the plan");
                }
            }
        }
    }
}
