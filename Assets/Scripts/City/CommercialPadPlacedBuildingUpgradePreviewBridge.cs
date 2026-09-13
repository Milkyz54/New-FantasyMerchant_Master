using System.Text;
using FantasyMerchant.Player;

namespace FantasyMerchant.City
{
    /// <summary>§U6 UI — upgrade preview for commercial-pad placed buildings (BuildingUpgradeTable).</summary>
    public static class CommercialPadPlacedBuildingUpgradePreviewBridge
    {
        public static string FormatUpgradePreview(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return string.Empty;
            }

            BuildingDataCatalog.EnsureLoaded();
            BuildingUpgradeRootJson upgrades = BuildingDataCatalog.Upgrades;
            if (upgrades?.rows == null)
            {
                return string.Empty;
            }

            string id = buildingId.Trim();
            for (int i = 0; i < upgrades.rows.Length; i++)
            {
                BuildingUpgradeRowJson row = upgrades.rows[i];
                if (row == null || !string.Equals(row.fromId, id, System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var sb = new StringBuilder(192);
                sb.AppendLine("If you upgrade:");
                string nextName = BuildingDataCatalog.GetBuildingDisplayName(row.toId);
                sb.AppendLine($"• Becomes: {nextName} ({row.toId})");
                if (BuildingDataCatalog.TryGetBuilding(row.toId, out BuildingEntryJson toDef) && toDef != null
                    && !string.IsNullOrWhiteSpace(toDef.primaryEffect))
                {
                    sb.AppendLine($"• Effect: {toDef.primaryEffect}");
                }

                sb.AppendLine($"• Cost: {row.goldCost}G");
                if (row.requiredPlayerLevel > 0)
                {
                    int playerLevel = PlayerStats.Instance != null ? PlayerStats.Instance.Level : 0;
                    sb.AppendLine($"• Requires hero level {row.requiredPlayerLevel} (yours: {playerLevel})");
                }

                return sb.ToString().TrimEnd();
            }

            return string.Empty;
        }

        public static string AppendToPlacedBody(string baseBody, string buildingId)
        {
            string preview = FormatUpgradePreview(buildingId);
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
    }
}
