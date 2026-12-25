namespace FantasyMerchant.NPC
{
    /// <summary>§P5-A — expected trigger ids from Design §19.2.</summary>
    public static class HeroSpeechPoolCoverageRules
    {
        public const int ExpectedGeneralPoolCount = 11;
        public const int ExpectedClassPoolCount = 14;
        public const int ExpectedTotalPoolCount = 25;

        public static readonly string[] RequiredGeneralTriggers =
        {
            "hpBelow30",
            "staminaBelow20",
            "legendaryPickup",
            "dungeonNewFloor",
            "bossHp50",
            "bossVictory",
            "bossHeartGet",
            "heavyRain",
            "enterCityMorning",
            "synergyActivate",
            "synergyDeactivate"
        };
    }
}
