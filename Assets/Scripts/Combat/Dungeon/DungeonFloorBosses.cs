using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>One row of Data/DungeonFloorBosses.csv: the boss that waits behind the door of a floor.</summary>
    public sealed class DungeonFloorBoss
    {
        public readonly struct Drop
        {
            public readonly string ItemId;
            public readonly int Amount;
            /// <summary>1 for what it always leaves.</summary>
            public readonly float Chance;

            public Drop(string itemId, int amount, float chance)
            {
                ItemId = itemId;
                Amount = amount;
                Chance = chance;
            }
        }

        public int Floor, Attack, Exp;
        public string Id, Name;
        public float Hp, Cooldown, Speed;
        public IReadOnlyList<Drop> Drops = Array.Empty<Drop>();
    }

    /// <summary>
    /// The boss of each dungeon floor (SYSTEM_Dungeon.md §2.1 and §4.3). It appears in its room when the last ordinary monster of
    /// the floor has fallen and the boss door opens; the floor is cleared when the boss itself is beaten.
    /// </summary>
    public static class DungeonFloorBosses
    {
        public const string CsvPath = "Data/DungeonFloorBosses";
        private static List<DungeonFloorBoss> all;

        public static IReadOnlyList<DungeonFloorBoss> All => all ??= Parse(Resources.Load<TextAsset>(CsvPath) is { } csv ? csv.text : null);

        /// <summary>The boss of a floor, or null when it has none.</summary>
        public static DungeonFloorBoss For(int floor)
        {
            foreach (DungeonFloorBoss boss in All) if (boss.Floor == floor) return boss;
            return null;
        }

        public static DungeonFloorBoss Find(string id)
        {
            foreach (DungeonFloorBoss boss in All) if (string.Equals(boss.Id, id?.Trim(), StringComparison.OrdinalIgnoreCase)) return boss;
            return null;
        }

        /// <summary>Reads the table. A broken row costs that one boss, not the dungeon.</summary>
        public static List<DungeonFloorBoss> Parse(string csv)
        {
            var list = new List<DungeonFloorBoss>();
            string[] lines = (csv ?? string.Empty).Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string[] c = lines[i].Trim().Split(',');
                if (c.Length < 9 || !int.TryParse(c[0], out int floor) || c[1].Trim().Length == 0
                    || !Number(c[3], out float hp) || !Number(c[4], out float attack) || !Number(c[5], out float cooldown) || !Number(c[6], out float speed) || !Number(c[7], out float exp)) continue;
                list.Add(new DungeonFloorBoss
                {
                    Floor = floor, Id = c[1].Trim(), Name = c[2].Trim(), Hp = Mathf.Max(1f, hp), Attack = Mathf.Max(1, Mathf.RoundToInt(attack)),
                    Cooldown = Mathf.Max(.5f, cooldown), Speed = Mathf.Max(0f, speed), Exp = Mathf.Max(0, Mathf.RoundToInt(exp)), Drops = ParseDrops(c[8]),
                });
            }

            return list;
        }

        // "WoodLog 5|IronOre 1 20%": item, amount, and a chance unless it is certain
        private static List<DungeonFloorBoss.Drop> ParseDrops(string cell)
        {
            var drops = new List<DungeonFloorBoss.Drop>();
            foreach (string one in cell.Split('|'))
            {
                string[] part = one.Trim().Split(' ');
                if (part.Length < 2 || !int.TryParse(part[1], out int amount) || amount <= 0) continue;
                float chance = 100f;
                if (part.Length > 2 && !Number(part[2].TrimEnd('%'), out chance)) continue;
                drops.Add(new DungeonFloorBoss.Drop(part[0], amount, Mathf.Clamp01(chance / 100f)));
            }

            return drops;
        }

        private static bool Number(string cell, out float value) => float.TryParse(cell.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}
