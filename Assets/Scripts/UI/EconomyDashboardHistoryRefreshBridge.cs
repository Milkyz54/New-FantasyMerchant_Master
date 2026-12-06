using FantasyMerchant.Economy;

namespace FantasyMerchant.UI
{
    public static class EconomyDashboardHistoryRefreshBridge
    {
        private static readonly int[] PnlScratch = new int[EconomyDashboardHistoryRules.MaxDays];

        public static void ApplyToDashboard(EconomyDashboard dashboard)
        {
            if (dashboard == null)
            {
                return;
            }

            LedgerSystem ledger = LedgerSystem.Instance;
            int written = EconomyDashboardHistoryDisplayRules.BuildDisplayPnlSeries(PnlScratch, ledger);
            string sparkline = EconomyDashboardSparklineRules.BuildFromPnlValues(PnlScratch, written);
            string lines = FormatHistoryLinesWithToday(ledger, written);

            if (dashboard.SparklineText != null)
            {
                dashboard.SparklineText.text = sparkline;
            }

            if (dashboard.TrendHeaderText != null)
            {
                dashboard.TrendHeaderText.text = EconomyDashboardSparklineRules.FormatTrendHeader();
            }

            if (dashboard.StatusHistoryText != null)
            {
                dashboard.StatusHistoryText.text = lines;
            }
        }

        private static string FormatHistoryLinesWithToday(LedgerSystem ledger, int displayCount)
        {
            if (EconomyDashboardHistoryRules.Count > 0)
            {
                return EconomyDashboardHistoryRules.FormatHistoryLines();
            }

            if (ledger == null || displayCount <= 0)
            {
                return EconomyDashboardHistoryRules.FormatHistoryLines();
            }

            LedgerSystem.TodaySummary summary = ledger.GetTodaySummary();

            // §14.2 — same correction as the metrics snapshot: the loader's SaveLoadSync entry is
            // not revenue, so "Today (live)" must not open the day at the whole saved balance.
            int todayPnl = LedgerOperatingIncomeTracker.OperatingIncomeToday - summary.GoldSpent;
            string sign = todayPnl >= 0 ? "+" : string.Empty;
            return $"Today (live): {sign}{todayPnl}G\nSleep to lock daily history.";
        }
    }
}
