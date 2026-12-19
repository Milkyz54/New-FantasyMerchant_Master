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

            // §14.1 row 2 / §14.2 — a day whose only movements were the saved balance arriving, a
            // building bought or a loan paid has no operating result to plot.
            int todayPnl = LedgerOperatingIncomeTracker.OperatingPnlToday;
            if (LedgerOperatingIncomeTracker.OperatingIncomeToday == 0
                && LedgerOperatingIncomeTracker.OperatingExpenseToday == 0)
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
