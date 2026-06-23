using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class OnboardingSaveBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            OnboardingSaveBridge.ResetForTests();
        }

        [Test]
        public void PopulateAndApply_RoundTripsFirstSessionAndSteps()
        {
            OnboardingSaveBridge.CompleteStep("coach_farm");
            OnboardingSaveBridge.MarkWelcomeSeen();

            var file = new GameSaveFile();
            OnboardingSaveBridge.PopulateCaptureFields(file);

            Assert.IsFalse(file.isFirstSession);
            Assert.AreEqual(2, file.completedOnboardingSteps.Length);

            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.ApplyFromSaveFile(file);

            Assert.IsFalse(OnboardingSaveBridge.IsFirstSession);
            Assert.IsTrue(OnboardingSaveBridge.IsStepCompleted(OnboardingSaveBridge.WelcomeStepId));
            Assert.IsTrue(OnboardingSaveBridge.IsStepCompleted("coach_farm"));
        }

        [Test]
        public void ShouldShowWelcomeModal_WhenFirstSessionAndNotSeen()
        {
            Assert.IsFalse(OnboardingSaveBridge.ShouldShowWelcomeModal());
        }

        [Test]
        public void GameSaveWireBridge_ApplyFromSaveFile_DoesNotThrow()
        {
            var file = new GameSaveFile { isFirstSession = true };
            Assert.DoesNotThrow(() => OnboardingGameSaveWireBridge.ApplyFromSaveFile(file));
        }
    }
}
