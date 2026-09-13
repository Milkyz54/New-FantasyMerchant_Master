using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>Spawn roll for Zincrae / Note prop (§HS11) — data from <see cref="HeroProgressionDataCatalog.ZincraeSpawn"/>.</summary>
    public static class ZincraeSpawnRules
    {
        public const string DefaultSpawnPointTag = "NightMarketZone";

        public static float GetSpawnChancePerNightMarket()
        {
            ZincraeSpawnRootJson data = HeroProgressionDataCatalog.ZincraeSpawn;
            return data != null && data.spawnChancePerNightMarket > 0f
                ? Mathf.Clamp01(data.spawnChancePerNightMarket)
                : 0.3f;
        }

        public static string GetSpawnPointTag()
        {
            ZincraeSpawnRootJson data = HeroProgressionDataCatalog.ZincraeSpawn;
            return data != null && !string.IsNullOrWhiteSpace(data.spawnPointTag)
                ? data.spawnPointTag.Trim()
                : DefaultSpawnPointTag;
        }

        public static bool RollZincraeSpawnsThisVisit(float? roll01 = null)
        {
            float roll = roll01 ?? Random.value;
            return roll < GetSpawnChancePerNightMarket();
        }

        public static bool ShouldSpawnNoteInsteadOfZincrae(int friendshipHearts, bool zincraeRollPassed)
        {
            return !zincraeRollPassed && friendshipHearts >= 1;
        }
    }
}
