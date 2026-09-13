using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class LoanDelinquencyActionRulesTests
    {
        [Test]
        public void SabotageThreshold_IsThreeDays()
        {
            Assert.AreEqual(3, LoanDelinquencyActionRules.SabotageThresholdDays);
            Assert.AreEqual(1, LoanDelinquencyActionRules.WarningThresholdDays);
        }
    }
}
