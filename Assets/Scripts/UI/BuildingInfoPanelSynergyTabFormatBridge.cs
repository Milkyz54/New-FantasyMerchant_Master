using System.Collections.Generic;
using System.Text;
using FantasyMerchant.City;

namespace FantasyMerchant.UI
{
    /// <summary>§P4-D — format Synergy section for placed-building detail panel (English, ASCII).</summary>
    public static class BuildingInfoPanelSynergyTabFormatBridge
    {
        public static string FormatSection(string buildingId, string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return string.Empty;
            }

            BuildingDataCatalog.EnsureLoaded();
            var active = new List<BuildingInfoPanelSynergyTabRules.ActiveSynergyLine>();
            var inactive = new List<BuildingInfoPanelSynergyTabRules.InactiveSynergyLine>();
            BuildingInfoPanelSynergyTabSnapshotBridge.CollectForPanel(
                buildingId,
                instanceGuid,
                active,
                inactive);

            if (active.Count == 0 && inactive.Count == 0)
            {
                return string.Empty;
            }

            var sb = new StringBuilder(360);
            sb.AppendLine();
            sb.AppendLine("--- Synergy ---");

            if (active.Count > 0)
            {
                sb.AppendLine("Active:");
                for (int i = 0; i < active.Count; i++)
                {
                    BuildingInfoPanelSynergyTabRules.ActiveSynergyLine line = active[i];
                    string partner = BuildingInfoPanelSynergyTabEnglishCopyRules.FormatPartnerLabel(line.PartnerBuildingId);
                    sb.Append("- ").Append(line.SynergyName).Append(" + ").Append(partner);
                    sb.Append(" (").Append(line.DistanceTiles).Append(" tiles)");
                    if (!string.IsNullOrWhiteSpace(line.BonusSummary))
                    {
                        sb.Append(" — ").Append(line.BonusSummary);
                    }

                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("Active: none");
            }

            if (inactive.Count > 0)
            {
                sb.AppendLine("Not active:");
                for (int i = 0; i < inactive.Count; i++)
                {
                    BuildingInfoPanelSynergyTabRules.InactiveSynergyLine line = inactive[i];
                    sb.Append("- ").Append(line.SynergyName).Append(" — ").Append(line.Hint);
                    sb.AppendLine();
                }
            }

            return sb.ToString().TrimEnd();
        }
    }
}
