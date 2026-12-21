using System;
using System.Collections.Generic;

namespace FantasyMerchant.City
{
    /// <summary>Scan placed buildings against SynergyPairs catalog (§P4-B).</summary>
    public static class BuildingSynergyScanRules
    {
        public static void FindActiveEntries(
            IReadOnlyList<BuildingSynergyPlacementSnapshot> placements,
            IReadOnlyCollection<string> brokenInstanceGuids,
            List<BuildingSynergyActiveEntry> outActive)
        {
            outActive?.Clear();
            if (outActive == null || placements == null || placements.Count < 2)
            {
                return;
            }

            BuildingSynergyPairsCatalog.EnsureLoaded();
            IReadOnlyList<BuildingSynergyPairJson> pairs = BuildingSynergyPairsCatalog.Pairs;
            if (pairs == null || pairs.Count == 0)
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

                for (int i = 0; i < placements.Count; i++)
                {
                    BuildingSynergyPlacementSnapshot a = placements[i];
                    if (!IsEligible(a, brokenInstanceGuids))
                    {
                        continue;
                    }

                    if (!BuildingSynergyPairMatchRules.MatchesSideA(pair, a.BuildingId)
                        && !BuildingSynergyPairMatchRules.MatchesSideB(pair, a.BuildingId))
                    {
                        continue;
                    }

                    for (int j = i + 1; j < placements.Count; j++)
                    {
                        BuildingSynergyPlacementSnapshot b = placements[j];
                        if (!IsEligible(b, brokenInstanceGuids))
                        {
                            continue;
                        }

                        if (!BuildingSynergyPairMatchRules.PairMatchesBuildingIds(pair, a.BuildingId, b.BuildingId))
                        {
                            continue;
                        }

                        if (!BuildingSynergyRangeRules.IsWithinSynergyRange(a, b))
                        {
                            continue;
                        }

                        bool forward = BuildingSynergyPairMatchRules.MatchesSideA(pair, a.BuildingId);
                        var left = forward ? a : b;
                        var right = forward ? b : a;
                        outActive.Add(new BuildingSynergyActiveEntry
                        {
                            SynergyId = pair.synergyID.Trim(),
                            Distance = BuildingSynergyRangeRules.ManhattanTileDistance(a.WorldX, a.WorldY, b.WorldX, b.WorldY),
                            InstanceGuidA = left.InstanceGuid,
                            InstanceGuidB = right.InstanceGuid,
                            BuildingIdA = left.BuildingId,
                            BuildingIdB = right.BuildingId,
                            Pair = pair
                        });
                    }
                }
            }
            SelectEligiblePairs(outActive);
        }

        // Prefer the nearest available partner. Keep ties stable across save/load.
        private static void SelectEligiblePairs(List<BuildingSynergyActiveEntry> entries)
        {
            entries.Sort((x, y) =>
            {
                int result = string.CompareOrdinal(x.SynergyId, y.SynergyId);
                if (result == 0) result = x.Distance.CompareTo(y.Distance);
                if (result == 0) result = string.CompareOrdinal(x.InstanceGuidA, y.InstanceGuidA);
                return result == 0 ? string.CompareOrdinal(x.InstanceGuidB, y.InstanceGuidB) : result;
            });
            string current = null;
            var served = new HashSet<string>();
            var loads = new Dictionary<string, int>();
            int count = 0;
            entries.RemoveAll(e =>
            {
                if (current != e.SynergyId)
                {
                    served.Clear();
                    loads.Clear();
                    current = e.SynergyId;
                    count = 0;
                }
                if (current == "SY007") return false; // Original hourly cap handles stacking.
                if (e.Pair.maxPairs > 0 && count >= e.Pair.maxPairs) return true;
                loads.TryGetValue(e.InstanceGuidB, out int load);
                if (load >= Math.Max(1, e.Pair.partnerCapacity) || !served.Add(e.InstanceGuidA)) return true;
                loads[e.InstanceGuidB] = load + 1;
                count++;
                return false;
            });
        }

        private static bool IsEligible(
            in BuildingSynergyPlacementSnapshot placement,
            IReadOnlyCollection<string> brokenInstanceGuids)
        {
            if (string.IsNullOrWhiteSpace(placement.InstanceGuid)
                || string.IsNullOrWhiteSpace(placement.BuildingId))
            {
                return false;
            }

            if (brokenInstanceGuids == null)
            {
                return true;
            }

            foreach (string broken in brokenInstanceGuids)
            {
                if (!string.IsNullOrWhiteSpace(broken)
                    && string.Equals(broken.Trim(), placement.InstanceGuid.Trim(), StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
