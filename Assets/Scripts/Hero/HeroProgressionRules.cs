using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Pure rules for hero level / stamina from <see cref="HeroProgressionDataCatalog"/> (HS2).</summary>
    public static class HeroProgressionRules
    {
        public const string MerchantHeroId = "HR000";

        public static int GetLevelFromTotalExp(int totalExp)
        {
            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            if (data?.levelThresholds == null || data.levelThresholds.Length == 0)
            {
                return 1;
            }

            int maxLevel = Mathf.Max(1, data.maxLevel);
            int level = 1;
            for (int i = 1; i < data.levelThresholds.Length; i++)
            {
                if (totalExp >= data.levelThresholds[i])
                {
                    level = i + 1;
                }
                else
                {
                    break;
                }
            }

            return Mathf.Clamp(level, 1, maxLevel);
        }

        public static int GetExpToNextLevel(int totalExp)
        {
            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            if (data?.levelThresholds == null || data.levelThresholds.Length == 0)
            {
                return 0;
            }

            int level = GetLevelFromTotalExp(totalExp);
            int maxLevel = Mathf.Max(1, data.maxLevel);
            if (level >= maxLevel)
            {
                return 0;
            }

            int nextIndex = Mathf.Clamp(level, 1, data.levelThresholds.Length - 1);
            int nextThreshold = data.levelThresholds[nextIndex];
            return Mathf.Max(0, nextThreshold - totalExp);
        }

        public static int GetMaxStaminaForLevel(int level)
        {
            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            int baseStamina = data != null ? data.maxStaminaBase : 100;
            int perLevel = data != null ? data.maxStaminaPerLevel : 5;
            int clampedLevel = Mathf.Clamp(level, 1, data != null ? Mathf.Max(1, data.maxLevel) : 20);
            return baseStamina + (clampedLevel - 1) * perLevel;
        }

        public static int GetMaxStaminaForTotalExp(int totalExp)
        {
            return GetMaxStaminaForLevel(GetLevelFromTotalExp(totalExp));
        }

        public static int GetDungeonKillExp(string monsterTypeId)
        {
            if (string.IsNullOrWhiteSpace(monsterTypeId))
            {
                return 0;
            }

            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            MonsterKillExpRowJson[] rows = data?.dungeonKillExp;
            if (rows == null)
            {
                return 0;
            }

            string id = monsterTypeId.Trim();
            for (int i = 0; i < rows.Length; i++)
            {
                MonsterKillExpRowJson row = rows[i];
                if (row != null && row.monsterTypeId == id)
                {
                    return Mathf.Max(0, row.exp);
                }
            }

            return 0;
        }
    }
}
