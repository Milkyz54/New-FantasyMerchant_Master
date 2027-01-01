using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The switch "Reduce motion" on the settings page. Whoever does not touch it sees the game as it was made. Whoever wants it gets told scenes that neither
    /// tremble nor flicker, and they are as long as before and say the same.
    /// </summary>
    public sealed class ReduceMotionTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private const float Tick = 1f / 60f;
        private int kept;

        private static IEnumerable<string> Told => PearlScene.All.Append("down").Concat(SeaTales.All).Concat(PearlSeat.All).Concat(PawScenes.All);

        [SetUp]
        public void Before()
        {
            kept = PlayerPrefs.GetInt(ReduceMotion.Key, -1);
            PlayerPrefs.DeleteKey(ReduceMotion.Key);
        }

        [TearDown]
        public void After()
        {
            if (kept < 0) PlayerPrefs.DeleteKey(ReduceMotion.Key);
            else PlayerPrefs.SetInt(ReduceMotion.Key, kept);
        }

        [Test]
        public void UntilSomebodyAsksForIt_EverythingIsAsItWasMade()
        {
            Assert.IsFalse(ReduceMotion.On);
            Assert.AreEqual((1f, 1f, 1f, 1f), (ReduceMotion.Shaking, ReduceMotion.Light, ReduceMotion.Passing, ReduceMotion.Rocking));
            ReduceMotion.On = true;
            Assert.AreEqual(1, PlayerPrefs.GetInt(ReduceMotion.Key));
            Assert.AreEqual(0f, ReduceMotion.Shaking);
            Assert.That(new[] { ReduceMotion.Light, ReduceMotion.Passing, ReduceMotion.Rocking }, Is.All.InRange(.01f, .5f), "less, but not nothing");
            ReduceMotion.On = false;
            Assert.AreEqual((1f, 1f, 1f, 1f), (ReduceMotion.Shaking, ReduceMotion.Light, ReduceMotion.Passing, ReduceMotion.Rocking));
        }

        [Test]
        public void ABossComesIn_WithoutShakingTheScreen()
        {
            const float roar = BossIntroRules.RoarAt;
            for (float age = 0f; age < BossIntroRules.Seconds; age += Tick)
            {
                float since = age - roar, strong = 4.2f * Mathf.Exp(-since * 2.8f);
                Vector2 shake = since < 0f ? Vector2.zero : new Vector2(Mathf.Sin(since * 61f), Mathf.Sin(since * 47f + 1f)) * strong;
                float flash = since < 0f ? 0f : .09f * Mathf.Clamp01(1f - since / .4f);
                ReduceMotion.On = false;
                Assert.Less((BossIntroRules.Shake(age) - shake).magnitude, .0001f, "the usual scene has changed at " + age);
                Assert.AreEqual(flash, BossIntroRules.Flash(age), .0001f);
                float bars = BossIntroRules.Bars(age), dark = BossIntroRules.Dark(age), ribbon = BossIntroRules.Ribbon(age);
                ReduceMotion.On = true;
                Assert.AreEqual(Vector2.zero, BossIntroRules.Shake(age));
                Assert.AreEqual(1.04f, BossIntroRules.Zoom(age), .0001f, "the view still goes in");
                Assert.AreEqual(flash * .25f, BossIntroRules.Flash(age), .0001f);
                Assert.AreEqual((bars, dark, ribbon), (BossIntroRules.Bars(age), BossIntroRules.Dark(age), BossIntroRules.Ribbon(age)), "something else goes differently");
            }
            ReduceMotion.On = false;
            Assert.AreEqual(1.04f, BossIntroRules.Zoom(0f), .0001f);
            Assert.Greater(BossIntroRules.Zoom(roar + .1f), 1.06f);
        }

        /// <summary>How often a picture as wide as the scene turns round within one second, at most. What shakes does it a dozen times, what lies on a wave hardly ever.</summary>
        private static int Trembling(PearlScene scene, RectTransform stage)
        {
            var wide = stage.GetComponentsInChildren<Image>(true).Where(one => one.sprite && one.rectTransform.sizeDelta.x * Mathf.Abs(one.transform.localScale.x) >= PearlStage.Wide * .8f).ToArray();
            int most = 0;
            foreach (var one in wide)
                for (int axis = 0; axis < 2; axis++)
                {
                    var turns = new Queue<float>();
                    float last = float.NaN, way = 0f;
                    for (float t = 0f; t <= scene.Seconds; t += Tick)
                    {
                        scene.Play(t);
                        float now = one.rectTransform.anchoredPosition[axis];
                        if (now == last) continue;
                        float step = float.IsNaN(last) ? 0f : Mathf.Sign(now - last);
                        if (step * way < 0f) turns.Enqueue(t);
                        if (step != 0f) way = step;
                        last = now;
                        while (turns.Count > 0 && turns.Peek() < t - 1f) turns.Dequeue();
                        most = Mathf.Max(most, turns.Count);
                    }
                }
            return most;
        }

        [Test]
        public void NoToldScene_Trembles([Values] bool calm)
        {
            ReduceMotion.On = calm;
            var shaken = new List<string>();
            foreach (string id in Told)
            {
                var stage = new GameObject(id, typeof(RectTransform));
                try
                {
                    var scene = PearlScene.Of(id);
                    scene.Set((RectTransform)stage.transform);
                    int most = Trembling(scene, (RectTransform)stage.transform);
                    TestContext.WriteLine($"{id}: {scene.Seconds} s, a wide picture turns round {most} times a second");
                    if (most > 3) shaken.Add(id);
                }
                finally { Object.DestroyImmediate(stage); }
            }
            CollectionAssert.AreEquivalent(calm ? new string[0] : new[] { "eye", "rise", SeaTales.Storm }, shaken);
        }

        [Test]
        public void TheSameIsSaid_AndItTakesAsLong()
        {
            foreach (string id in Told)
            {
                string Whole()
                {
                    var stage = new GameObject(id, typeof(RectTransform));
                    try
                    {
                        var scene = PearlScene.Of(id);
                        scene.Set((RectTransform)stage.transform);
                        return scene.Seconds + "|" + string.Join("|", scene.Lines) + "|" + string.Join("|", scene.Cues.Select(one => one.At)) + "|" + string.Join("|", scene.Inks);
                    }
                    finally { Object.DestroyImmediate(stage); }
                }
                ReduceMotion.On = false;
                string before = Whole();
                ReduceMotion.On = true;
                Assert.AreEqual(before, Whole(), id);
            }
        }

        [Test]
        public void LightningOutAtSea_GlowsOnce_AndIsStillSeen()
        {
            foreach (bool calm in new[] { false, true })
            {
                ReduceMotion.On = calm;
                var stage = new GameObject("Storm", typeof(RectTransform));
                try
                {
                    var scene = PearlScene.Of(SeaTales.Storm);
                    scene.Set((RectTransform)stage.transform);
                    object Field(string name) => scene.GetType().GetField(name, Any).GetValue(scene);
                    var lit = ((Actor)Field("lit")).Image;
                    var white = (Image)Field("white");
                    var bolts = ((IEnumerable<Actor>)Field("bolts")).Select(one => one.Image).ToArray();
                    float most = 0f, whitest = 0f, before = 0f;
                    int rises = 0;
                    bool up = false;
                    var seen = new float[bolts.Length];
                    var flicks = new int[bolts.Length];
                    var on = new bool[bolts.Length];
                    for (float t = 0f; t <= scene.Seconds; t += Tick)
                    {
                        scene.Play(t);
                        float now = lit.color.a;
                        if (now > before + .001f && !up) (rises, up) = (rises + 1, true);
                        else if (now < before - .001f) up = false;
                        (before, most, whitest) = (now, Mathf.Max(most, now), Mathf.Max(whitest, white.color.a));
                        for (int i = 0; i < bolts.Length; i++)
                        {
                            if (bolts[i].enabled) seen[i] += Tick;
                            if (bolts[i].enabled && !on[i]) flicks[i]++;
                            on[i] = bolts[i].enabled;
                        }
                    }
                    Assert.That(seen, Is.All.GreaterThan(.2f), "a bolt is not seen, calm: " + calm);
                    if (calm)
                    {
                        Assert.LessOrEqual(most, .25f);
                        Assert.Greater(most, .15f, "there is no light at all");
                        Assert.AreEqual(0f, whitest);
                        Assert.AreEqual(2, rises, "the sky flickers");
                        Assert.That(flicks, Is.All.EqualTo(1), "a bolt flickers");
                    }
                    else
                    {
                        Assert.AreEqual(1f, most);
                        Assert.AreEqual(.22f, whitest, .001f);
                        Assert.AreEqual(4, rises, "the usual scene has changed");
                    }
                }
                finally { Object.DestroyImmediate(stage); }
            }
        }
    }
}
