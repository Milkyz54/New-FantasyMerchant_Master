using System.Linq;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class GreatGateTests
    {
        private static readonly string[] Great = { "gate_dungeon", "gate_forest", "gate_lake", "gate_market" };

        [Test]
        public void TheGreatGates_AreDrawnLarge_AndMove()
        {
            foreach (string art in Great)
            {
                Bounds drawn = WorldArt.Get(art).bounds;
                Assert.Greater(drawn.size.x, 10f, art);
                Assert.Greater(drawn.size.y, 7f, art);
                Assert.Less(ZoneGate.Solid(art).x, drawn.size.x + .01f, art);
                Assert.AreEqual(6, WorldArt.Frames("part_" + art + "0").Length, art);
                Assert.Greater(WorldArt.Lamps(art).Count, 0, art + " is dark at night");
            }
            Assert.AreEqual(Vector2.zero, ZoneGate.Solid("gate_home"));
        }

        [Test]
        public void NothingElse_IsLaidOutUnderAGate()
        {
            Vector2 forest = HomeYardLayoutRules.Spots["ForestZoneGate"].Use, market = HomeYardLayoutRules.Spots["CommerceHubGate"].Use;
            foreach (Rect ground in HomeYardLayoutRules.PlotClearings.Concat(HomeYardLayoutRules.AnimalClearings))
                foreach (Vector2 corner in new[] { ground.min, ground.max, ground.center, new Vector2(ground.xMin, ground.yMax), new Vector2(ground.xMax, ground.yMin) })
                {
                    Assert.IsFalse(ZoneGate.Covers("gate_forest", forest, corner, 0f), $"{ground} under the forest gate");
                    Assert.IsFalse(ZoneGate.Covers("gate_market", market, corner, 0f), $"{ground} under the market gate");
                }

            // No path runs behind a building, where the hero would be lost to view.
            void Open(string art, Vector2 use, params WorldPath[] paths)
            {
                foreach (WorldPath path in paths)
                    foreach (Vector2 p in path.Line)
                        Assert.IsFalse(p.y > use.y + ZoneGate.StepUp + .6f && ZoneGate.Covers(art, use, p, -.4f), $"{art} hides the way at {p}");
            }
            Open("gate_forest", forest, HomeYardLayoutRules.Paths.Concat(HomeHillLayoutRules.Lanes).ToArray());
            Open("gate_market", market, HomeYardLayoutRules.Paths.Concat(HomeHillLayoutRules.Lanes).ToArray());
            WorldPath[] woods = ForestScenery.Paths.Concat(ForestHillLayoutRules.Lanes).ToArray();
            Open("gate_dungeon", ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, woods);
            Open("gate_lake", ForestZoneExpandedLayoutRules.LakeGateLocalPosition, woods);
            Open("gate_forest", LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition, LakeShoreLife.Paths.Concat(LakeHillLayoutRules.Lanes).ToArray());
        }

        [Test]
        public void Plants_BendInTheWind_HousesAndFurnitureDoNot()
        {
            foreach (string id in new[] { "grand0", "fir1", "tree0", "birch", "bush0", "bed3", "flowers1", "tallgrass", "wheat0", "g_Tree", "crop_CR001_3" }) Assert.IsTrue(WorldWeather.Sways(id), id);
            foreach (string id in new[] { "bed", "house", "gate_forest", "lamp", "bench", "palm0-0", "hero_merchant", "", null }) Assert.IsFalse(WorldWeather.Sways(id), id);
        }
    }
}
