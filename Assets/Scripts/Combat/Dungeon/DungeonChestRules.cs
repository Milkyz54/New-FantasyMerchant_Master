using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// What a dungeon chest holds (owner 2026-12-23): things the monsters of its floor already drop, never anything of its own.
    /// How many is <see cref="FloorData.ChestRolls"/>.
    /// </summary>
    public static class DungeonChestRules
    {
        public const string OpenPrompt = "Press E to open the chest";
        public const string EmptyPrompt = "You emptied this chest today. It fills again tomorrow.";

        /// <summary>Loot lands left and right of the chest, where neither the chest nor a hero standing at it hides it.</summary>
        public static Vector3 LootOffset(int pile) => new Vector3(pile % 2 == 0 ? -0.95f : 0.95f, -0.1f - 0.25f * (pile / 2), 0f);

        /// <summary>Which row a roll between 0 and 1 lands on. A row twice as likely to drop is twice as likely here; -1 when nothing can.</summary>
        public static int Pick(IReadOnlyList<float> weights, float roll)
        {
            float total = 0f;
            int last = -1;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] <= 0f) continue;
                total += weights[i];
                last = i;
            }

            float left = roll * total;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] <= 0f) continue;
                left -= weights[i];
                if (left < 0f) return i;
            }

            return last;
        }
    }
}
