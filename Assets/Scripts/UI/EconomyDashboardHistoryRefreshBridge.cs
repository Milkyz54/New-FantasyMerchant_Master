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

            // §14.1 row 2 / §14.2 — same figure as the metrics snapshot: the loader's SaveLoadSync
            // entry is not revenue, and a building or a loan payment is not a cost of the day.
            int todayPnl = LedgerOperatingIncomeTracker.OperatingPnlToday;
            string sign = todayPnl >= 0 ? "+" : string.Empty;
            return $"Today (live): {sign}{todayPnl}G\nSleep to lock daily history.";
        }
    }
}
