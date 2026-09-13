using System.Collections.Generic;
using System.Text;

namespace FantasyMerchant.City
{
    public static class CommercialPadPlacedBuildingPanelBodyBridge
    {
        public static string Format(string buildingId, string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return "Unknown building.";
            }

            string id = buildingId.Trim();
            var sb = new StringBuilder(256);
            if (BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson def) && def != null)
            {
                sb.AppendLine(BuildingDataCatalog.GetBuildingDisplayName(def));
                if (!string.IsNullOrWhiteSpace(def.primaryEffect))
                {
                    sb.AppendLine($"Effect: {def.primaryEffect}");
                }

                if (def.opexGold > 0)
                {
                    sb.AppendLine($"Upkeep: {def.opexGold}G / {def.opexIntervalHours}h");
                }
            }
            else
            {
                sb.AppendLine(id);
            }

            BuildingSystem bs = UnityEngine.Object.FindFirstObjectByType<BuildingSystem>(UnityEngine.FindObjectsInactive.Include);
            if (bs != null && !string.IsNullOrWhiteSpace(instanceGuid))
            {
                IReadOnlyList<BuildingSystem.PlacedBuilding> list = bs.GetPlacedBuildings();
                for (int i = 0; i < list.Count; i++)
                {
                    BuildingSystem.PlacedBuilding pb = list[i];
                    if (pb != null && string.Equals(pb.instanceGuid, instanceGuid, System.StringComparison.Ordinal))
                    {
                        sb.AppendLine($"Placed: {pb.buildingId}");
                        break;
                    }
                }
            }

            sb.AppendLine();
            sb.Append("Store in bag — removes from zone; place again or sell.");
            string body = CommercialPadPlacedBuildingUpgradePreviewBridge.AppendToPlacedBody(
                sb.ToString().TrimEnd(),
                id);
            string synergy = FantasyMerchant.UI.BuildingInfoPanelSynergyTabFormatBridge.FormatSection(id, instanceGuid);
            if (string.IsNullOrWhiteSpace(synergy))
            {
                return body;
            }

            return body + System.Environment.NewLine + synergy;
        }
    }
}
