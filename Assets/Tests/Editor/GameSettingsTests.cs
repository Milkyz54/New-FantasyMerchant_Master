using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class GameSettingsTests
    {

        [SetUp]
        public void Before()
        {
            PlayerPrefs.DeleteKey(GameSettings.SoundKey);
            PlayerPrefs.DeleteKey(GameSettings.MiniMapKey);
            OnboardingSaveBridge.ResetForTests();
            MenuPause.Forget();
        }

        [TearDown]
        public void After()
        {
            Before();
            GameSettings.ApplySound();
            Time.timeScale = 1f;
        }

        [Test]
        public void Untouched_TheGameIsAsLoudAsItWasMade_AndTheMapIsShown()
        {
            GameSettings.ApplySound();
            Assert.AreEqual(1f, AudioListener.volume);
            Assert.IsTrue(GameSettings.MiniMap);
        }

        [Test]
        public void Sound_HoldsAtOnce_AndIsKept()
        {
            GameSettings.Sound = 3;
            Assert.AreEqual(.3f, AudioListener.volume, .001f);
            Assert.AreEqual(3, PlayerPrefs.GetInt(GameSettings.SoundKey));
            GameSettings.Sound = 40;
            Assert.AreEqual(1f, AudioListener.volume, "never louder than it was made");
            GameSettings.Sound = 0;
            Assert.AreEqual(0f, AudioListener.volume);
        }

        [Test]
        public void Tips_CanBeTurnedOffAndOnAgain_WithoutTouchingTheOtherSteps()
        {
            OnboardingSaveBridge.CompleteStep("welcome_seen");
            GameSettings.TutorialTips = false;
            Assert.IsFalse(CoachMarkHintRules.HintsWanted);
            GameSettings.TutorialTips = true;
            Assert.IsTrue(CoachMarkHintRules.HintsWanted);
            Assert.IsTrue(OnboardingSaveBridge.IsStepCompleted("welcome_seen"));
        }

        [TestCase(1920, 1080, 1536, 864)]
        [TestCase(1440, 900, 1152, 648)]
        [TestCase(2560, 1080, 1536, 864)]
        public void Window_FitsOnTheScreen(int w, int h, int width, int height) => Assert.AreEqual(new Vector2Int(width, height), GameSettings.WindowFor(w, h));

        [Test]
        public void TheGameStandsStill_UntilTheLastPageIsShut()
        {
            Time.timeScale = 1f;
            MenuPause.Hold();
            MenuPause.Hold();
            Assert.AreEqual(0f, Time.timeScale);
            MenuPause.Release();
            Assert.AreEqual(0f, Time.timeScale, "the menu is still open under the settings");
            Assert.IsTrue(OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys);
            MenuPause.Release();
            Assert.AreEqual(1f, Time.timeScale);
            MenuPause.Release();
            Assert.IsFalse(MenuPause.Held);
        }
    }
}
