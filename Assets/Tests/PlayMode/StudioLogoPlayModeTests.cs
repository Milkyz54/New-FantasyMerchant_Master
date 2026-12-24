#if UNITY_EDITOR
using System.Collections;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public sealed class StudioLogoPlayModeTests
    {
        [UnityTearDown]
        public IEnumerator Clear()
        {
            var left = Object.FindFirstObjectByType<StudioLogoScene>();
            if (left) Object.Destroy(left.gameObject);
            OnboardingTitleScreenModal.Hide();
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            yield return null;
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator Title_WaitsForTheStudio_AndComesOutOfItsLight()
        {
            OnboardingTitleScreenModal.Hide();
            OnboardingSaveBridge.ResetForTests();
            Assert.IsTrue(OnboardingSaveBridge.ShouldShowEntryTitle(), "A fresh start asks for the title.");
            Assert.IsTrue(StudioLogoScene.Play());
            var scene = Object.FindFirstObjectByType<StudioLogoScene>();
            scene.ByHand = true;
            Assert.AreEqual(0f, Time.timeScale, "No game time passes meanwhile.");
            OnboardingEntryRuntimeBridge.ScheduleShowIfNeeded();
            var dust = scene.GetComponentInChildren<StudioLogoDust>();
            int most = 0;
            for (int i = 0; StudioLogoScene.Covers; i++)
            {
                Assert.Less(i, 400, "The logo ends by itself.");
                Assert.IsFalse(OnboardingTitleScreenModal.IsVisible, "The title does not look through before the light.");
                scene.Advance(1f / 30f);
                most = Mathf.Max(most, dust.Count);
                yield return null;
            }
            Assert.Greater(most, 150, "Gold dust flies.");
            Assert.GreaterOrEqual(StudioLogoScene.Clock, StudioLogoRules.Leaves + StudioLogoRules.Dive - .05f);
            for (int i = 0; i < 6; i++) { scene.Advance(1f / 30f); yield return null; }
            Assert.IsTrue(OnboardingTitleScreenModal.IsVisible, "The title stands ready under the light.");
            for (int i = 0; StudioLogoScene.IsVisible; i++)
            {
                Assert.Less(i, 60);
                scene.Advance(1f / 30f);
                yield return null;
            }
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsTrue(OnboardingTitleScreenModal.IsVisible);
        }

        [UnityTest]
        public IEnumerator KeyPressed_GoesStraightToTheLight()
        {
            Assert.IsTrue(StudioLogoScene.Play());
            var scene = Object.FindFirstObjectByType<StudioLogoScene>();
            scene.ByHand = true;
            for (int i = 0; i < 30; i++) scene.Advance(1f / 30f);
            scene.Skip();
            scene.Skip();
            int frames = 0;
            for (; StudioLogoScene.IsVisible; frames++)
            {
                Assert.Less(frames, 90);
                scene.Advance(1f / 30f);
                yield return null;
            }
            Assert.LessOrEqual(frames, 60, "Not longer than two seconds from anywhere.");
        }
    }
}
#endif
