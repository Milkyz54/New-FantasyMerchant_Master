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

                        outActive.Add(new BuildingSynergyActiveEntry
                        {
                            SynergyId = pair.synergyID.Trim(),
                            InstanceGuidA = a.InstanceGuid,
                            InstanceGuidB = b.InstanceGuid,
                            BuildingIdA = a.BuildingId,
                            BuildingIdB = b.BuildingId,
                            Pair = pair
                        });
                    }
                }
            }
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
