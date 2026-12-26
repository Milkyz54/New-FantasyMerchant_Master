using FantasyMerchant.Fishing;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Owner 2026-12-26: the fishing game is looked over, and a hero who rests (Z) is seen sitting.</summary>
    public sealed class FishingAndRestLookTests
    {
        private static readonly string[] Heroes = { "hero", "hero_HR001", "hero_HR002", "hero_HR003", "hero_HR004", "hero_HR005", "hero_HR006" };
        private GameObject made;

        [TearDown]
        public void TearDown()
        {
            if (made) Object.DestroyImmediate(made);
        }

        [Test]
        public void TheRarerTheWater_TheFasterTheFloatRuns()                    // PHASE1_LakeZone.md, 2.2
        {
            made = new GameObject("__FishingTest_Bar");
            var bar = made.AddComponent<FishingMiniGameUI>();
            float common = bar.GetIndicatorSpeed(FishRarity.Common), rare = bar.GetIndicatorSpeed(FishRarity.Rare), legendary = bar.GetIndicatorSpeed(FishRarity.Legendary);
            Assert.Greater(common, 0f);
            Assert.Greater(rare, common, "rare fish are no quicker");
            Assert.Greater(legendary, rare, "legendary fish are no quicker");
            // The float is never over the green for less than a blink of an eye: a person can still hit it.
            foreach (FishRarity kind in new[] { FishRarity.Common, FishRarity.Rare, FishRarity.Legendary })
                Assert.Greater(bar.GetGreenZoneWidth(kind) / bar.GetIndicatorSpeed(kind), .05f, $"nobody can hit {kind}");
        }

        [Test]
        public void FromEverySpotOnThePier_TheFloatLiesInOpenWater()
        {
            made = new GameObject("ForestRoot");
            var sea = new GameObject("SeaZone");
            sea.transform.SetParent(made.transform, false);
            sea.transform.localPosition = LakeZoneBiomeLayoutRules.SeaZoneLocalPosition;
            sea.transform.localScale = LakeZoneBiomeLayoutRules.SeaZoneScale;
            var pier = new GameObject(LakeZoneContentLayoutRules.BridgeRootName);
            pier.transform.SetParent(made.transform, false);
            pier.transform.localPosition = LakeZoneContentLayoutRules.BridgeRootLocalPosition;
            int stood = 0;
            for (float x = 5.4f; x < 21f; x += .1f)
                for (float y = -7f; y < -3f; y += .5f)
                {
                    if (!LakeBridgeWalkableRules.IsOnBridgeAtWorld(new Vector3(x, y))) continue;
                    stood++;
                    foreach (float facing in new[] { -1f, 1f })
                    {
                        Vector2 water = FishingFloatRules.WaterFor(new Vector2(x, y), facing);
                        Assert.IsTrue(LakeBridgeWalkableRules.BlocksHeroMovement(water), $"the float of somebody at {x:0.0}, {y:0.0} lies on the pier or the beach: {water}");
                        Assert.Greater((water - new Vector2(11.6f, -8.4f)).magnitude, .7f, $"the float of somebody at {x:0.0}, {y:0.0} lies in the buoy");
                        Assert.Less(Mathf.Abs(water.x - x), 5f, "nobody throws that far");
                    }
                }
            Assert.Greater(stood, 300);
        }

        [Test]
        public void EveryHero_HasAPictureOfSitting_WithTheFeetWhereTheyStood()
        {
            MerchantLook.Wear(MerchantLook.Current);
            foreach (string hero in Heroes)
            {
                Sprite stands = WorldArt.Get(hero + "-0");
                Sprite[] sits = WorldArt.Frames(hero + WorldArtSkin.SitSuffix);
                Assert.IsNotNull(stands, hero);
                Assert.AreEqual(3, sits.Length, hero + ": breathing in, breathing out and a blink");
                foreach (Sprite one in sits)
                {
                    Assert.AreEqual(stands.pivot, one.pivot, one.name);
                    Assert.AreEqual(stands.rect.size, one.rect.size, one.name);
                }
            }
        }

        [Test]
        public void BothRodsAndTheFloat_AreDrawn()
        {
            foreach (string rod in new[] { "FishingRod", "RareFishingRod" })
                for (int bend = 0; bend < 3; bend++) Assert.IsTrue(WorldArt.Has($"rod_{rod}-{bend}"), $"{rod}, bent {bend}");
            foreach (string id in new[] { "bob-0", "bob-1", "bob_air", "w_star-0", "splash-0" }) Assert.IsTrue(WorldArt.Has(id), id);
        }
    }
}
