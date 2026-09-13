using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class OnboardingEntryFlowRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            OnboardingSaveBridge.ResetForTests();
        }

        [Test]
        public void FirstSession_ShowsTitleBeforeHeroAndWelcome()
        {
            Assert.IsTrue(OnboardingEntryFlowRules.WouldShowEntryTitle);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryHeroCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
            Assert.IsFalse(OnboardingSaveBridge.IsEntryFlowComplete());
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowWelcomeAfterEntry);
            Assert.IsTrue(OnboardingEntryFlowRules.ShouldScheduleEntryFlow);
            Assert.IsFalse(OnboardingSaveBridge.ShouldShowEntryTitle());
        }

        [Test]
        public void AfterTitle_ShowsHeroCreateOnly()
        {
            OnboardingSaveBridge.MarkEntryTitleSeen();

            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryTitle);
            Assert.IsTrue(OnboardingEntryFlowRules.WouldShowEntryHeroCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowWelcomeAfterEntry);
            Assert.IsFalse(OnboardingSaveBridge.ShouldShowEntryHeroCreate());
        }

        [Test]
        public void AfterHeroCreate_ShowsCharacterCreate()
        {
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();

            Assert.IsFalse(OnboardingSaveBridge.IsEntryFlowComplete());
            Assert.IsTrue(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowWelcomeAfterEntry);
            Assert.IsTrue(OnboardingEntryFlowRules.ShouldScheduleEntryFlow);
        }

        [Test]
        public void AfterCharacterCreate_CompletesEntryAndMarksWelcomeSeen()
        {
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();

            Assert.IsTrue(OnboardingSaveBridge.IsEntryFlowComplete());
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryTitle);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryHeroCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowWelcomeAfterEntry);
            Assert.IsTrue(OnboardingSaveBridge.IsStepCompleted(OnboardingSaveBridge.WelcomeStepId));
            Assert.IsFalse(OnboardingEntryFlowRules.ShouldScheduleEntryFlow);
        }

        [Test]
        public void ExistingProfile_CanForceTitleSelectionForSession()
        {
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.ForceTitleSelectionForSession();

            Assert.IsTrue(OnboardingEntryFlowRules.WouldShowEntryTitle);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryHeroCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
        }
    }
}
