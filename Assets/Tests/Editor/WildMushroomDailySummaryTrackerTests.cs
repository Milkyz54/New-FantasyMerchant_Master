using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WildMushroomDailySummaryTrackerTests
    {
        [TearDown]
        public void TearDown()
        {
            WildMushroomDailySummaryTracker.ResetDay();
        }

        [Test]
        public void RecordPickup_IncrementsDailyCount()
        {
            WildMushroomDailySummaryTracker.RecordPickup(2);
            Assert.AreEqual(2, WildMushroomDailySummaryTracker.DailyCollectedCount);
        }

        [Test]
        public void ResetDay_ClearsDailyCount()
        {
            WildMushroomDailySummaryTracker.RecordPickup(1);
            WildMushroomDailySummaryTracker.ResetDay();
            Assert.AreEqual(0, WildMushroomDailySummaryTracker.DailyCollectedCount);
        }

        [Test]
        public void CaptureForDailySummary_ReturnsCurrentCountBeforeReset()
        {
            WildMushroomDailySummaryTracker.RecordPickup(3);
            Assert.AreEqual(3, WildMushroomDailySummaryTracker.CaptureForDailySummary());
            WildMushroomDailySummaryTracker.ResetDay();
            Assert.AreEqual(0, WildMushroomDailySummaryTracker.CaptureForDailySummary());
        }
    }
}
