using System;
using System.Linq;
using FantasyMerchant.House;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HouseCorgiTests
    {
        private string kept;

        [SetUp]
        public void Keep() => kept = PlayerPrefs.HasKey(HouseCorgiRules.PlayerPrefsKey) ? PlayerPrefs.GetString(HouseCorgiRules.PlayerPrefsKey) : null;

        [TearDown]
        public void PutBack()
        {
            if (kept == null) PlayerPrefs.DeleteKey(HouseCorgiRules.PlayerPrefsKey);
            else PlayerPrefs.SetString(HouseCorgiRules.PlayerPrefsKey, kept);
        }

        [Test]
        public void ItSleepsAtNight_AndIsNeverStillAllDay()
        {
            for (int hour = 0; hour < 24; hour++)
            {
                bool night = hour >= 21 || hour < 6;
                Assert.AreEqual(night, HouseCorgiRules.Asleep(hour), hour.ToString());
                var seen = Enumerable.Range(0, 101).Select(i => HouseCorgiRules.Next(hour, i / 100f, CorgiDoing.Sit)).Distinct().ToArray();
                if (night) Assert.AreEqual(new[] { CorgiDoing.Sleep }, seen);
                else
                {
                    Assert.Greater(seen.Length, 6, $"it does little at {hour}");
                    CollectionAssert.DoesNotContain(seen, CorgiDoing.Sit, "the same thing twice");
                    CollectionAssert.DoesNotContain(seen, CorgiDoing.Sleep);
                }
            }
            Assert.AreEqual(3, Enumerable.Range(0, 24).Count(HouseCorgiRules.MealAt));
            Assert.IsFalse(Enumerable.Range(0, 24).Any(h => HouseCorgiRules.MealAt(h) && HouseCorgiRules.Asleep(h)));
        }

        [Test]
        public void ItHasSomethingToSay_InPlainEnglish_ForEveryMoment()
        {
            foreach (string moment in new[]
                     {
                         "morning", "door", "day", "evening", "meal", "hungry", "play", "spin", "sniff", "scratch", "stroke", "friend", "late", "sleeptalk", "rain", "snow", "hot",
                     })
            {
                Assert.GreaterOrEqual(HouseCorgiRules.Lines(moment).Count, 2, moment);
                foreach (string line in HouseCorgiRules.Lines(moment))
                {
                    Assert.LessOrEqual(line.Length, 80, line);
                    Assert.IsTrue(line.All(c => c is >= ' ' and <= '~'), line);
                }
                string first = HouseCorgiRules.Pick(moment, 0f, null);
                Assert.AreNotEqual(first, HouseCorgiRules.Pick(moment, 0f, first), "says the same twice");
            }
            for (int hour = 6; hour < 21; hour++)
                for (float roll = 0f; roll <= 1f; roll += .05f)
                    foreach (int bond in new[] { 0, 100 })
                        foreach (bool wet in new[] { false, true })
                            Assert.IsNotEmpty(HouseCorgiRules.Lines(HouseCorgiRules.Topic(hour, wet, false, !wet, bond, roll)));
            Assert.AreEqual("a, b", HouseCorgiRules.Read("moment,line\r\nday,a, b\r\n")["day"][0]);
        }

        [Test]
        public void AStrokeRaisesTheBond_UpToAHundred()
        {
            PlayerPrefs.DeleteKey(HouseCorgiRules.PlayerPrefsKey);
            Assert.Zero(HouseCorgiRules.Bond);
            Assert.AreEqual(1, HouseCorgiRules.Stroked());
            Assert.AreEqual(1, HouseCorgiRules.Bond);
            PlayerPrefs.SetString(HouseCorgiRules.PlayerPrefsKey, "100");
            Assert.AreEqual(100, HouseCorgiRules.Stroked());
            PlayerPrefs.SetString(HouseCorgiRules.PlayerPrefsKey, "nonsense");
            Assert.Zero(HouseCorgiRules.Bond);
        }

        [Test]
        public void EveryPoseIsDrawn_AndEveryHeroCanKneelToIt()
        {
            foreach (var (pose, frames) in new[]
                     {
                         ("walk", 6), ("stand", 4), ("look", 4), ("sniff", 4), ("eat", 4), ("bark", 2), ("sit", 4), ("pant", 4), ("love", 6), ("talk", 4), ("face", 4), ("scratch", 4), ("lie", 4), ("flop", 4),
                         ("back", 4), ("play", 4), ("stretch", 4), ("sleep", 4), ("ball", 4),
                     })
                Assert.AreEqual(frames, WorldArt.Frames("corgi_" + pose).Length, pose);
            foreach (string thing in new[] { "corgi_bed", "corgi_bed_rim", "corgi_bowl", "corgi_bowl_full", "corgi_z" }) Assert.IsTrue(WorldArt.Has(thing), thing);
            for (int hero = 1; hero <= 6; hero++) Assert.AreEqual(WorldArms.Poses, WorldArt.Frames($"hero_HR00{hero}{WorldArms.Suffix}").Length, "hero " + hero);
        }
    }
}
