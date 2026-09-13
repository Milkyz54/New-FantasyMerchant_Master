using System.Collections.Generic;

namespace FantasyMerchant.City
{
    /// <summary>§P4-D — pick the correct partner building id for synergy hints (RS001/002/003 groups).</summary>
    public static class BuildingInfoPanelSynergyTabPartnerResolveRules
    {
        public static string ResolveRequiredPartnerId(
            BuildingSynergyPairJson pair,
            string buildingId,
            IReadOnlyList<BuildingSynergyPlacementSnapshot> placements)
        {
            if (pair == null || string.IsNullOrWhiteSpace(buildingId))
            {
                return string.Empty;
            }

            if (BuildingSynergyPairMatchRules.MatchesSideB(pair, buildingId))
            {
                if (pair.buildingAIDs != null && pair.buildingAIDs.Length > 0)
                {
                    string placed = FindFirstPlacedPartner(pair.buildingAIDs, placements);
                    if (!string.IsNullOrWhiteSpace(placed))
                    {
                        return placed;
                    }

                    return pair.buildingAIDs[0]?.Trim() ?? string.Empty;
                }

                return pair.buildingAID?.Trim() ?? string.Empty;
            }

            return pair.buildingBID?.Trim() ?? string.Empty;
        }

        private static string FindFirstPlacedPartner(
            string[] partnerIds,
            IReadOnlyList<BuildingSynergyPlacementSnapshot> placements)
        {
            if (partnerIds == null || placements == null || placements.Count == 0)
            {
                return string.Empty;
            }

            for (int p = 0; p < partnerIds.Length; p++)
            {
                string candidate = partnerIds[p]?.Trim();
                if (string.IsNullOrWhiteSpace(candidate))
                {
                    continue;
                }

                for (int i = 0; i < placements.Count; i++)
                {
                    if (string.Equals(placements[i].BuildingId, candidate, System.StringComparison.OrdinalIgnoreCase))
                    {
                        return candidate;
                    }
                }
            }

            return string.Empty;
        }
    }
}
