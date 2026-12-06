using FantasyMerchant.City;
using FantasyMerchant.Economy;

namespace FantasyMerchant.UI
{
    public readonly struct EconomyDashboardMetricsSnapshot
    {
        public readonly int Balance;
        public readonly int IncomeToday;
        public readonly int ExpenseToday;
        public readonly int PnlToday;
        public readonly int ConsumptionGold;
        public readonly int ProductionGold;
        public readonly int HappinessPercent;
        public readonly int EstimatedTaxGold;
        public readonly int MaintenanceDebt;
        public readonly int TourismVisitors;

        public EconomyDashboardMetricsSnapshot(
            int balance,
            int incomeToday,
            int expenseToday,
            int happinessPercent,
            int estimatedTaxGold,
            int maintenanceDebt,
            int tourismVisitors)
        {
            Balance = balance;
            IncomeToday = incomeToday;
            ExpenseToday = expenseToday;
            PnlToday = incomeToday - expenseToday;
            ConsumptionGold = expenseToday;
            ProductionGold = incomeToday;
            HappinessPercent = happinessPercent;
            EstimatedTaxGold = estimatedTaxGold;
            MaintenanceDebt = maintenanceDebt;
            TourismVisitors = tourismVisitors;
        }
    }

    public static class EconomyDashboardMetricsSnapshotRules
    {
        public const float DefaultSalesTaxRate = 0.10f;

        public static EconomyDashboardMetricsSnapshot BuildSnapshot(
            LedgerSystem ledger,
            CityFinanceSystem cityFinance,
            CityScoreManager cityScores,
            bool isNight)
        {
            int balance = ledger != null ? ledger.GetBalance() : 0;
            int income = 0;
            int expense = 0;
            if (ledger != null)
            {
                LedgerSystem.TodaySummary summary = ledger.GetTodaySummary();

                // §14.2 — not summary.GoldEarned: that counts SaveLoadSync, refunds and loan
                // disbursement, so loading a 5,000 gold save reported 5,000 of revenue and 500 of
                // tax on a day nothing was sold. Expense is unchanged; §14.2 lists income only.
                income = LedgerOperatingIncomeTracker.OperatingIncomeToday;
                expense = summary.GoldSpent;
            }

            int happiness = 0;
            if (cityScores != null)
            {
                happiness = UnityEngine.Mathf.Clamp(
                    UnityEngine.Mathf.RoundToInt(cityScores.GetLastSentimentScore()),
                    0,
                    100);
            }

            int tax = UnityEngine.Mathf.RoundToInt(income * DefaultSalesTaxRate);
            int maintenance = cityFinance != null ? cityFinance.UnpaidMaintenanceDebt : 0;
            int visitors = isNight ? 0 : EstimateDayVisitors(happiness);

            return new EconomyDashboardMetricsSnapshot(
                balance,
                income,
                expense,
                happiness,
                tax,
                maintenance,
                visitors);
        }

        private static int EstimateDayVisitors(int happinessPercent)
        {
            return UnityEngine.Mathf.Clamp(40 + happinessPercent / 2, 0, 200);
        }
    }
}
