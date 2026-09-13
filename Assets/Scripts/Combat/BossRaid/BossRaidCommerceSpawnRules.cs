namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Active raid spawn gate — commerce bridge resolves spawn in CityIndoor.</summary>
    public static class BossRaidCommerceSpawnRules
    {
        public static bool CanStartActiveRaid(RaidBossEnemy bossPrefab)
        {
            return bossPrefab != null;
        }
    }
}
