using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC — the 30-day month report (owner decision 2026-11-29: GameClock's DaysPerMonth, not the
    /// 40-day season on the HUD). LedgerSystem keeps only the current day and is a locked file, so
    /// these totals are accumulated here instead.
    /// </summary>
    public class MonthlySummaryRulesTests
    {
        private static MonthlyDayRecord Day(int n, int earned, int spent, int hearts = 0)
        {
            return new MonthlyDayRecord
            {
                DayNumber = n,
                GoldEarned = earned,
                GoldSpent = spent,
                ItemsCollected = 2,
                DungeonsCleared = 1,
                FarmCropUnits = 3,
                BossHearts = hearts,
                BossGold = 50,
                WildMushrooms = 1,
                WinterResources = 0
            };
        }

        [Test]
        public void Accumulate_AddsEveryColumn()
        {
            MonthlyTotals t = default;
            t = MonthlySummaryRules.Accumulate(t, Day(1, 100, 40, hearts: 1));
            t = MonthlySummaryRules.Accumulate(t, Day(2, 200, 60));

            Assert.AreEqual(2, t.DaysRecorded);
            Assert.AreEqual(300, t.GoldEarned);
            Assert.AreEqual(100, t.GoldSpent);
            Assert.AreEqual(200, t.NetProfit);
            Assert.AreEqual(4, t.ItemsCollected);
            Assert.AreEqual(2, t.DungeonsCleared);
            Assert.AreEqual(6, t.FarmCropUnits);
            Assert.AreEqual(1, t.BossHearts);
            Assert.AreEqual(100, t.BossGold);
        }

        [Test]
        public void BestDay_TracksTheHighestNet_NotTheHighestEarnings()
        {
            MonthlyTotals t = default;
            t = MonthlySummaryRules.Accumulate(t, Day(1, 500, 480)); // earns most, nets 20
            t = MonthlySummaryRules.Accumulate(t, Day(2, 120, 10));  // earns less, nets 110

            Assert.AreEqual(2, t.BestDayNumber);
            Assert.AreEqual(110, t.BestDayNetProfit);
        }

        [Test]
        public void AveragePerDay_RoundsDown_AndSurvivesAnEmptyMonth()
        {
            MonthlyTotals t = default;
            t = MonthlySummaryRules.Accumulate(t, Day(1, 100, 0));
            t = MonthlySummaryRules.Accumulate(t, Day(2, 101, 0));

            Assert.AreEqual(100, MonthlySummaryRules.ResolveAverageNetPerDay(t)); // 201 / 2 = 100.5
            Assert.AreEqual(0, MonthlySummaryRules.ResolveAverageNetPerDay(default));
        }

        [Test]
        public void NegativeFigures_AreTreatedAsZero_NotSubtracted()
        {
            MonthlyTotals t = default;
            t = MonthlySummaryRules.Accumulate(t, new MonthlyDayRecord
            {
                DayNumber = 1,
                GoldEarned = -50,
                ItemsCollected = -3
            });

            Assert.AreEqual(0, t.GoldEarned);
            Assert.AreEqual(0, t.ItemsCollected);
        }

        [Test]
        public void Report_NamesTheMonthAndTheHeadlineFigures()
        {
            MonthlyTotals t = default;
            t = MonthlySummaryRules.Accumulate(t, Day(1, 100, 40, hearts: 2));

            string report = MonthlySummaryRules.BuildReport(3, t);

            StringAssert.Contains("Month 3 Summary", report);
            StringAssert.Contains("Net profit: 60", report);
            StringAssert.Contains("Boss hearts: 2", report);
            StringAssert.Contains("Days recorded: 1", report);
        }

        [Test]
        public void Report_SaysSoWhenNothingWasRecorded()
        {
            string report = MonthlySummaryRules.BuildReport(1, default);

            StringAssert.Contains("No days were recorded", report);
        }

        [Test]
        public void Tracker_IgnoresTheSameDayTwice()
        {
            MonthlySummaryTracker.ResetMonth();

            Assert.IsTrue(MonthlySummaryTracker.CaptureDay(Day(1, 100, 0)));
            Assert.IsFalse(
                MonthlySummaryTracker.CaptureDay(Day(1, 100, 0)),
                "DailySummaryPanel can be shown twice for one day; it must not count twice.");
            Assert.IsTrue(MonthlySummaryTracker.CaptureDay(Day(2, 100, 0)));

            Assert.AreEqual(2, MonthlySummaryTracker.Totals.DaysRecorded);
            Assert.AreEqual(200, MonthlySummaryTracker.Totals.GoldEarned);

            MonthlySummaryTracker.ResetMonth();
        }

        [Test]
        public void MonthEnd_IsEveryThirtiethDay()
        {
            Assert.IsTrue(MonthlySummaryRules.IsMonthEndDay(30));
            Assert.IsTrue(MonthlySummaryRules.IsMonthEndDay(60));
            Assert.IsFalse(MonthlySummaryRules.IsMonthEndDay(29));
            Assert.IsFalse(MonthlySummaryRules.IsMonthEndDay(31));
            Assert.IsFalse(MonthlySummaryRules.IsMonthEndDay(0));
        }

        [Test]
        public void MonthNumber_CountsFromDayOne()
        {
            Assert.AreEqual(1, MonthlySummaryRules.ResolveMonthNumber(1));
            Assert.AreEqual(1, MonthlySummaryRules.ResolveMonthNumber(30));
            Assert.AreEqual(2, MonthlySummaryRules.ResolveMonthNumber(31));
            Assert.AreEqual(3, MonthlySummaryRules.ResolveMonthNumber(90));
            Assert.AreEqual(1, MonthlySummaryRules.ResolveMonthNumber(0));
        }

        [Test]
        public void Tracker_FiresTheReportOnDayThirty_AndStartsOver()
        {
            MonthlySummaryTracker.ResetMonth();
            int firedMonth = -1;
            string firedReport = null;
            System.Action<int, string> handler = (m, r) => { firedMonth = m; firedReport = r; };
            MonthlySummaryTracker.MonthCompleted += handler;

            try
            {
                for (int d = 1; d <= 29; d++)
                {
                    MonthlySummaryTracker.CaptureDay(Day(d, 10, 0));
                }

                Assert.AreEqual(-1, firedMonth, "Nothing should fire before the month ends.");

                MonthlySummaryTracker.CaptureDay(Day(30, 10, 0));

                Assert.AreEqual(1, firedMonth);
                StringAssert.Contains("Month 1 Summary", firedReport);
                StringAssert.Contains("Days recorded: 30", firedReport);
                Assert.AreEqual(0, MonthlySummaryTracker.Totals.DaysRecorded, "Month 2 starts clean.");
            }
            finally
            {
                MonthlySummaryTracker.MonthCompleted -= handler;
                MonthlySummaryTracker.ResetMonth();
            }
        }

        [Test]
        public void MonthEnd_FiresOnce_EvenWhenTheSameDayIsCapturedTwice()
        {
            MonthlySummaryTracker.ResetMonth();
            int fires = 0;
            int lastDays = -1;
            System.Action<int, string> handler = (m, r) =>
            {
                fires++;
                System.Text.RegularExpressions.Match match =
                    System.Text.RegularExpressions.Regex.Match(r, @"Days recorded: (\d+)");
                lastDays = match.Success ? int.Parse(match.Groups[1].Value) : -1;
            };
            MonthlySummaryTracker.MonthCompleted += handler;

            try
            {
                for (int d = 1; d <= 30; d++)
                {
                    MonthlySummaryTracker.CaptureDay(Day(d, 10, 0));
                }

                // The daily summary is built twice for one day; the repeat must not open a new month.
                MonthlySummaryTracker.CaptureDay(Day(30, 10, 0));

                Assert.AreEqual(1, fires, "A second build of day 30 must not fire a second report.");
                Assert.AreEqual(30, lastDays, "The report must cover the whole month, not one day.");
            }
            finally
            {
                MonthlySummaryTracker.MonthCompleted -= handler;
                MonthlySummaryTracker.ResetMonth();
            }
        }

        [Test]
        public void Tracker_ResetStartsTheNextMonthClean()
        {
            MonthlySummaryTracker.ResetMonth();
            MonthlySummaryTracker.CaptureDay(Day(1, 999, 0));
            MonthlySummaryTracker.ResetMonth();

            Assert.AreEqual(0, MonthlySummaryTracker.Totals.DaysRecorded);
            Assert.AreEqual(0, MonthlySummaryTracker.Totals.GoldEarned);
            Assert.AreEqual(-1, MonthlySummaryTracker.LastCapturedDayNumber);
        }
    }
}
