namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>
    /// V9 R8 §8.1–8.3 — raid round 1 gold. BossDrop (50, BossHeartDropTable via RaidBossEnemy) is paid by the boss on
    /// death; RaidClear (BossEventTable gold_reward = 20) is paid by BossRaidManager only when the boss died AND no
    /// building was destroyed during the raid. One RaidClear per raid at most.
    /// </summary>
    public static class BossRaidRewardRules
    {
        /// <summary>RaidClear bonus when the CSV column is missing (old code used 100).</summary>
        public const int DefaultRaidClearGold = 20;

        /// <summary>Round-1 total target: BossDrop 50 + RaidClear 20.</summary>
        public const int RoundOneMaxGold = 70;

        public static int ResolveRaidClearGold(int waveGoldReward, bool buildingDestroyedThisRaid)
        {
            return buildingDestroyedThisRaid ? 0 : System.Math.Max(0, waveGoldReward);
        }

        /// <summary>Total gold of one raid where the boss was killed (BossDrop always, RaidClear conditionally).</summary>
        public static int ResolveRoundGold(int bossDropGold, int waveGoldReward, bool buildingDestroyedThisRaid)
        {
            return System.Math.Max(0, bossDropGold) + ResolveRaidClearGold(waveGoldReward, buildingDestroyedThisRaid);
        }
    }
}
