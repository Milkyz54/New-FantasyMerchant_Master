using System.Collections.Generic;
using FantasyMerchant.Utilities;

namespace FantasyMerchant.UI
{
    /// <summary>§U6-C — utility tier alerts for Economy Dashboard.</summary>
    public static class EconomyDashboardUtilityAlertBridge
    {
        public static void CollectUtilityAlerts(List<string> output)
        {
            if (output == null)
            {
                return;
            }

            UtilitiesManager manager = UtilitiesManager.Instance;
            if (manager == null)
            {
                return;
            }

            AppendTierZeroAlerts(manager, output);
            AppendNightMarketAlerts(manager.Electricity, output);
        }

        private static void AppendTierZeroAlerts(UtilitiesManager manager, List<string> output)
        {
            if (!UtilityBlueprintRegistry.IsBuilt("UT001"))
            {
                output.Add("Warning: no city power — build Power Station (UT001)");
            }

            if (!UtilityBlueprintRegistry.IsBuilt("UT002"))
            {
                output.Add("Warning: city sanitation offline — build Waste Center (UT002)");
            }

            if (!UtilityBlueprintRegistry.IsBuilt("UT003"))
            {
                output.Add("Warning: no water works — build Water Works (UT003)");
            }

            if (!UtilityBlueprintRegistry.IsBuilt("UT004"))
            {
                output.Add("Warning: no transport hub — build Transport Hub (UT004)");
            }
        }

        private static void AppendNightMarketAlerts(ElectricityService electricity, List<string> output)
        {
            if (electricity == null || electricity.Tier < 1)
            {
                return;
            }

            if (electricity.Tier < 3)
            {
                output.Add("Warning: Night Market revenue bonus needs Electricity T3");
            }
        }
    }
}
