using UnityEngine;

namespace FantasyMerchant.Hero
{
    public enum SkillTrack
    {
        Farming,
        Fishing
    }

    /// <summary>Pure rules for farming/fishing skill levels from <see cref="HeroProgressionDataCatalog.SkillProgression"/> (HS6b display · HS8b earn).</summary>
    public static class SkillProgressionRules
    {
        public struct ExpProgress
        {
            public int level;
            public int maxLevel;
            public bool isMax;
            public int expInLevel;
            public int expNeededInLevel;
            public float fill01;
        }

        public static int GetMaxLevel(SkillTrack track)
        {
            SkillProgressionRootJson root = HeroProgressionDataCatalog.SkillProgression;
            if (track == SkillTrack.Fishing)
            {
                return root?.fishing != null ? Mathf.Max(1, root.fishing.maxLevel) : 20;
            }

            return root?.farming != null ? Mathf.Max(1, root.farming.maxLevel) : 20;
        }

        public static int[] GetLevelThresholds(SkillTrack track)
        {
            SkillProgressionRootJson root = HeroProgressionDataCatalog.SkillProgression;
            if (track == SkillTrack.Fishing)
            {
                return root?.fishing?.levelThresholds;
            }

            return root?.farming?.levelThresholds;
        }

        public static int GetLevel(SkillTrack track, int totalExp)
        {
            return GetLevelFromTotalExp(GetLevelThresholds(track), GetMaxLevel(track), totalExp);
        }

        public static ExpProgress GetProgress(SkillTrack track, int totalExp)
        {
            return GetProgress(GetLevelThresholds(track), GetMaxLevel(track), totalExp);
        }

        public static int GetLevelFromTotalExp(int[] levelThresholds, int maxLevel, int totalExp)
        {
            if (levelThresholds == null || levelThresholds.Length == 0)
            {
                return 1;
            }

            int clampedMax = Mathf.Max(1, maxLevel);
            int level = 1;
            for (int i = 1; i < levelThresholds.Length; i++)
            {
                if (totalExp >= levelThresholds[i])
                {
                    level = i + 1;
                }
                else
                {
                    break;
                }
            }

            return Mathf.Clamp(level, 1, clampedMax);
        }

        public static ExpProgress GetProgress(int[] levelThresholds, int maxLevel, int totalExp)
        {
            int clampedExp = Mathf.Max(0, totalExp);
            int clampedMax = Mathf.Max(1, maxLevel);
            int level = GetLevelFromTotalExp(levelThresholds, clampedMax, clampedExp);
            bool isMax = level >= clampedMax;

            int currentThreshold = 0;
            if (levelThresholds != null && levelThresholds.Length > 0)
            {
                int index = Mathf.Clamp(level - 1, 0, levelThresholds.Length - 1);
                currentThreshold = levelThresholds[index];
            }

            if (isMax)
            {
                return new ExpProgress
                {
                    level = level,
                    maxLevel = clampedMax,
                    isMax = true,
                    expInLevel = 0,
                    expNeededInLevel = 0,
                    fill01 = 1f
                };
            }

            int nextThreshold = currentThreshold;
            if (levelThresholds != null && level < levelThresholds.Length)
            {
                nextThreshold = levelThresholds[level];
            }

            int span = Mathf.Max(1, nextThreshold - currentThreshold);
            int expInLevel = Mathf.Clamp(clampedExp - currentThreshold, 0, span);
            float fill01 = Mathf.Clamp01((float)expInLevel / span);
            return new ExpProgress
            {
                level = level,
                maxLevel = clampedMax,
                isMax = false,
                expInLevel = expInLevel,
                expNeededInLevel = span,
                fill01 = fill01
            };
        }
    }
}
