using System;

namespace FantasyMerchant.NPC
{
    [Serializable]
    public sealed class HeroSpeechPoolRootJson
    {
        public int version;
        public HeroSpeechPoolEntryJson[] pools;
    }

    [Serializable]
    public sealed class HeroSpeechPoolEntryJson
    {
        public string triggerId;
        public string heroClass;
        public string[] lines;
    }
}
