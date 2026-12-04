using System.Collections.Generic;
using FantasyMerchant.Economy;

namespace FantasyMerchant.UI
{
    public static class EconomyDashboardAlertRules
    {
        public static void CollectAlerts(
            EconomyDashboardMetricsSnapshot snapshot,
            CityFinanceSystem cityFinance,
            bool isNight,
            List<string> output)
        {
            output.Clear();

            EconomyDashboardUtilityAlertBridge.CollectUtilityAlerts(output);
            EconomyDashboardSentimentAlertBridge.CollectSentimentAlerts(output);

            if (cityFinance != null && cityFinance.DelinquentDays > 0)
            {
                output.Add($"Warning: loan delinquency {cityFinance.DelinquentDays} day(s)");
            }

            if (snapshot.MaintenanceDebt > 0)
            {
                output.Add($"Warning: unpaid maintenance {snapshot.MaintenanceDebt}G");
            }

            if (isNight)
            {
                output.Add("Info: night economy — city traffic reduced");
            }
            else if (snapshot.TourismVisitors >= 80)
            {
                output.Add("OK: tourism growing today");
            }

            if (snapshot.PnlToday < 0)
            {
                output.Add("Warning: negative P&L today");
            }

            if (output.Count == 0)
            {
                output.Add("OK: no economy alerts");
            }
        }
    }
}
