using FantasyMerchant.Map;
using FantasyMerchant.Sounds;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>What a foot sounds like: the ground of a place, as the rules that lay it out know it.</summary>
    public class SoundStepsTests
    {
        private static string Under(string place, Vector2 at, float winter = 0f, bool house = false) =>
            SoundSteps.Under(new SoundScene { Name = place, InHouse = house, Hour = 12f }, winter, at);

        [Test]
        public void AFoot_SoundsLikeWhatItComesDownOn()
        {
            Assert.AreEqual(SoundSteps.Stone, Under("Main", HomeYardLayoutRules.Road[0].Line[30]), "the road past the house");
            Assert.AreEqual(SoundSteps.Grass, Under("Main", new Vector2(9f, 4f)), "the lane to the garden beds");
            Assert.AreEqual(SoundSteps.Wood, Under("Main", Vector2.zero, house: true), "at home");
            Assert.AreEqual(SoundSteps.Stone, Under("CityIndoor", new Vector2(-1.3f, -20f)), "the avenue of the market");
            Assert.AreEqual(SoundSteps.Grass, Under("CityIndoor", MarketHillLayoutRules.PondMiddle + Vector2.right * 9f), "the lawn beside the pond");
            Assert.AreEqual(SoundSteps.Wood, Under("ForestZone", ForestScenery.BridgeCenter), "the bridge over the brook");
            Assert.AreEqual(SoundSteps.Grass, Under("ForestZone", new Vector2(-10f, -4f)), "the glade");
            Assert.AreEqual(SoundSteps.Sand, Under("LakeZone", new Vector2(-4f, 1f)), "the beach");
            Assert.AreEqual(SoundSteps.Grass, Under("LakeZone", new Vector2(-14f, 26.5f)), "the terrace");
            Assert.AreEqual(SoundSteps.Grass, Under("Barn", Vector2.zero), "straw");
            Assert.AreEqual(SoundSteps.Stone, Under("Dungeon", Vector2.zero));
            Assert.AreEqual(SoundSteps.Wood, Under("ShopInterior_Cake", Vector2.zero));
            Assert.IsNull(Under("Elsewhere", Vector2.zero));
        }

        /// <summary>The walk has eight pictures, 1 to 8 and round again; 0 is standing. A slow machine shows only some of them.</summary>
        [Test]
        public void AFoot_IsHeardOnce_AlsoWhenItsPictureWasLeftOut()
        {
            Assert.AreEqual(SoundSteps.NearFoot, SoundSteps.Down(8, 1));
            Assert.AreEqual(SoundSteps.FarFoot, SoundSteps.Down(4, 5));
            Assert.AreEqual(SoundSteps.FarFoot, SoundSteps.Down(4, 6), "5 was left out");
            Assert.AreEqual(SoundSteps.NearFoot, SoundSteps.Down(7, 2), "8 and 1 were left out");
            Assert.AreEqual(SoundSteps.NearFoot, SoundSteps.Down(4, 1), "both came down, and the last one is heard");
            foreach ((int before, int now) in new[] { (1, 2), (5, 6), (1, 4), (5, 8), (3, 3) }) Assert.AreEqual(0, SoundSteps.Down(before, now), $"{before} to {now}: it was down already");
            for (int before = 0; before <= 8; before++) Assert.AreEqual(0, SoundSteps.Down(before, 0), "standing is quiet");
            Assert.AreEqual(0, SoundSteps.Down(0, 3), "whoever sets out begins in the middle of a step");
            Assert.AreEqual(SoundSteps.FarFoot, SoundSteps.Down(0, 5));

            foreach (float pictures in new[] { .3f, 1f, 1.6f, 2.1f, 3.4f, 3.9f })
            {
                var feet = new System.Collections.Generic.List<int>();
                int last = 0;
                for (float stride = 2f; stride < 82f; stride += pictures)
                {
                    int now = 1 + (int)stride % 8;
                    if (now != last && SoundSteps.Down(last, now) is var foot and > 0) feet.Add(foot);
                    last = now;
                }
                Assert.That(feet.Count, Is.InRange(19, 20), $"{pictures} pictures of the walk at a time");
                for (int i = 1; i < feet.Count; i++) Assert.AreNotEqual(feet[i - 1], feet[i], $"{pictures}: one foot after the other");
            }
        }

        [Test]
        public void EveryBridge_IsWood_AndTheLanesOfTheHills_AreStone()
        {
            foreach (Vector2 bridge in ForestHillLayoutRules.Bridges) Assert.AreEqual(SoundSteps.Wood, Under("ForestZone", bridge), $"forest {bridge}");
            foreach (Vector2 bridge in LakeHillLayoutRules.Bridges) Assert.AreEqual(SoundSteps.Wood, Under("LakeZone", bridge), $"lake {bridge}");
            foreach (var (place, lanes) in new[] { ("ForestZone", ForestHillLayoutRules.Lanes), ("LakeZone", LakeHillLayoutRules.Lanes), ("Main", HomeHillLayoutRules.Lanes), ("CityIndoor", MarketHillLayoutRules.Lanes) })
                for (int i = 0; i < lanes.Length; i++)
                    Assert.That(Under(place, lanes[i].Line[lanes[i].Line.Count / 2]), Is.EqualTo(SoundSteps.Stone).Or.EqualTo(SoundSteps.Wood), $"{place} lane {i}");
        }

        [Test]
        public void InWinter_SnowLiesOnEverythingUnderTheSky_ButTheBridges()
        {
            Assert.AreEqual(SoundSteps.Snow, Under("Main", HomeYardLayoutRules.Road[0].Line[30], 1f));
            Assert.AreEqual(SoundSteps.Snow, Under("ForestZone", new Vector2(-10f, -4f), 1f));
            Assert.AreEqual(SoundSteps.Snow, Under("LakeZone", new Vector2(-4f, 1f), 1f));
            Assert.AreEqual(SoundSteps.Wood, Under("ForestZone", ForestScenery.BridgeCenter, 1f));
            Assert.AreEqual(SoundSteps.Wood, Under("Main", Vector2.zero, 1f, house: true));
            Assert.AreEqual(SoundSteps.Stone, Under("Dungeon", Vector2.zero, 1f));
        }

        [Test]
        public void AStep_IsSofterThanAnythingThatHappens([Values(SoundSteps.Grass, SoundSteps.Sand, SoundSteps.Wood, SoundSteps.Stone, SoundSteps.Snow)] string id)
        {
            SoundRow step = SoundTable.Find(id);
            Assert.IsNotNull(step);
            Assert.IsNotNull(SoundTable.Clip(step), id);
            Assert.Less(step.Loud, SoundTable.Find("blip").Loud * .6f);
            Assert.Less(step.Seconds, .2f, "it is over before the other foot comes down");
        }
    }
}
