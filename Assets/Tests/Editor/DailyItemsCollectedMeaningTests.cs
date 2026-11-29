using FantasyMerchant.Inventory;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// "Items collected" means what the player picked up — dungeon, world, beach — and nothing else
    /// (owner's decision, 2026-11-29). Spouse gifts, boss loot and farm harvest each have their own
    /// line on the same screen, so folding them in would report them twice.
    ///
    /// It used to be Mathf.Max over seven overlapping estimates. The hero bag delta already contained
    /// the dungeon, world and mushroom counts and also counted anything bought, so the figure was
    /// wrong in both directions at once: it described one source several times and dropped a gift
    /// that arrived through another. Summing them instead would have inflated it three or four fold,
    /// which is why Max was there — it was a defence, not a mistake.
    ///
    /// These cover the counter that now owns the figure.
    /// </summary>
    public class DailyItemsCollectedMeaningTests
    {
        [SetUp]
        public void SetUp()
        {
            DailyItemPickupTracker.ResetAll();
        }

        [TearDown]
        public void TearDown()
        {
            DailyItemPickupTracker.ResetAll();
        }

        [Test]
        public void EveryPickupIsCountedOnce()
        {
            DailyItemPickupTracker.Record(3);
            DailyItemPickupTracker.Record(7);

            Assert.AreEqual(10, DailyItemPickupTracker.CaptureForDay(1), "Pickups add up; they do not compete.");
        }

        [Test]
        public void PickingUpNothingReportsNothing()
        {
            // The old figure read 1 on days the player picked nothing up, because a spouse gift
            // landing in the main store moved that store's daily delta.
            Assert.AreEqual(0, DailyItemPickupTracker.CaptureForDay(1));
        }

        [Test]
        public void AskingTwiceForTheSameDayGivesTheSameAnswer()
        {
            // The daily summary is built twice for one day; the second build must not read zero.
            DailyItemPickupTracker.Record(5);

            Assert.AreEqual(5, DailyItemPickupTracker.CaptureForDay(9));
            Assert.AreEqual(5, DailyItemPickupTracker.CaptureForDay(9));
        }

        [Test]
        public void ANewDayStartsFromZero()
        {
            DailyItemPickupTracker.Record(4);
            Assert.AreEqual(4, DailyItemPickupTracker.CaptureForDay(1));

            Assert.AreEqual(0, DailyItemPickupTracker.CaptureForDay(2), "Yesterday must not carry over.");

            DailyItemPickupTracker.Record(2);
            Assert.AreEqual(2, DailyItemPickupTracker.CaptureForDay(3));
        }

        [Test]
        public void NonPositiveRecordsAreIgnored()
        {
            DailyItemPickupTracker.Record(0);
            DailyItemPickupTracker.Record(-5);

            Assert.AreEqual(0, DailyItemPickupTracker.CaptureForDay(1));
        }
    }
}
