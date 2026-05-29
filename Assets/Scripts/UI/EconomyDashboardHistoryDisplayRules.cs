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
            int todayPnl = summary.GoldEarned - summary.GoldSpent;
            if (todayPnl == 0 && summary.GoldEarned == 0 && summary.GoldSpent == 0)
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
