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
        public readonly int CapitalExpenseToday;
        public readonly int FinancingIncomeToday;
        public readonly int FinancingExpenseToday;
        public readonly int RefundIncomeToday;

        public EconomyDashboardMetricsSnapshot(
            int balance,
            int incomeToday,
            int expenseToday,
            int happinessPercent,
            int estimatedTaxGold,
            int maintenanceDebt,
            int tourismVisitors,
            int? totalSpentToday = null,
            int capitalExpenseToday = 0,
            int financingIncomeToday = 0,
            int financingExpenseToday = 0,
            int refundIncomeToday = 0)
        {
            Balance = balance;
            IncomeToday = incomeToday;
            ExpenseToday = expenseToday;
            PnlToday = incomeToday - expenseToday;
            ConsumptionGold = totalSpentToday ?? expenseToday;
            ProductionGold = incomeToday;
            HappinessPercent = happinessPercent;
            EstimatedTaxGold = estimatedTaxGold;
            MaintenanceDebt = maintenanceDebt;
            TourismVisitors = tourismVisitors;
            CapitalExpenseToday = capitalExpenseToday;
            FinancingIncomeToday = financingIncomeToday;
            FinancingExpenseToday = financingExpenseToday;
            RefundIncomeToday = refundIncomeToday;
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
            int totalSpent = 0;
            if (ledger != null)
            {
                LedgerSystem.TodaySummary summary = ledger.GetTodaySummary();

                // §14.2 — not summary.GoldEarned: that counts SaveLoadSync, refunds and loan
                // disbursement, so loading a 5,000 gold save reported 5,000 of revenue and 500 of
                // tax on a day nothing was sold. §14.1 row 2 asks the same of the expense side:
                // buying a building or paying a loan back is not a cost of the day. Consumption
                // keeps the total, which is what that tile has always shown.
                income = LedgerOperatingIncomeTracker.OperatingIncomeToday;
                expense = LedgerOperatingIncomeTracker.OperatingExpenseToday;
                totalSpent = summary.GoldSpent;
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
                visitors,
                totalSpent,
                ledger != null ? LedgerOperatingIncomeTracker.CapitalExpenseToday : 0,
                ledger != null ? LedgerOperatingIncomeTracker.FinancingIncomeToday : 0,
                ledger != null ? LedgerOperatingIncomeTracker.FinancingExpenseToday : 0,
                ledger != null ? LedgerOperatingIncomeTracker.RefundIncomeToday : 0);
        }

        private static int EstimateDayVisitors(int happinessPercent)
        {
            return UnityEngine.Mathf.Clamp(40 + happinessPercent / 2, 0, 200);
        }
    }
}
