using System;

namespace FantasyMerchant.City
{
    public static class BuildingSynergyPairMatchRules
    {
        public static bool MatchesSideA(BuildingSynergyPairJson pair, string buildingId)
        {
            if (pair == null || string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            string id = buildingId.Trim();
            if (!string.IsNullOrWhiteSpace(pair.buildingAID)
                && string.Equals(pair.buildingAID.Trim(), id, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (pair.buildingAIDs == null)
            {
                return false;
            }

            for (int i = 0; i < pair.buildingAIDs.Length; i++)
            {
                string candidate = pair.buildingAIDs[i];
                if (!string.IsNullOrWhiteSpace(candidate)
                    && string.Equals(candidate.Trim(), id, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool MatchesSideB(BuildingSynergyPairJson pair, string buildingId)
        {
            if (pair == null || string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            return !string.IsNullOrWhiteSpace(pair.buildingBID)
                && string.Equals(pair.buildingBID.Trim(), buildingId.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public static bool PairMatchesBuildingIds(BuildingSynergyPairJson pair, string firstId, string secondId)
        {
            if (pair == null)
            {
                return false;
            }

            return (MatchesSideA(pair, firstId) && MatchesSideB(pair, secondId))
                || (MatchesSideA(pair, secondId) && MatchesSideB(pair, firstId));
        }
    }
}
