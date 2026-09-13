using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>BossHeart gacha odds + per-visit roll cap (§HS11).</summary>
    public static class ZincraeBossHeartGachaRules
    {
        public const int DefaultRollsPerZincraeVisit = 3;
        public const float DefaultHeroUnlockChance = 0.3f;

        public static int GetMaxRollsPerVisit()
        {
            return DefaultRollsPerZincraeVisit;
        }

        public static float GetHeroUnlockChance()
        {
            ZincraeSpawnRootJson data = HeroProgressionDataCatalog.ZincraeSpawn;
            return data != null && data.bossHeartDropChance > 0f
                ? Mathf.Clamp01(data.bossHeartDropChance)
                : DefaultHeroUnlockChance;
        }

        public static bool RollHeroUnlockSuccess(float? roll01 = null)
        {
            float roll = roll01 ?? Random.value;
            return roll < GetHeroUnlockChance();
        }
    }
}
