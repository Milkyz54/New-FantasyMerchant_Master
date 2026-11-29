using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §P3 — the drop table is keyed by floor AND monster type, and DungeonSystem matches both
    /// exactly with no fallback. Nothing checked that the keys matched the monsters that actually
    /// spawn, so the table drifted out of alignment unnoticed: floors 3-10 dropped nothing at all,
    /// and ten of seventeen rows named a monster that never appears on that floor.
    ///
    /// Silence was the symptom - no error, no warning, just a dungeon that paid nothing. These are
    /// what make that loud.
    /// </summary>
    public class DungeonItemDropTableCoverageTests
    {
        private readonly struct DropRow
        {
            public readonly int Floor;
            public readonly string ItemId;
            public readonly int Min;
            public readonly int Max;
            public readonly float Rate;
            public readonly string MonsterTypeId;

            public DropRow(int floor, string itemId, int min, int max, float rate, string monsterTypeId)
            {
                Floor = floor;
                ItemId = itemId;
                Min = min;
                Max = max;
                Rate = rate;
                MonsterTypeId = monsterTypeId;
            }
        }

        private static List<DropRow> LoadRows()
        {
            TextAsset csv = Resources.Load<TextAsset>("Data/DungeonItemDropTable");
            Assert.IsNotNull(csv, "Data/DungeonItemDropTable is missing.");

            var rows = new List<DropRow>();
            string[] lines = csv.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                string[] c = line.Split(',');
                Assert.GreaterOrEqual(c.Length, 6, $"Row {i} has no MonsterTypeId: '{line}'");
                rows.Add(new DropRow(
                    int.Parse(c[0].Trim(), CultureInfo.InvariantCulture),
                    c[1].Trim(),
                    int.Parse(c[2].Trim(), CultureInfo.InvariantCulture),
                    int.Parse(c[3].Trim(), CultureInfo.InvariantCulture),
                    float.Parse(c[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture),
                    c[5].Trim()));
            }

            Assert.Greater(rows.Count, 0);
            return rows;
        }

        private static HashSet<string> SpawnedTypes(int floor)
        {
            var types = new HashSet<string>();
            foreach (DungeonFloorMonsterLayoutRules.FloorMonsterLine line
                     in DungeonFloorMonsterLayoutRules.GetSpawnLines(floor))
            {
                types.Add(line.MonsterTypeId);
            }

            return types;
        }

        [Test]
        public void EveryMonsterThatSpawns_CanDropSomething()
        {
            List<DropRow> rows = LoadRows();

            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                foreach (string type in SpawnedTypes(floor))
                {
                    bool covered = rows.Exists(r => r.Floor == floor && r.MonsterTypeId == type);
                    Assert.IsTrue(
                        covered,
                        $"Floor {floor} spawns {type} but no drop row names that pair, so killing it pays nothing.");
                }
            }
        }

        [Test]
        public void NoRowNamesAMonsterThatNeverAppearsOnThatFloor()
        {
            // DungeonSystem matches floor and monster type exactly. A row whose pair never spawns is
            // not a harmless leftover - it is loot the designer thinks exists and the player never sees.
            foreach (DropRow row in LoadRows())
            {
                Assert.IsTrue(
                    SpawnedTypes(row.Floor).Contains(row.MonsterTypeId),
                    $"Floor {row.Floor} never spawns {row.MonsterTypeId}, so '{row.ItemId}' can never drop.");
            }
        }

        [Test]
        public void AmountsAndRatesAreUsable()
        {
            foreach (DropRow row in LoadRows())
            {
                string where = $"floor {row.Floor} {row.MonsterTypeId} {row.ItemId}";
                Assert.Greater(row.Rate, 0f, $"{where}: a zero rate is a row that does nothing.");
                Assert.LessOrEqual(row.Rate, 1f, $"{where}: rate above 1 is clamped, so it hides intent.");
                Assert.GreaterOrEqual(row.Min, 1, $"{where}: minimum amount.");
                Assert.GreaterOrEqual(row.Max, row.Min, $"{where}: maximum below minimum.");
            }
        }

        [Test]
        public void ClearingADeeperFloorIsAlwaysWorthMoreThanTheOneAbove()
        {
            // The point of the whole table. Without this a tuning edit can quietly make floor 9 the
            // best farm and leave floor 10 as the one nobody has a reason to enter.
            ItemDatabase.EnsureLoaded();
            List<DropRow> rows = LoadRows();

            float previous = 0f;
            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                float value = 0f;
                foreach (DungeonFloorMonsterLayoutRules.FloorMonsterLine line
                         in DungeonFloorMonsterLayoutRules.GetSpawnLines(floor))
                {
                    foreach (DropRow row in rows)
                    {
                        if (row.Floor != floor || row.MonsterTypeId != line.MonsterTypeId)
                        {
                            continue;
                        }

                        int price = ItemDatabase.TryGetItem(row.ItemId, out ItemDbEntry entry) && entry != null
                            ? entry.sellPrice
                            : 0;
                        value += (row.Min + row.Max) * 0.5f * row.Rate * price * line.Count;
                    }
                }

                Assert.Greater(
                    value,
                    previous,
                    $"Clearing floor {floor} is worth no more than floor {floor - 1}.");
                previous = value;
            }
        }
    }
}
