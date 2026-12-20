using System.Collections;
using System.Reflection;
using FantasyMerchant.Combat;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// Kappa's words and the time left of its blessing needed an object named "Canvas". Only Main has one,
    /// and Kappa lives in the forest. The scene these tests run in has none either.
    /// </summary>
    public sealed class KappaHudPlayModeTests
    {
        private const BindingFlags Priv = BindingFlags.Instance | BindingFlags.NonPublic;

        private GameObject forest;

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(forest);
        }

        [UnityTest]
        public IEnumerator TheTimeLeft_IsOnScreen_AndGoesAwayWhenItRunsOut()
        {
            FieldInfo duration = typeof(KappaBuffSystem).GetField("_buffDurationSeconds", Priv);
            object whole = duration.GetValue(KappaBuffSystem.Instance);
            duration.SetValue(KappaBuffSystem.Instance, 0.5f);
            KappaBuffSystem.Instance.ApplyKappaAtkBuff();
            duration.SetValue(KappaBuffSystem.Instance, whole);
            yield return null;

            Text timer = Shown("KappaBuffTimerText");
            Assert.IsNotNull(timer, "No timer on screen.");
            StringAssert.StartsWith("Kappa ATK buff:", timer.text);

            yield return new WaitForSeconds(0.8f);
            Assert.IsNull(Shown("KappaBuffTimerText"), "The timer stayed after the blessing ran out.");
        }

        [UnityTest]
        public IEnumerator WhatKappaSays_IsOnScreen_AndDoesNotFollowTheHeroOutOfTheForest()
        {
            forest = new GameObject("__KappaHudTest", typeof(BoxCollider2D));
            KappaNpc kappa = forest.AddComponent<KappaNpc>();
            kappa.StartCoroutine((IEnumerator)typeof(KappaNpc).GetMethod("ShowDialog", Priv)
                .Invoke(kappa, new object[] { "Greetings" }));
            yield return null;

            Text words = Shown("KappaDialogText");
            Assert.IsNotNull(words, "Kappa said something and nothing was shown.");
            Assert.AreEqual("Greetings", words.text);

            Object.Destroy(forest);
            yield return null;
            yield return null;
            Assert.IsNull(Shown("KappaDialogText"), "The words stayed on screen without Kappa.");
        }

        /// <summary>The owner met Kappa with the tutorial still running, and its box covered every word.</summary>
        [UnityTest]
        public IEnumerator WhatKappaSays_IsNotUnderTheTutorialBox()
        {
            forest = new GameObject("__KappaHudTest", typeof(BoxCollider2D));
            HighlightOverlay tutorial = new GameObject("__Tutorial").AddComponent<HighlightOverlay>();
            tutorial.transform.SetParent(forest.transform, false);
            tutorial.EnsureBuilt(tutorial.transform);
            tutorial.Present("With the Hoe equipped...", "Next", false, null, null, false);
            KappaNpc kappa = forest.AddComponent<KappaNpc>();
            kappa.StartCoroutine((IEnumerator)typeof(KappaNpc).GetMethod("ShowDialog", Priv)
                .Invoke(kappa, new object[] { "Greetings" }));
            yield return null;
            Canvas.ForceUpdateCanvases();

            Rect words = OnScreen((RectTransform)Shown("KappaDialogText").transform.parent);
            Rect box = OnScreen((RectTransform)Shown("Message").transform.parent);
            Assert.Greater(box.height, 1f, "Test setup: no tutorial box on screen.");
            Assert.IsFalse(words.Overlaps(box), "Kappa's words " + words + " are behind the tutorial box " + box);
        }

        private static Rect OnScreen(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return new Rect(corners[0], corners[2] - corners[0]);
        }

        /// <summary>The harvest goes to the bag the player opens with I, and Kappa only looked in the old store.</summary>
        [UnityTest]
        public IEnumerator ACucumberInTheHerosBag_IsAccepted()
        {
            HeroInventorySystem bag = HeroInventorySystem.Instance;
            Assert.IsNotNull(bag, "Test setup: no hero bag in this session.");
            string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            Assert.IsTrue(bag.TryAddItem(hero, "Cucumber", 1), "Test setup: the bag is full.");
            int before = bag.CountItem(hero, "Cucumber");
            FieldInfo running = typeof(KappaBuffSystem).GetField("buffCoroutine", Priv);

            forest = new GameObject("__KappaHudTest", typeof(BoxCollider2D));
            KappaNpc kappa = forest.AddComponent<KappaNpc>();
            typeof(KappaNpc).GetField("dialogDurationSeconds", Priv).SetValue(kappa, 0.1f);
            kappa.StartCoroutine((IEnumerator)typeof(KappaNpc).GetMethod("InteractRoutine", Priv).Invoke(kappa, null));
            yield return new WaitForSeconds(0.15f);

            Assert.AreEqual(before - 1, bag.CountItem(hero, "Cucumber"), "Kappa did not take the cucumber.");
            Assert.IsNotNull(running.GetValue(KappaBuffSystem.Instance), "Kappa gave no blessing for it.");

            KappaBuffSystem.Instance.StopAllCoroutines();
            running.SetValue(KappaBuffSystem.Instance, null);
            Shown("KappaBuffTimerText")?.gameObject.SetActive(false);
        }

        private static Text Shown(string name)
        {
            foreach (Text text in Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
            {
                if (text.name == name && text.canvas != null && !string.IsNullOrEmpty(text.text))
                {
                    return text;
                }
            }

            return null;
        }
    }
}
