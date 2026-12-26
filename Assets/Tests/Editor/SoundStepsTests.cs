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
