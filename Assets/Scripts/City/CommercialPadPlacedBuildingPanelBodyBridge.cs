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

                // V9 round 6 A1: daily numbers from the same fields daily settlement uses (was legacy hourly upkeep).
                string daily = FantasyMerchant.UI.BuildingDailyEconomicsDisplayRules.FormatLine(def);
                if (!string.IsNullOrEmpty(daily))
                {
                    sb.AppendLine(daily);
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
                        if (BuildingProduction.Next(pb) is { Length: > 0 } next)
                        {
                            sb.AppendLine(next);
                        }

                        sb.AppendLine($"Placed: {BuildingDataCatalog.GetBuildingDisplayName(pb.buildingId)}");
                        break;
                    }
                }
            }

            sb.AppendLine();
            sb.Append("Store in bag — removes from zone; place again or sell.");
            string body = CommercialPadPlacedBuildingUpgradePreviewBridge.AppendToPlacedBody(
                sb.ToString().TrimEnd(),
                id);
            if (bs != null && !string.IsNullOrWhiteSpace(instanceGuid) && !BuildingRoom.CanGrow(bs, instanceGuid.Trim(), out string why))
            {
                body += "\n• " + why;
            }

            string synergy = FantasyMerchant.UI.BuildingInfoPanelSynergyTabFormatBridge.FormatSection(id, instanceGuid);
            if (string.IsNullOrWhiteSpace(synergy))
            {
                return body;
            }

            return body + System.Environment.NewLine + synergy;
        }
    }
}
