using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PhaseUnlockPopupCopyRulesTests
    {
        [Test]
        public void Phase2_HasTitleAndBody()
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(PhaseUnlockPopupCopyRules.GetTitle(GamePhase.Phase2)));
            Assert.IsTrue(PhaseUnlockPopupCopyRules.GetBody(GamePhase.Phase2).Contains("city buildings"));
        }

        [Test]
        public void Phase3_HasTitleAndBody()
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(PhaseUnlockPopupCopyRules.GetTitle(GamePhase.Phase3)));
            Assert.IsTrue(PhaseUnlockPopupCopyRules.GetBody(GamePhase.Phase3).Contains("Waste"));
        }
    }
}
