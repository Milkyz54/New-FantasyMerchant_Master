using System.Collections.Generic;
using System.Text;

namespace FantasyMerchant.Utilities
{
    /// <summary>§U6 UI — bullet preview of next utility tier (does not change §U5 panel wiring).</summary>
    public static class UtilityPlacedBuildingUpgradePreviewBridge
    {
        public static string FormatNextTierPreview(UtilityService service)
        {
            if (service == null || !service.IsBuilt)
            {
                return string.Empty;
            }

            UtilityTierEntry next = service.GetNextTierEntry();
            if (next == null)
            {
                return string.Empty;
            }

            var sb = new StringBuilder(192);
            sb.AppendLine("If you upgrade:");
            sb.AppendLine($"• Tier {next.tier}: {next.displayName}");
            if (next.happinessBonus != 0)
            {
                sb.AppendLine($"• Happiness: +{next.happinessBonus}");
            }

            sb.AppendLine($"• Upkeep: {next.dailyCostGold}G/day");
            IReadOnlyList<string> bullets = GetEffectBullets(service.BuildingCode, next.tier);
            for (int i = 0; i < bullets.Count; i++)
            {
                sb.AppendLine($"• {bullets[i]}");
            }

            if (!string.IsNullOrWhiteSpace(next.materialItemId) && next.materialCount > 0)
            {
                sb.AppendLine($"• Materials: {FantasyMerchant.Economy.ItemDatabase.GetItemDisplayName(next.materialItemId)} x{next.materialCount}");
            }

            sb.AppendLine($"• Cost: {next.buildOrUpgradeCostGold}G");
            if (!service.CanUpgradeTier(out string blockReason) && !string.IsNullOrWhiteSpace(blockReason))
            {
                sb.AppendLine($"• {blockReason}");
            }

            return sb.ToString().TrimEnd();
        }

        public static string AppendToPlacedBody(string baseBody, UtilityService service)
        {
            string preview = FormatNextTierPreview(service);
            if (string.IsNullOrWhiteSpace(preview))
            {
                return baseBody ?? string.Empty;
            }

            if (string.IsNullOrWhiteSpace(baseBody))
            {
                return preview;
            }

            return baseBody.TrimEnd() + "\n\n" + preview;
        }

        private static IReadOnlyList<string> GetEffectBullets(string buildingCode, int targetTier)
        {
            string code = buildingCode?.Trim().ToUpperInvariant() ?? string.Empty;
            switch (code)
            {
                case "UT001":
                    return targetTier == 2
                        ? new[] { "Street lamps stay on", "Night Market eligible" }
                        : new[] { "Night Market traffic x1.3", "Night power demand +30%" };
                case "UT002":
                    return targetTier == 2
                        ? new[] { "Tourism x1.05", "Pedestrian flow normal" }
                        : new[] { "Tourism x1.15", "Pedestrian density x1.1" };
                case "UT003":
                    return targetTier == 2
                        ? new[] { "Farm yield x1.1", "Residential revenue x1.05" }
                        : new[] { "Farm yield x1.2", "Residential revenue x1.1", "Legendary fish rate +2%" };
                case "UT004":
                    return targetTier == 2
                        ? new[] { "Tourism x1.2", "Trade Harbor revenue x1.1", "Pedestrian respawn +20%" }
                        : new[] { "Tourism x1.5", "Trade Harbor revenue x1.2", "Pedestrian respawn +40%" };
                default:
                    return System.Array.Empty<string>();
            }
        }
    }
}
