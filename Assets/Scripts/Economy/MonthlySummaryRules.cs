using System.Text;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>One day's figures, as the daily conclusion already reports them.</summary>
    public struct MonthlyDayRecord
    {
        public int DayNumber;
        public int GoldEarned;
        public int GoldSpent;
        public int ItemsCollected;
        public int DungeonsCleared;
        public int FarmCropUnits;
        public int BossHearts;
        public int BossGold;
        public int WildMushrooms;
        public int WinterResources;
    }

    /// <summary>Running totals for a 30-day GameClock month.</summary>
    [System.Serializable]
    public struct MonthlyTotals
    {
        public int DaysRecorded;
        public int GoldEarned;
        public int GoldSpent;
        public int ItemsCollected;
        public int DungeonsCleared;
        public int FarmCropUnits;
        public int BossHearts;
        public int BossGold;
        public int WildMushrooms;
        public int WinterResources;
        public int BestDayNumber;
        public int BestDayNetProfit;

        public int NetProfit => GoldEarned - GoldSpent;
    }

    /// <summary>
    /// §NC — month-end report over a 30-day GameClock month (owner decision 2026-11-29:
    /// <c>GameClock.DaysPerMonth</c>, not the 40-day season shown on the HUD).
    ///
    /// Pure arithmetic and formatting so the whole report is testable without a scene.
    /// <c>LedgerSystem</c> only keeps a single day and is a locked file, so the running totals live
    /// here instead of being read back from it.
    /// </summary>
    public static class MonthlySummaryRules
    {
        /// <summary>
        /// Matches <c>GameClock.DaysPerMonth</c>, but the boundary is detected from the day number the
        /// daily report uses (<c>DailyCycleSystem.TotalDaysElapsed + 1</c>). GameClock advances from its
        /// own Update on real time, not from sleeping, so its OnNewMonth does not line up with the days
        /// the player actually lives through.
        /// </summary>
        public const int DaysPerMonth = 30;

        /// <summary>True on the last day of a month — day 30, 60, 90 …</summary>
        public static bool IsMonthEndDay(int dayNumber)
        {
            return dayNumber > 0 && dayNumber % DaysPerMonth == 0;
        }

        /// <summary>Which month a day belongs to: days 1–30 are month 1, 31–60 month 2 …</summary>
        public static int ResolveMonthNumber(int dayNumber)
        {
            if (dayNumber <= 0)
            {
                return 1;
            }

            return ((dayNumber - 1) / DaysPerMonth) + 1;
        }

        public static MonthlyTotals Accumulate(MonthlyTotals totals, MonthlyDayRecord day)
        {
            totals.DaysRecorded++;
            totals.GoldEarned += Mathf.Max(0, day.GoldEarned);
            totals.GoldSpent += Mathf.Max(0, day.GoldSpent);
            totals.ItemsCollected += Mathf.Max(0, day.ItemsCollected);
            totals.DungeonsCleared += Mathf.Max(0, day.DungeonsCleared);
            totals.FarmCropUnits += Mathf.Max(0, day.FarmCropUnits);
            totals.BossHearts += Mathf.Max(0, day.BossHearts);
            totals.BossGold += Mathf.Max(0, day.BossGold);
            totals.WildMushrooms += Mathf.Max(0, day.WildMushrooms);
            totals.WinterResources += Mathf.Max(0, day.WinterResources);

            int dayNet = Mathf.Max(0, day.GoldEarned) - Mathf.Max(0, day.GoldSpent);
            if (totals.DaysRecorded == 1 || dayNet > totals.BestDayNetProfit)
            {
                totals.BestDayNetProfit = dayNet;
                totals.BestDayNumber = day.DayNumber;
            }

            return totals;
        }

        /// <summary>Average net profit per recorded day, rounded down. Zero when nothing was recorded.</summary>
        public static int ResolveAverageNetPerDay(MonthlyTotals totals)
        {
            if (totals.DaysRecorded <= 0)
            {
                return 0;
            }

            return Mathf.FloorToInt(totals.NetProfit / (float)totals.DaysRecorded);
        }

        public static string BuildReport(int monthNumber, MonthlyTotals totals)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Month {Mathf.Max(1, monthNumber)} Summary");
            sb.AppendLine("────────────────");

            if (totals.DaysRecorded <= 0)
            {
                sb.AppendLine("No days were recorded this month.");
                return sb.ToString().TrimEnd();
            }

            sb.AppendLine($"Days recorded: {totals.DaysRecorded}");
            sb.AppendLine($"Gold earned: +{totals.GoldEarned}");
            sb.AppendLine($"Gold spent: -{totals.GoldSpent}");
            sb.AppendLine($"Net profit: {totals.NetProfit}");
            sb.AppendLine($"Average per day: {ResolveAverageNetPerDay(totals)}");
            sb.AppendLine($"Best day: Day {totals.BestDayNumber} ({totals.BestDayNetProfit})");
            sb.AppendLine();
            sb.AppendLine($"Items collected: {totals.ItemsCollected}");
            sb.AppendLine($"Dungeons cleared: {totals.DungeonsCleared}");
            sb.AppendLine($"Farm harvest (crop items): {totals.FarmCropUnits}");
            sb.AppendLine($"Boss hearts: {totals.BossHearts}");
            sb.AppendLine($"Boss gold: +{totals.BossGold}");

            if (totals.WildMushrooms > 0)
            {
                sb.AppendLine($"Wild mushrooms: {totals.WildMushrooms}");
            }

            if (totals.WinterResources > 0)
            {
                sb.AppendLine($"Winter resources: {totals.WinterResources}");
            }

            return sb.ToString().TrimEnd();
        }
    }
}
