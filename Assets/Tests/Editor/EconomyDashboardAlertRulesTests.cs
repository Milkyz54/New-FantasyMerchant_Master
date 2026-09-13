using System.Collections.Generic;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardAlertRulesTests
    {
        [Test]
        public void CollectAlerts_NegativePnl_AddsWarning()
        {
            var snapshot = new EconomyDashboardMetricsSnapshot(
                100,
                10,
                50,
                50,
                1,
                0,
                40);
            var output = new List<string>(4);
            EconomyDashboardAlertRules.CollectAlerts(snapshot, null, false, output);
            Assert.IsTrue(output.Exists(s => s.Contains("negative P&L")));
        }

        [Test]
        public void CollectAlerts_NoIssues_AddsOkLine()
        {
            var snapshot = new EconomyDashboardMetricsSnapshot(
                100,
                50,
                10,
                80,
                5,
                0,
                60);
            var output = new List<string>(4);
            EconomyDashboardAlertRules.CollectAlerts(snapshot, null, false, output);
            Assert.IsTrue(output.Exists(s => s.Contains("no economy alerts")));
        }
    }
}
