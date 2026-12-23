#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The wedding begins with a yes and gives the game back. The yes is only announced here, not lived through, so no saved
    /// relationship is touched.
    /// </summary>
    public class WeddingScenePlayModeTests
    {
        private GameObject host;

        [SetUp]
        public void SetUp()
        {
            LogAssert.ignoreFailingMessages = true;
            Time.timeScale = 1f;
        }

        [TearDown]
        public void TearDown()
        {
            if (Object.FindFirstObjectByType<WeddingScene>() is { } scene && scene) Object.DestroyImmediate(scene.gameObject);
            if (host) Object.Destroy(host);
            Time.timeScale = 1f;
        }

        private IEnumerator Yes(string npc)
        {
            if (!MarriageSystem.Instance) (host = new GameObject("Marriage")).AddComponent<MarriageSystem>();
            Assert.IsTrue(MarriageSystem.Instance);
            Assert.IsTrue(Object.FindFirstObjectByType<WeddingSceneHost>(), "nobody listens for the yes");
            yield return null;
            yield return null;
            var heard = (System.Action<string>)typeof(MarriageSystem).GetField(nameof(MarriageSystem.OnProposalAccepted), BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(MarriageSystem.Instance);
            Assert.IsNotNull(heard, "nobody listens for the yes");
            heard(npc);
            float end = Time.realtimeSinceStartup + WeddingSceneHost.AnswerSeconds + 6f;
            while (!WeddingScene.IsVisible && Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest]
        public IEnumerator Yes_PlaysAllFourShots_ThenTheGameGoesOn()
        {
            yield return Yes("puri");
            Assert.IsTrue(WeddingScene.IsVisible);
            Assert.Zero(Time.timeScale);
            Assert.IsTrue(OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys, "keys would open windows during the wedding");
            var scene = Object.FindFirstObjectByType<WeddingScene>();
            MethodInfo step = typeof(WeddingScene).GetMethod("Step", BindingFlags.Instance | BindingFlags.NonPublic);
            int last = 0, changes = 0;
            for (int i = 0; i < 1200 && WeddingScene.IsVisible; i++)
            {
                step!.Invoke(scene, new object[] { .05f });
                if (i % 40 == 0) yield return null;
                if (!WeddingScene.IsVisible || WeddingScene.ShotIndex == last) continue;
                Assert.AreEqual(last + 1, WeddingScene.ShotIndex, "a shot was left out");
                last = WeddingScene.ShotIndex;
                changes++;
            }
            Assert.AreEqual(3, changes);
            Assert.IsFalse(WeddingScene.IsVisible, "the wedding never ends");
            Assert.AreEqual(1f, Time.timeScale);
            yield return null;
            Assert.IsFalse(Object.FindFirstObjectByType<WeddingScene>());
        }

        [UnityTest]
        public IEnumerator Skip_EndsTheWeddingFromAnyShot()
        {
            yield return Yes("astra");
            Assert.IsTrue(WeddingScene.IsVisible);
            Object.FindFirstObjectByType<WeddingScene>().Skip();
            float end = Time.realtimeSinceStartup + 6f;
            while (WeddingScene.IsVisible && Time.realtimeSinceStartup < end) yield return null;
            Assert.IsFalse(WeddingScene.IsVisible);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator SomeoneWithoutWeddingClothes_IsMarriedWithoutPictures()
        {
            yield return null;
            Assert.IsFalse(WeddingScene.Show("niko"));
            Assert.IsFalse(WeddingScene.IsVisible);
            Assert.AreEqual(1f, Time.timeScale);
        }
    }
}
#endif
