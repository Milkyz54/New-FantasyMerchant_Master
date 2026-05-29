using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardSparklineRulesTests
    {
        [Test]
        public void BuildFromPnlValues_ReturnsBarPerDay()
        {
            int[] values = { 0, 10, 20, 30 };
            string spark = EconomyDashboardSparklineRules.BuildFromPnlValues(values, values.Length);
            Assert.AreEqual(4, spark.Length);
        }

        [Test]
        public void BuildFromPnlValues_FlatValues_UsesMiddleBar()
        {
            int[] values = { 5, 5, 5 };
            string spark = EconomyDashboardSparklineRules.BuildFromPnlValues(values, values.Length);
            Assert.AreEqual("---", spark);
        }

        [Test]
        public void BuildFromPnlValues_Empty_ReturnsPlaceholder()
        {
            Assert.AreEqual("(no trend data)", EconomyDashboardSparklineRules.BuildFromPnlValues(null, 0));
        }
    }
}
