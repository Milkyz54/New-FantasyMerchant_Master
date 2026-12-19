using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardHistoryRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            EconomyDashboardHistoryRules.Clear();
        }

        [Test]
        public void RecordDayPnl_KeepsLastSevenDays()
        {
            for (int i = 1; i <= 8; i++)
            {
                EconomyDashboardHistoryRules.RecordDayPnl(i * 10);
            }

            Assert.AreEqual(7, EconomyDashboardHistoryRules.Count);
            var buffer = new int[7];
            EconomyDashboardHistoryRules.CopyPnlValues(buffer, out int written);
            Assert.AreEqual(7, written);
            Assert.AreEqual(20, buffer[0]);
            Assert.AreEqual(80, buffer[6]);
        }

        /// <summary>Owner decision 2026-12-19: the row read "Today: -87G" on a morning whose own P&amp;L was 0.</summary>
        [Test]
        public void FormatHistoryLines_CallsTheLastDayThatEndedYesterday()
        {
            EconomyDashboardHistoryRules.RecordDayPnl(15);
            string text = EconomyDashboardHistoryRules.FormatHistoryLines();
            Assert.AreEqual("Yesterday: +15G", text);
        }

        [Test]
        public void Clear_ResetsCount()
        {
            EconomyDashboardHistoryRules.RecordDayPnl(5);
            EconomyDashboardHistoryRules.Clear();
            Assert.AreEqual(0, EconomyDashboardHistoryRules.Count);
        }
    }
}
