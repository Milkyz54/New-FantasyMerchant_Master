using FantasyMerchant.City;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class SynergyNotificationBonusFormatRulesTests
    {
        [Test]
        public void FormatShortLine_ResidentSpending_ShowsPercent()
        {
            var pair = new BuildingSynergyPairJson
            {
                bonusType = "ResidentSpending",
                bonusValue = 0.20f
            };

            string line = SynergyNotificationBonusFormatRules.FormatShortLine(pair);
            StringAssert.Contains("+20% Resident Spending", line);
        }

        [Test]
        public void FormatShortLine_CritRate_ShowsPercent()
        {
            var pair = new BuildingSynergyPairJson
            {
                bonusType = "CritRate",
                bonusValue = 0.03f
            };

            string line = SynergyNotificationBonusFormatRules.FormatShortLine(pair);
            Assert.AreEqual("+3% Crit Rate", line);
        }
    }
}
