using System.Text;
using FantasyMerchant.Utilities;

namespace FantasyMerchant.UI
{
    public static class UtilityServicePanelRules
    {
        public static string FormatPanelBody(UtilityService service)
        {
            if (service == null)
            {
                return "Utility unavailable.";
            }

            var sb = new StringBuilder(256);
            UtilityTierEntry current = service.GetCurrentTierEntry();
            if (!service.IsBuilt)
            {
                sb.AppendLine($"{service.DisplayName} ({service.BuildingCode})");
                sb.AppendLine("Tier 0 — Not built");
                UtilityTierEntry build = service.GetNextTierEntry();
                if (build != null)
                {
                    sb.AppendLine($"Build Tier 1: {build.buildOrUpgradeCostGold}G");
                    sb.AppendLine($"Daily upkeep: {build.dailyCostGold}G/day");
                }

                return sb.ToString().TrimEnd();
            }

            sb.AppendLine($"{service.DisplayName} ({service.BuildingCode})");
            sb.AppendLine($"Tier {service.Tier} — {current?.displayName ?? "Active"}");
            sb.AppendLine($"Happiness: {(service.GetHappinessContribution() >= 0 ? "+" : string.Empty)}{service.GetHappinessContribution()}");
            sb.AppendLine($"Daily upkeep: {service.GetDailyCostGold()}G/day");

            UtilityTierEntry next = service.GetNextTierEntry();
            if (next != null && service.CanUpgradeTier(out string block))
            {
                sb.AppendLine($"Upgrade → Tier {next.tier}: {next.buildOrUpgradeCostGold}G");
                if (!string.IsNullOrEmpty(block))
                {
                    sb.AppendLine(block);
                }
            }
            else if (next == null)
            {
                sb.AppendLine("Max tier reached.");
            }

            return sb.ToString().TrimEnd();
        }

        /// <summary>Upgrade panel body when title is shown separately (§U5).</summary>
        public static string FormatPlacedBuildingStatus(UtilityService service)
        {
            if (service == null)
            {
                return "Utility unavailable.";
            }

            var sb = new StringBuilder(256);
            UtilityTierEntry current = service.GetCurrentTierEntry();
            if (!service.IsBuilt)
            {
                UtilityTierEntry build = service.GetNextTierEntry();
                sb.AppendLine("Tier 0 — Not built");
                if (build != null)
                {
                    sb.AppendLine($"Build Tier 1: {build.buildOrUpgradeCostGold}G");
                    sb.AppendLine($"Daily upkeep: {build.dailyCostGold}G/day");
                }

                return sb.ToString().TrimEnd();
            }

            sb.AppendLine($"Tier {service.Tier} — {current?.displayName ?? "Active"}");
            sb.AppendLine($"Happiness: {(service.GetHappinessContribution() >= 0 ? "+" : string.Empty)}{service.GetHappinessContribution()}");
            sb.AppendLine($"Daily upkeep: {service.GetDailyCostGold()}G/day");

            UtilityTierEntry next = service.GetNextTierEntry();
            if (next != null && service.CanUpgradeTier(out string block))
            {
                sb.AppendLine($"Upgrade → Tier {next.tier}: {next.buildOrUpgradeCostGold}G");
                if (!string.IsNullOrEmpty(block))
                {
                    sb.AppendLine(block);
                }
            }
            else if (next == null)
            {
                sb.AppendLine("Max tier reached.");
            }

            return sb.ToString().TrimEnd();
        }
    }
}
