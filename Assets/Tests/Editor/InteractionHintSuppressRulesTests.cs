using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class InteractionHintSuppressRulesTests
    {
        [Test]
        public void ShouldSuppressHints_TrueWhenAnyPanelFlag()
        {
            Assert.IsTrue(InteractionHintSuppressRules.ShouldSuppressHints(true, false, false, false, false, false));
            Assert.IsTrue(InteractionHintSuppressRules.ShouldSuppressHints(false, true, false, false, false, false));
        }

        [Test]
        public void ShouldSuppressHints_FalseWhenAllClosed()
        {
            Assert.IsFalse(InteractionHintSuppressRules.ShouldSuppressHints(false, false, false, false, false, false));
        }
    }
}
