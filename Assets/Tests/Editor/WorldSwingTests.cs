using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>A hero's weapon goes from one place to the next without a jump, in step with the light painted behind it (owner 2026-12-26).</summary>
    public sealed class WorldSwingTests
    {
        private static readonly string[] Heroes = { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" };
        private const float Frame = 1f / 60f;

        private static float Turned(WorldSwing.Grip a, WorldSwing.Grip b) => Mathf.Abs(a.Points - b.Points);

        [Test]
        public void ThreeBlowsInARow_AreOneMovement()
        {
            foreach (string hero in Heroes)
                foreach (float lower in new[] { 0f, -45f, 90f })
                {
                    WorldSwing.Grip at = default;
                    bool holds = false;
                    foreach ((bool back, bool great) in new[] { (false, false), (true, false), (false, true), (true, false), (false, false) })
                    {
                        WorldSwing.Blow blow = WorldSwing.Of(hero, back, great);
                        WorldSwing.Grip first = holds ? new WorldSwing.Grip(at.Points - lower, at.Reach) : blow.From;
                        if (!holds) at = blow.At(0f, first, lower);
                        for (float age = 0f; age < .4f; age += Frame)
                        {
                            WorldSwing.Grip now = blow.At(age, first, lower);
                            Assert.Less(Turned(at, now), 95f, $"{hero}'s weapon jumps at {age:0.000} s (back {back}, great {great}, aimed {lower})");
                            Assert.That(now.Pose, Is.InRange(0, WorldSwing.Poses - 1));
                            at = now;
                        }
                        holds = true;
                    }
                }
        }

        [Test]
        public void AfterTheBlow_TheWeaponWaitsForTheNextOne_AndIsThenPutAway()
        {
            foreach (string hero in Heroes)
                for (int kind = 0; kind < 3; kind++)
                {
                    WorldSwing.Blow blow = WorldSwing.Of(hero, kind == 1, kind == 2);
                    Assert.Less(Turned(blow.At(WorldSwing.Rest - .06f, blow.From, 0f), blow.At(WorldSwing.Rest, blow.From, 0f)), 4f, hero + " does not keep still");
                    Assert.AreEqual(14, blow.At(WorldSwing.Away - .001f, blow.From, 90f).Pose, hero + " does not put the weapon away at the hip");
                    Assert.Less(blow.Lands, blow.Over, hero);
                    Assert.LessOrEqual(blow.Over, .4f, hero + " is not ready for the next blow");
                }
        }

        [Test]
        public void ALeap_GoesUpAndComesBackToTheSpot()
        {
            foreach (string hero in Heroes)
            {
                WorldSwing.Blow blow = WorldSwing.Of(hero, great: true);
                float most = 0f;
                Vector2 was = Vector2.zero;
                for (float age = 0f; age <= blow.Over + Frame; age += Frame)
                {
                    Vector2 now = blow.Leap(age);
                    Assert.Less((now - was).magnitude, .27f, $"{hero} jerks at {age:0.000} s");
                    most = Mathf.Max(most, now.magnitude);
                    was = now;
                }
                Assert.Greater(most, .25f, hero + " does not leap");
                Assert.Less(was.magnitude, .001f, hero + " does not come back");
                Assert.AreEqual(Vector2.zero, WorldSwing.Of(hero).Leap(.1f), hero + " leaps for a plain blow");
            }
        }

        // skills.py: crescent(s, cx, cy, R, T, a0, a1, t, …), head = a0 + (a1 - a0) * ease(t * 1.9)
        [TestCase("HR000", "merchant", 8)]
        [TestCase("HR001", "warrior", 8)]
        public void TheBlade_IsAtTheFrontOfItsLight(string hero, string painter, int old)
        {
            Match drawn = Regex.Match(Painted("skills.py"), @"def " + painter + @"\(f, n\):.*?crescent\(s, cx, cy, \d+, \d+, (-?\d+), (-?\d+), t,", RegexOptions.Singleline);
            Assert.IsTrue(drawn.Success, "the painter has changed");
            float from = float.Parse(drawn.Groups[1].Value), to = float.Parse(drawn.Groups[2].Value);
            WorldSwing.Blow blow = WorldSwing.Of(hero);
            for (float age = .005f; age < .3f; age += Frame)
            {
                float k = 1f - Mathf.Clamp01(age / (old / 22f) * 1.9f), head = from + (to - from) * (1f - k * k * k);
                Assert.AreEqual(head, blow.At(blow.Light + age, blow.From, 0f).Points, 2f, $"{hero} after {age:0.000} s");
            }
        }

        [Test]
        public void TheHands_AreWhereTheyAreDrawn()
        {
            string arc = Regex.Match(Painted("folk.py"), @"^ARC = \((.*?)\)\)\s*$", RegexOptions.Singleline | RegexOptions.Multiline).Groups[1].Value + ")";
            Vector2[] drawn = Regex.Matches(arc, @"\((\d+), (\d+), \d+, \d+, -?\d+, -?\d+, \d+\)").Select(m => new Vector2(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value))).ToArray();
            CollectionAssert.AreEqual(Enumerable.Range(0, WorldSwing.Poses).Select(WorldSwing.Hand).ToArray(), drawn);
        }

        private static string Painted(string file) => File.ReadAllText("Doc/Dev/PixelArt/" + file);
    }
}
