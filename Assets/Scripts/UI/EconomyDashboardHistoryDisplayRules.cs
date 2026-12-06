using FantasyMerchant.Economy;

namespace FantasyMerchant.UI
{
    /// <summary>Builds sparkline/history including today's ledger activity before next sleep.</summary>
    public static class EconomyDashboardHistoryDisplayRules
    {
        public static int BuildDisplayPnlSeries(int[] destination, LedgerSystem ledger)
        {
            EconomyDashboardHistoryRules.CopyPnlValues(destination, out int written);
            if (destination == null || ledger == null)
            {
                return written;
            }

            LedgerSystem.TodaySummary summary = ledger.GetTodaySummary();

            // §14.2 — the loader's SaveLoadSync entry is not revenue, so a day whose only arrival
            // was the saved balance has nothing to plot and must not push a point onto the line.
            int todayIncome = LedgerOperatingIncomeTracker.OperatingIncomeToday;
            int todayPnl = todayIncome - summary.GoldSpent;
            if (todayPnl == 0 && todayIncome == 0 && summary.GoldSpent == 0)
            {
                return written;
            }

            if (written < destination.Length)
            {
                destination[written] = todayPnl;
                return written + 1;
            }

            destination[destination.Length - 1] = todayPnl;
            return written;
        }
    }
}
