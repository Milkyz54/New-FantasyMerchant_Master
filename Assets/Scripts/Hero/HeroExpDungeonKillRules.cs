using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Pure dungeon hero EXP rules (HS8).</summary>
    public static class HeroExpDungeonKillRules
    {
        public const float NightExpMultiplier = 1.1f;

        public static int GetBaseKillExp(string monsterTypeId)
        {
            return Combat.Dungeon.DungeonFloorBosses.Find(monsterTypeId) is { } boss ? boss.Exp : HeroProgressionRules.GetDungeonKillExp(monsterTypeId);
        }

        public static int ApplyNightMultiplier(int baseExp, bool isNight)
        {
            if (baseExp <= 0 || !isNight)
            {
                return baseExp;
            }

            return Mathf.Max(1, Mathf.RoundToInt(baseExp * NightExpMultiplier));
        }

        public static int ResolveKillExp(string monsterTypeId, bool isNight)
        {
            return ApplyNightMultiplier(GetBaseKillExp(monsterTypeId), isNight);
        }

        public static int GetFloorClearBonus(int floorNumber)
        {
            int floor = Mathf.Max(1, floorNumber);
            return 25 + floor * 5;
        }
    }
}
