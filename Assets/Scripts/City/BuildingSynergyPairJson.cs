using System;

namespace FantasyMerchant.City
{
    [Serializable]
    public sealed class BuildingSynergyPairJson
    {
        public string synergyID;
        public string synergyName;
        public string buildingAID;
        public string[] buildingAIDs;
        public string buildingBID;
        public string bonusType;
        public float bonusValue;
        public int secondaryValue;
        public int maxPairs;
        public int partnerCapacity;
        public bool isRareSynergy;
    }

    [Serializable]
    public sealed class BuildingSynergyPairsRootJson
    {
        public int schemaVersion;
        public string source;
        public BuildingSynergyPairJson[] synergyPairs;
    }
}
