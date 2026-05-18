using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WinterForestDailySummaryTrackerTests
    {
        [TearDown]
        public void TearDown()
        {
            WinterForestDailySummaryTracker.ResetDay();
        }

        [Test]
        public void RecordPickup_IncrementsDailyCount()
        {
            WinterForestDailySummaryTracker.RecordPickup(2);
            Assert.AreEqual(2, WinterForestDailySummaryTracker.DailyCollectedCount);
        }

        [Test]
        public void CaptureForDailySummary_ReturnsCountBeforeReset()
        {
            WinterForestDailySummaryTracker.RecordPickup(1);
            Assert.AreEqual(1, WinterForestDailySummaryTracker.CaptureForDailySummary());
            WinterForestDailySummaryTracker.ResetDay();
            Assert.AreEqual(0, WinterForestDailySummaryTracker.CaptureForDailySummary());
        }
    }
}
