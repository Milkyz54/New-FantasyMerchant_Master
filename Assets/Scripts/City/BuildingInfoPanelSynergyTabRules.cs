using System;
using System.Collections.Generic;

namespace FantasyMerchant.City
{
    /// <summary>§P4-D — active/inactive synergy lines for building detail panel.</summary>
    public static class BuildingInfoPanelSynergyTabRules
    {
        public sealed class ActiveSynergyLine
        {
            public string SynergyId;
            public string SynergyName;
            public string PartnerBuildingId;
            public int DistanceTiles;
            public string BonusSummary;
        }

        public sealed class InactiveSynergyLine
        {
            public string SynergyId;
            public string SynergyName;
            public string RequiredPartnerBuildingId;
            public string Hint;
        }

        public static void CollectForBuilding(
            string buildingId,
            string instanceGuid,
            IReadOnlyList<BuildingSynergyActiveEntry> activeEntries,
            IReadOnlyList<BuildingSynergyPlacementSnapshot> placements,
            List<ActiveSynergyLine> outActive,
            List<InactiveSynergyLine> outInactive)
        {
            outActive?.Clear();
            outInactive?.Clear();
            if (string.IsNullOrWhiteSpace(buildingId) || outActive == null || outInactive == null)
            {
                return;
            }

            string id = buildingId.Trim();
            string guid = instanceGuid?.Trim() ?? string.Empty;
            BuildingSynergyPairsCatalog.EnsureLoaded();

            var activeKeys = new HashSet<string>(StringComparer.Ordinal);
            var listedSynergyIds = new HashSet<string>(StringComparer.Ordinal);
            if (activeEntries != null)
            {
                for (int i = 0; i < activeEntries.Count; i++)
                {
                    BuildingSynergyActiveEntry entry = activeEntries[i];
                    if (entry == null || !BuildingInfoPanelSynergyTabMatchRules.EntryInvolvesBuilding(entry, id, guid))
                    {
                        continue;
                    }

                    string synergyId = entry.SynergyId ?? string.Empty;
                    if (!listedSynergyIds.Add(synergyId))
                    {
                        continue;
                    }

                    string partnerId = GetPartnerBuildingId(entry, id);
                    int distance = ResolveDistanceTiles(entry, placements);
                    outActive.Add(new ActiveSynergyLine
                    {
                        SynergyId = entry.SynergyId,
                        SynergyName = BuildingInfoPanelSynergyTabEnglishCopyRules.ResolveSynergyName(
                            entry.SynergyId,
                            ResolveSynergyName(entry)),
                        PartnerBuildingId = partnerId,
                        DistanceTiles = distance,
                        BonusSummary = BuildingInfoPanelSynergyTabEnglishCopyRules.FormatBonusSummary(entry.Pair)
                    });
                    activeKeys.Add(entry.SynergyId ?? string.Empty);
                }
            }

            IReadOnlyList<BuildingSynergyPairJson> pairs = BuildingSynergyPairsCatalog.Pairs;
            if (pairs == null)
            {
                return;
            }

            for (int p = 0; p < pairs.Count; p++)
            {
                BuildingSynergyPairJson pair = pairs[p];
                if (pair == null || string.IsNullOrWhiteSpace(pair.synergyID))
                {
                    continue;
                }

                string synergyId = pair.synergyID.Trim();
                if (activeKeys.Contains(synergyId))
                {
                    continue;
                }

                if (!BuildingSynergyPairMatchRules.MatchesSideA(pair, id)
                    && !BuildingSynergyPairMatchRules.MatchesSideB(pair, id))
                {
                    continue;
                }

                string partnerId = BuildingInfoPanelSynergyTabPartnerResolveRules.ResolveRequiredPartnerId(
                    pair, id, placements);
                if (string.IsNullOrWhiteSpace(partnerId))
                {
                    continue;
                }

                outInactive.Add(new InactiveSynergyLine
                {
                    SynergyId = synergyId,
                    SynergyName = BuildingInfoPanelSynergyTabEnglishCopyRules.ResolveSynergyName(
                        synergyId,
                        string.IsNullOrWhiteSpace(pair.synergyName) ? synergyId : pair.synergyName.Trim()),
                    RequiredPartnerBuildingId = partnerId,
                    Hint = BuildInactiveHint(id, guid, partnerId, placements)
                });
            }
        }

