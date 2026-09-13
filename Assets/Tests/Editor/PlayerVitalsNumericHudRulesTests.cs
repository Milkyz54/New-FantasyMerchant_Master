using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class PlayerVitalsNumericHudRulesTests
    {
        [Test]
        public void Format_ShowsCurrentOverMax()
        {
            Assert.AreEqual("45/100", PlayerVitalsNumericHudRules.Format(45f, 100f));
            Assert.AreEqual("0/125", PlayerVitalsNumericHudRules.Format(-1f, 125f));
        }
    }
}
