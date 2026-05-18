using System;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§6.4 winter forest spawns (SeasonSystem_FarmAndCraft.md).</summary>
    public static class WinterForestSpawnRules
    {
        public const string WinterMushroomId = "WinterMushroom";
        public const string DeerMeatId = "DeerMeat";
        public const string CommonFishId = "FishMeat";
        public const string IceFishId = "IceFish";
        public const string ForestSceneName = "ForestZone";
        public const int TtlDays = 3;
        public const int MinSpawnCount = 3;
        public const int MaxSpawnCount = 6;
        public const float CommonFishSpawnRateMultiplier = 1.5f;
        public const float IceFishSpawnRateMultiplier = 2f;

        public static bool IsWinterSeason(SeasonType season) => season == SeasonType.Winter;

        public static bool ShouldSpawnToday(int dayInSeason)
        {
            if (dayInSeason < 1)
            {
                return false;
            }

            return (dayInSeason - 1) % 3 == 0;
        }

        public static int RollSpawnCount(int roll0To99)
        {
            int span = MaxSpawnCount - MinSpawnCount + 1;
            return MinSpawnCount + Mathf.Abs(roll0To99) % span;
        }

        public static WinterForestSpawnKind RollSpawnKind(int roll0To99)
        {
            int r = Mathf.Abs(roll0To99) % 100;
            if (r < 30)
            {
                return WinterForestSpawnKind.WinterMushroom;
            }

            if (r < 42)
            {
                return WinterForestSpawnKind.Deer;
            }

            if (r < 87)
            {
                return WinterForestSpawnKind.CommonFish;
            }

            return WinterForestSpawnKind.IceFish;
        }

        public static string ResolveItemId(WinterForestSpawnKind kind) => kind switch
        {
            WinterForestSpawnKind.WinterMushroom => WinterMushroomId,
            WinterForestSpawnKind.CommonFish => CommonFishId,
            WinterForestSpawnKind.IceFish => IceFishId,
            _ => string.Empty
        };

        public static Vector2 RollSpawnPosition(WinterForestSpawnKind kind, int slotIndex, int dayIndex)
        {
            int salt = unchecked(dayIndex * 1597334677 ^ slotIndex * 381201916 ^ (int)kind);
            if (kind == WinterForestSpawnKind.CommonFish || kind == WinterForestSpawnKind.IceFish)
            {
                return RollInRect(salt, -2.5f, 2.5f, -1.2f, 1.2f);
            }

            return RollInRect(salt, -10.5f, 10.5f, -2.2f, 2.2f);
        }

        private static Vector2 RollInRect(int salt, float minX, float maxX, float minY, float maxY)
        {
            float tx = (Mathf.Abs(salt) % 1000) / 1000f;
            float ty = (Mathf.Abs(salt / 1000) % 1000) / 1000f;
            return new Vector2(Mathf.Lerp(minX, maxX, tx), Mathf.Lerp(minY, maxY, ty));
        }
    }
}
