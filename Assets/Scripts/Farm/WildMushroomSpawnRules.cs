using System;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§5.5 wild mushroom spawn rules (SeasonSystem_FarmAndCraft.md).</summary>
    public static class WildMushroomSpawnRules
    {
        public const string BrownMushroomId = "SHR001";
        public const string RedMushroomId = "SHR002";
        public const string PoisonMushroomId = "SHR003";
        public const string GoldenMushroomId = "SHR004";
        public const int TtlDays = 3;
        public const int MinSpawnCount = 3;
        public const int MaxSpawnCount = 6;
        public const string ForestSceneName = "ForestZone";
        public const string MeadowSceneName = "Main";

        public static bool IsRainySeason(SeasonType season) => season == SeasonType.Rainy;

        /// <summary>Spawn on rainy season days 1, 4, 7, … (global days 41, 44, 47…).</summary>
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

        public static string RollMushroomItemId(int roll0To99)
        {
            int r = Mathf.Abs(roll0To99) % 100;
            if (r < 55)
            {
                return BrownMushroomId;
            }

            if (r < 85)
            {
                return RedMushroomId;
            }

            if (r < 95)
            {
                return PoisonMushroomId;
            }

            return GoldenMushroomId;
        }

        public static bool IsPoisonous(string itemId) =>
            string.Equals(itemId, PoisonMushroomId, StringComparison.OrdinalIgnoreCase);

        public static bool IsValidPickup(string itemId) => !IsPoisonous(itemId);

        /// <summary>
        /// What a wild mushroom is in the bag. SHR001-004 were never items, so the hero bag refused them ("Bag is
        /// full" with the bag empty); they are the mushrooms ItemDB already sells and Zincrae already takes.
        /// </summary>
        public static string ResolveBagItemId(string spawnItemId)
        {
            switch (spawnItemId?.Trim())
            {
                case BrownMushroomId:
                    return "CommonMushroom";
                case RedMushroomId:
                    return "ForestMushroom";
                case PoisonMushroomId:
                    return "PoisonousMushroom";
                case GoldenMushroomId:
                    return "GoldenMushroom";
                default:
                    return spawnItemId;
            }
        }

        // Hero design v1.7: a rare night mushroom. Spawn GUIDs survive saving and re-entering
        // the forest, so a failed pickup or a full bag cannot reroll the reward.
        public static string ResolvePickup(string spawnId, string entryId, string scene, bool night)
        {
            if (night && scene == ForestSceneName && spawnId == BrownMushroomId &&
                System.Guid.TryParseExact(entryId, "N", out _) && (entryId[0] == '0' || entryId[0] == '1'))
                return "GlowingMushroom";
            return ResolveBagItemId(spawnId);
        }

        public static Vector2 RollSpawnPosition(string sceneName, int slotIndex, int dayIndex)
        {
            int salt = unchecked(dayIndex * 1597334677 ^ slotIndex * 381201916 ^ sceneName.GetHashCode());
            if (string.Equals(sceneName, ForestSceneName, StringComparison.OrdinalIgnoreCase))
            {
                return RollInRect(salt, -10.5f, 10.5f, -2.2f, 2.2f);
            }

            return RollInRect(salt, -13f, -7f, -4f, 4f);
        }

        private static Vector2 RollInRect(int salt, float minX, float maxX, float minY, float maxY)
        {
            float tx = (Mathf.Abs(salt) % 1000) / 1000f;
            float ty = (Mathf.Abs(salt / 1000) % 1000) / 1000f;
            return new Vector2(Mathf.Lerp(minX, maxX, tx), Mathf.Lerp(minY, maxY, ty));
        }
    }
}
