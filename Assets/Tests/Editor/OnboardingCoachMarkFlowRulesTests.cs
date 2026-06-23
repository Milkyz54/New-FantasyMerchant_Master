using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class OnboardingCoachMarkFlowRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            OnboardingSaveBridge.ResetForTests();
        }

        [Test]
        public void AfterEntryComplete_ShowsCoachMarkUntilAllStepsDone()
        {
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();

            Assert.IsTrue(OnboardingCoachMarkFlowRules.WouldShowCoachMark);
            Assert.AreEqual(1, OnboardingSaveBridge.GetActiveCoachMarkStep());

            OnboardingSaveBridge.MarkCoachMarkStepCompleted(1);
            OnboardingSaveBridge.MarkCoachMarkStepCompleted(2);
            Assert.AreEqual(3, OnboardingSaveBridge.GetActiveCoachMarkStep());
            Assert.AreEqual(10, OnboardingCoachMarkStepRules.StepCount);

            OnboardingSaveBridge.MarkCoachMarkComplete();
            Assert.IsFalse(OnboardingCoachMarkFlowRules.WouldShowCoachMark);
            Assert.IsTrue(OnboardingSaveBridge.IsCoachMarkComplete());
        }

        [Test]
        public void ResumeAtStep3_WhenSteps1And2Saved()
        {
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkCoachMarkStepCompleted(1);
            OnboardingSaveBridge.MarkCoachMarkStepCompleted(2);

            Assert.AreEqual(3, OnboardingSaveBridge.GetActiveCoachMarkStep());
            Assert.IsTrue(OnboardingCoachMarkFlowRules.WouldShowCoachMark);
        }

        [Test]
        public void DuringEntryFlow_DoesNotShowCoachMark()
        {
            Assert.IsTrue(OnboardingEntryFlowRules.ShouldScheduleEntryFlow);
            Assert.IsFalse(OnboardingCoachMarkFlowRules.WouldShowCoachMark);
        }
    }
}
