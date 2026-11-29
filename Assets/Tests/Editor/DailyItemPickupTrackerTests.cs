using FantasyMerchant.Inventory;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// "Items collected" in the daily conclusion came from LedgerSystem.RecordTodayItemCollected,
    /// which is only called from farm harvesting, so a dungeon run full of loot reported nothing.
    /// LedgerSystem is a locked file, so this tracker counts what reaches the hero bag instead.
    /// </summary>
    public class DailyItemPickupTrackerTests
    {
        [SetUp]
        [TearDown]
        public void Reset()
        {
            DailyItemPickupTracker.ResetAll();
        }

        [Test]
        public void Record_AddsUpUntilTheDayIsCaptured()
        {
            DailyItemPickupTracker.Record(1);
            DailyItemPickupTracker.Record(3);

            Assert.AreEqual(4, DailyItemPickupTracker.RunningCount);
            Assert.AreEqual(4, DailyItemPickupTracker.CaptureForDay(9));
        }

        [Test]
        public void CaptureTwiceForOneDay_GivesTheSameFigure()
        {
            DailyItemPickupTracker.Record(20);

            Assert.AreEqual(20, DailyItemPickupTracker.CaptureForDay(9));
            Assert.AreEqual(
                20,
                DailyItemPickupTracker.CaptureForDay(9),
                "The daily summary is built twice for one day; the second build must not read zero.");
        }

        [Test]
        public void TheNextDayStartsFromZero()
        {
            DailyItemPickupTracker.Record(20);
            DailyItemPickupTracker.CaptureForDay(9);

            Assert.AreEqual(0, DailyItemPickupTracker.CaptureForDay(10));

            DailyItemPickupTracker.Record(2);
            Assert.AreEqual(2, DailyItemPickupTracker.CaptureForDay(11));
        }

        [Test]
        public void NonPositiveAmounts_AreIgnored()
        {
            DailyItemPickupTracker.Record(0);
            DailyItemPickupTracker.Record(-5);

            Assert.AreEqual(0, DailyItemPickupTracker.RunningCount);
        }
    }
}
