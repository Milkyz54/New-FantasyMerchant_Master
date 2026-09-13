using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CoachMarkDismissStepAdvanceRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            CoachMarkDismissStepAdvanceRules.ResetTransientState();
        }

        [Test]
        public void Step7_AdvancesAfterCalendarDayIncreases()
        {
            Assert.IsFalse(CoachMarkDismissStepAdvanceRules.ShouldAutoAdvanceOnPoll(7, 4, false));
            Assert.IsTrue(CoachMarkDismissStepAdvanceRules.ShouldAutoAdvanceOnPoll(7, 5, false));
        }

        [Test]
        public void Step9_AdvancesOnSellSignal()
        {
            Assert.IsTrue(CoachMarkDismissStepAdvanceRules.ShouldAutoAdvanceOnHeroBagSell(9));
            Assert.IsFalse(CoachMarkDismissStepAdvanceRules.ShouldAutoAdvanceOnHeroBagSell(8));
        }
    }
}
