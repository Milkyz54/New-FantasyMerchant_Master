using System.Collections;
using System.Reflection;
using FantasyMerchant.Combat;
using FantasyMerchant.NPC;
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
