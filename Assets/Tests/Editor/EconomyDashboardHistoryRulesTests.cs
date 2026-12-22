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
        public void SaveLoad_RestoresClosedDaysOnceAndLegacyStartsEmpty()
        {
            for (int i = -3; i <= 5; i++) EconomyDashboardHistoryRules.RecordDayPnl(i);
            var file = new FantasyMerchant.Core.GameSaveFile();
            FantasyMerchant.Core.EconomyV9SaveBridge.PopulateCaptureFields(file);
            var copy = UnityEngine.JsonUtility.FromJson<FantasyMerchant.Core.GameSaveFile>(UnityEngine.JsonUtility.ToJson(file));
            EconomyDashboardHistoryRules.Clear();
            FantasyMerchant.Core.EconomyV9SaveBridge.ApplyFromSaveFile(copy);
            FantasyMerchant.Core.EconomyV9SaveBridge.ApplyFromSaveFile(copy);
            int[] buffer = new int[7];
            EconomyDashboardHistoryRules.CopyPnlValues(buffer, out int written);
            Assert.AreEqual(7, written);
            CollectionAssert.AreEqual(new[] { -1, 0, 1, 2, 3, 4, 5 }, buffer);
            FantasyMerchant.Core.EconomyV9SaveBridge.ApplyFromSaveFile(new FantasyMerchant.Core.GameSaveFile());
            Assert.Zero(EconomyDashboardHistoryRules.Count);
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

        /// <summary>Owner decision 2026-12-19: "Day -1" above "Yesterday" named the same day twice.</summary>
        [Test]
        public void FormatHistoryLines_CountsTheOlderDaysFromToday()
        {
            for (int i = 1; i <= 7; i++)
            {
                EconomyDashboardHistoryRules.RecordDayPnl(i * 10);
            }

            Assert.AreEqual(
                "Day -7: +10G\nDay -6: +20G\nDay -5: +30G\nDay -4: +40G\nDay -3: +50G\nDay -2: +60G\nYesterday: +70G",
                EconomyDashboardHistoryRules.FormatHistoryLines());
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
