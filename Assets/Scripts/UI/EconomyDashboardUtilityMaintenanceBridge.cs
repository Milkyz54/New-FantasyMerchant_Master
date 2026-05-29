using System.Collections.Generic;
using System.Text;
using FantasyMerchant.Utilities;
using TMPro;

namespace FantasyMerchant.UI
{
    public static class EconomyDashboardUtilityMaintenanceBridge
    {
        public static void ApplyMaintenanceBreakdown(TextMeshProUGUI maintenanceText, int buildingMaintenanceDebt)
        {
            if (maintenanceText == null)
            {
                return;
            }

            MaintenanceSystem maintenance = MaintenanceSystem.EnsureInstance();
            IReadOnlyList<UtilityMaintenanceEntry> lines = maintenance.GetUtilityBreakdown();
            if (lines == null || lines.Count == 0)
            {
                maintenanceText.text = $"Maintenance\n{buildingMaintenanceDebt}G";
                return;
            }

            var sb = new StringBuilder(256);
            sb.AppendLine("Maintenance");
            int utilityTotal = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                UtilityMaintenanceEntry entry = lines[i];
                if (entry == null || entry.Tier < 1)
                {
                    continue;
                }

                utilityTotal += entry.DailyCostGold;
                sb.AppendLine($"{entry.DisplayName} (T{entry.Tier}) {entry.DailyCostGold}G/day");
            }

            sb.AppendLine($"Utility total: {utilityTotal}G/day");
            int commercialDaily = EconomyDashboardCommercialMaintenanceRules.GetCommercialDistrictDailyGold();
            if (commercialDaily > 0)
            {
                sb.AppendLine($"Commercial district: {commercialDaily}G/day");
                sb.AppendLine($"Est. total: {utilityTotal + commercialDaily}G/day");
            }

            if (buildingMaintenanceDebt > 0)
            {
                sb.AppendLine($"Building debt: {buildingMaintenanceDebt}G");
            }

            maintenanceText.text = sb.ToString().TrimEnd();
        }
    }
}
