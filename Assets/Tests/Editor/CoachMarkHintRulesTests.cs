using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>A tutorial hint leaves by itself after about five seconds, and "Skip tutorial" ends them all (owner, 2026-12-25).</summary>
    public sealed class CoachMarkHintRulesTests
    {
        [SetUp]
        [TearDown]
        public void Clean() => OnboardingSaveBridge.ResetForTests();

        [Test]
        public void EveryHint_StaysFiveToEightSeconds()
        {
            for (int step = 1; step <= OnboardingCoachMarkStepRules.StepCount; step++)
            {
                Assert.That(CoachMarkHintRules.Seconds(OnboardingCoachMarkCopyRules.GetMessage(step)), Is.InRange(5f, 8f), "step " + step);
            }

            Assert.AreEqual(5f, CoachMarkHintRules.Seconds("With the Hoe equipped, press [E] on bare ground in the farm zone to till soil."));
            Assert.AreEqual(5f, CoachMarkHintRules.Seconds(null));
        }

        [Test]
        public void OnlyTheLastStep_IsDoneByReading()
        {
            for (int step = 1; step <= OnboardingCoachMarkStepRules.StepCount; step++)
            {
                Assert.AreEqual(step == OnboardingCoachMarkStepRules.StepCount, CoachMarkHintRules.DoneOnceRead(step), "step " + step);
            }
        }

        [Test]
        public void Skipping_EndsTheHints_ButNotTheStepThatIsRunning()
        {
            OnboardingSaveBridge.MarkCoachMarkStepCompleted(1);
            Assert.IsTrue(CoachMarkHintRules.HintsWanted);
            CoachMarkHintRules.TurnOff();
            Assert.IsFalse(CoachMarkHintRules.HintsWanted);
            Assert.AreEqual(2, OnboardingSaveBridge.GetActiveCoachMarkStep(), "the shops of the first day are open because step 2 is running");

            var file = new GameSaveFile();
            OnboardingSaveBridge.PopulateCaptureFields(file);
            OnboardingSaveBridge.ResetForTests();
            Assert.IsTrue(CoachMarkHintRules.HintsWanted);
            OnboardingSaveBridge.ApplyFromSaveFile(file);
            Assert.IsFalse(CoachMarkHintRules.HintsWanted, "the choice is kept in the save");
        }

        [Test]
        public void AWindow_StaysALittleFurtherThanItWasOpenedFrom()
        {
            Assert.AreEqual(WindowReach.LeastReach, WindowReach.ReachFor(0f));
            Assert.AreEqual(4f + WindowReach.Further, WindowReach.ReachFor(4f));
        }
    }
}
