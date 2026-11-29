using FantasyMerchant.NPC;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// "Items collected: 1" on days the player picked nothing up was the spouse's daily gift:
    /// MarriageSystem adds it to the legacy inventory and SleepPanel folds that inventory's daily
    /// delta into the figure. The number was right; nothing said where the item came from. This
    /// tracker names it, using the OnDailyGiftFromSpouse event that already existed.
    /// </summary>
    public class DailySpouseGiftTrackerTests
    {
        [SetUp]
        [TearDown]
        public void Reset()
        {
            DailySpouseGiftTracker.ResetAll();
        }

        [Test]
        public void NoGift_ReportsNothing()
        {
            Assert.IsFalse(DailySpouseGiftTracker.TryCaptureForDay(9, out _, out int count));
            Assert.AreEqual(0, count);
        }

        [Test]
        public void AGift_IsNamedForThatDay()
        {
            DailySpouseGiftTracker.Record("Milk");

            Assert.IsTrue(DailySpouseGiftTracker.TryCaptureForDay(9, out string id, out int count));
            Assert.AreEqual("Milk", id);
            Assert.AreEqual(1, count);
        }

        [Test]
        public void CaptureTwiceForOneDay_GivesTheSameAnswer()
        {
            DailySpouseGiftTracker.Record("Milk");
            DailySpouseGiftTracker.TryCaptureForDay(9, out _, out _);

            Assert.IsTrue(
                DailySpouseGiftTracker.TryCaptureForDay(9, out string id, out int count),
                "The daily summary is built twice for one day; the second build must not lose it.");
            Assert.AreEqual("Milk", id);
            Assert.AreEqual(1, count);
        }

        [Test]
        public void TheNextDayStartsClean()
        {
            DailySpouseGiftTracker.Record("Milk");
            DailySpouseGiftTracker.TryCaptureForDay(9, out _, out _);

            Assert.IsFalse(DailySpouseGiftTracker.TryCaptureForDay(10, out _, out int count));
            Assert.AreEqual(0, count);

            DailySpouseGiftTracker.Record("Cucumber");
            Assert.IsTrue(DailySpouseGiftTracker.TryCaptureForDay(11, out string id, out _));
            Assert.AreEqual("Cucumber", id);
        }

        [Test]
        public void BlankGiftIds_AreIgnored()
        {
            DailySpouseGiftTracker.Record(null);
            DailySpouseGiftTracker.Record("   ");

            Assert.IsFalse(DailySpouseGiftTracker.TryCaptureForDay(9, out _, out int count));
            Assert.AreEqual(0, count);
        }
    }
}
