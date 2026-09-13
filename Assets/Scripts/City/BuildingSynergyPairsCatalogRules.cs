using System.Collections.Generic;

namespace FantasyMerchant.City
{
    /// <summary>§P4-A validation helpers for <see cref="BuildingSynergyPairsCatalog"/>.</summary>
    public static class BuildingSynergyPairsCatalogRules
    {
        public const int ExpectedPairCount = 10;
        public const string RareSynergyId = "SY009";

        public static bool TryCollectBuildingIds(BuildingSynergyPairJson pair, List<string> outIds)
        {
            outIds?.Clear();
            if (outIds == null || pair == null)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(pair.buildingAID))
            {
                outIds.Add(pair.buildingAID.Trim());
            }

            if (pair.buildingAIDs != null)
            {
                for (int i = 0; i < pair.buildingAIDs.Length; i++)
                {
                    string id = pair.buildingAIDs[i];
                    if (!string.IsNullOrWhiteSpace(id))
                    {
                        outIds.Add(id.Trim());
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(pair.buildingBID))
            {
                outIds.Add(pair.buildingBID.Trim());
            }

            return outIds.Count > 0;
        }

        public static bool AllReferencedBuildingIdsExistInBuildingDb()
        {
            BuildingSynergyPairsCatalog.EnsureLoaded();
            BuildingDataCatalog.EnsureLoaded();

            IReadOnlyList<BuildingSynergyPairJson> pairs = BuildingSynergyPairsCatalog.Pairs;
            var scratch = new List<string>();
            for (int i = 0; i < pairs.Count; i++)
            {
                BuildingSynergyPairJson pair = pairs[i];
                if (!TryCollectBuildingIds(pair, scratch))
                {
                    return false;
                }

                for (int b = 0; b < scratch.Count; b++)
                {
                    if (!BuildingDataCatalog.TryGetBuilding(scratch[b], out BuildingEntryJson _))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static bool TryGetRareSynergyPair(out BuildingSynergyPairJson pair)
        {
            return BuildingSynergyPairsCatalog.TryGetPair(RareSynergyId, out pair)
                && pair != null
                && pair.isRareSynergy;
        }
    }
}