        private static string GetPartnerBuildingId(BuildingSynergyActiveEntry entry, string buildingId)
        {
            if (string.Equals(entry.BuildingIdA, buildingId, StringComparison.OrdinalIgnoreCase))
            {
                return entry.BuildingIdB;
            }

            return entry.BuildingIdA;
        }

        private static int ResolveDistanceTiles(
            BuildingSynergyActiveEntry entry,
            IReadOnlyList<BuildingSynergyPlacementSnapshot> placements)
        {
            if (placements == null || entry == null)
            {
                return 0;
            }

            BuildingSynergyPlacementSnapshot? a = FindPlacement(placements, entry.InstanceGuidA);
            BuildingSynergyPlacementSnapshot? b = FindPlacement(placements, entry.InstanceGuidB);
            if (!a.HasValue || !b.HasValue)
            {
                return 0;
            }

            return BuildingSynergyRangeRules.ManhattanTileDistance(
                a.Value.WorldX, a.Value.WorldY,
                b.Value.WorldX, b.Value.WorldY);
        }

        private static BuildingSynergyPlacementSnapshot? FindPlacement(
            IReadOnlyList<BuildingSynergyPlacementSnapshot> placements,
            string instanceGuid)
        {
            if (placements == null || string.IsNullOrWhiteSpace(instanceGuid))
            {
                return null;
            }

            for (int i = 0; i < placements.Count; i++)
            {
                if (string.Equals(placements[i].InstanceGuid, instanceGuid.Trim(), StringComparison.Ordinal))
                {
                    return placements[i];
                }
            }

            return null;
        }

        private static string BuildInactiveHint(
            string buildingId,
            string instanceGuid,
            string partnerBuildingId,
            IReadOnlyList<BuildingSynergyPlacementSnapshot> placements)
        {
            if (placements == null || placements.Count == 0)
            {
                return BuildingInfoPanelSynergyTabEnglishCopyRules.FormatRequiresHint(partnerBuildingId);
            }

            BuildingSynergyPlacementSnapshot? self = null;
            BuildingSynergyPlacementSnapshot? partner = null;
            for (int i = 0; i < placements.Count; i++)
            {
                BuildingSynergyPlacementSnapshot snap = placements[i];
                if (!string.IsNullOrWhiteSpace(instanceGuid)
                    && string.Equals(snap.InstanceGuid, instanceGuid.Trim(), StringComparison.Ordinal))
                {
                    self = snap;
                }

                if (string.Equals(snap.BuildingId, partnerBuildingId, StringComparison.OrdinalIgnoreCase))
                {
                    partner = snap;
                }
            }

            if (!self.HasValue && !string.IsNullOrWhiteSpace(buildingId))
            {
                for (int i = 0; i < placements.Count; i++)
                {
                    if (string.Equals(placements[i].BuildingId, buildingId.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        self = placements[i];
                        break;
                    }
                }
            }

            if (!self.HasValue)
            {
                return BuildingInfoPanelSynergyTabEnglishCopyRules.FormatRequiresHint(partnerBuildingId);
            }

            if (!partner.HasValue)
            {
                return BuildingInfoPanelSynergyTabEnglishCopyRules.FormatRequiresHint(partnerBuildingId);
            }

            int distance = BuildingSynergyRangeRules.ManhattanTileDistance(
                self.Value.WorldX, self.Value.WorldY,
                partner.Value.WorldX, partner.Value.WorldY);
            if (distance > BuildingSynergyRangeRules.MaxManhattanTiles)
            {
                return "Too far (" + distance + " tiles, max " + BuildingSynergyRangeRules.MaxManhattanTiles + ")";
            }

            return BuildingInfoPanelSynergyTabEnglishCopyRules.FormatRequiresHint(partnerBuildingId);
        }

        private static string ResolveSynergyName(BuildingSynergyActiveEntry entry)
        {
            if (entry?.Pair != null && !string.IsNullOrWhiteSpace(entry.Pair.synergyName))
            {
                return entry.Pair.synergyName.Trim();
            }

            return entry?.SynergyId ?? "Synergy";
        }
    }
}
