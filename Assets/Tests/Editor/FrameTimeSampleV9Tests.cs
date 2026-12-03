using System.Collections.Generic;
using FantasyMerchant.Tools;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 PERF-1 — the maths behind the frame probe. The probe itself cannot be unit tested (it
    /// measures a real running game, which is the whole point), but the figures it reports can be,
    /// and getting those wrong would be worse than not measuring: a wrong number reads as evidence.
    /// </summary>
    public class FrameTimeSampleV9Tests
    {
        [Test]
        public void SteadySixtyFps_ReadsAsSixtyFps()
        {
            var samples = new List<float>();
            for (int i = 0; i < 600; i++)
            {
                samples.Add(16.67f);
            }

            Assert.AreEqual(16.67f, FrameTimeSampleRules.AverageMs(samples), 0.01f);
            Assert.AreEqual(60f, FrameTimeSampleRules.ToFps(FrameTimeSampleRules.AverageMs(samples)), 0.1f);
            Assert.AreEqual(0, FrameTimeSampleRules.CountHitches(samples, FrameTimeSampleRules.HitchMs));
        }

        /// <summary>
        /// The case the average hides, and the reason the worst-1% figure is reported at all:
        /// 594 good frames and 6 terrible ones still average close to smooth.
        /// </summary>
        [Test]
        public void AFewBadFrames_BarelyMoveTheAverage_ButShowUpInTheWorstOnePercent()
        {
            var samples = new List<float>();
            for (int i = 0; i < 594; i++)
            {
                samples.Add(16.67f);
            }

            for (int i = 0; i < 6; i++)
            {
                samples.Add(120f);
            }

            float avg = FrameTimeSampleRules.AverageMs(samples);
            float worstOnePercent = FrameTimeSampleRules.WorstOnePercentAverageMs(samples);

            Assert.Less(avg, 18f, "The average should still look nearly fine - that is the trap.");
            Assert.AreEqual(120f, worstOnePercent, 0.01f, "The worst 1% must surface the stutter.");
            Assert.AreEqual(6, FrameTimeSampleRules.CountHitches(samples, FrameTimeSampleRules.HitchMs));
        }

        [Test]
        public void WorstOnePercent_TakesAtLeastOneFrame_WhenThereAreFewSamples()
        {
            var samples = new List<float> { 10f, 12f, 50f };
            Assert.AreEqual(50f, FrameTimeSampleRules.WorstOnePercentAverageMs(samples), 0.01f);
        }

        [Test]
        public void EmptyAndNullRuns_ReturnZero_RatherThanThrowOrDivideByZero()
        {
            var empty = new List<float>();
            Assert.AreEqual(0f, FrameTimeSampleRules.AverageMs(empty));
            Assert.AreEqual(0f, FrameTimeSampleRules.MaxMs(empty));
            Assert.AreEqual(0f, FrameTimeSampleRules.WorstOnePercentAverageMs(empty));
            Assert.AreEqual(0, FrameTimeSampleRules.CountHitches(empty, 33.34f));

            Assert.AreEqual(0f, FrameTimeSampleRules.AverageMs(null));
            Assert.AreEqual(0f, FrameTimeSampleRules.MaxMs(null));
            Assert.AreEqual(0f, FrameTimeSampleRules.WorstOnePercentAverageMs(null));
            Assert.AreEqual(0, FrameTimeSampleRules.CountHitches(null, 33.34f));

            Assert.AreEqual(0f, FrameTimeSampleRules.ToFps(0f), "A zero frame time must not divide by zero.");
        }

        [Test]
        public void HitchThreshold_IsThirtyFps()
        {
            Assert.AreEqual(30f, FrameTimeSampleRules.ToFps(FrameTimeSampleRules.HitchMs), 0.05f);
        }

        /// <summary>The probe must not spawn monsters of its own - a number measured against a rig
        /// built for the test would not describe the real fight.</summary>
        [Test]
        public void TheProbeOnlyMeasures_ItDoesNotSpawnAnything()
        {
            string src = System.IO.File.ReadAllText("Assets/Scripts/Tools/MonsterLoadFrameProbe.cs");
            StringAssert.DoesNotContain("Instantiate(", src, "The probe must not create objects.");
            StringAssert.Contains("Time.unscaledDeltaTime", src,
                "Sampling must ignore timeScale, or a pause reads as a performance problem.");
        }
    }
}
