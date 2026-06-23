using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PhaseUnlockPopupShowRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            OnboardingSaveBridge.ResetForTests();
            PhaseUnlockPopupRestoreSuppressBridge.ResetForTests();
        }

        [Test]
        public void ShouldShow_BlockedWhileRestoreSuppressed()
        {
            PhaseUnlockPopupRestoreSuppressBridge.Enter();
            Assert.IsFalse(PhaseUnlockPopupShowRules.ShouldShow(GamePhase.Phase2));
            Assert.IsTrue(PhaseUnlockPopupShowRules.ShouldMarkSeenSilently(GamePhase.Phase2));
        }

        [Test]
        public void ShouldShow_NotRepeatedAfterStepCompleted()
        {
            OnboardingSaveBridge.CompleteStep(PhaseUnlockPopupShowRules.StepId(GamePhase.Phase2));
            Assert.IsFalse(PhaseUnlockPopupShowRules.ShouldShow(GamePhase.Phase2));
        }
    }
}
