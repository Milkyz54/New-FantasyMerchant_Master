using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorMonsterLayoutRulesTests
    {
        [Test]
        public void Floor1_OnlySlime()
        {
            IReadOnlyList<DungeonFloorMonsterLayoutRules.FloorMonsterLine> lines =
                DungeonFloorMonsterLayoutRules.GetSpawnLines(1);
            Assert.AreEqual(1, lines.Count);
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdSlime, lines[0].MonsterTypeId);
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.PrefabSlime, lines[0].PrefabName);
        }

        [Test]
        public void Floor2_GoblinAndSlime()
        {
            IReadOnlyList<DungeonFloorMonsterLayoutRules.FloorMonsterLine> lines =
                DungeonFloorMonsterLayoutRules.GetSpawnLines(2);
            Assert.AreEqual(2, lines.Count);
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdGoblin, lines[0].MonsterTypeId);
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdSlime, lines[1].MonsterTypeId);
        }

        [Test]
        public void Floor3_PrimaryWolf_SecondaryGoblin()
        {
            Assert.AreEqual(
                DungeonFloorMonsterLayoutRules.IdWolf,
                DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(3));
        }

        [Test]
        public void Floor4_PrimarySkeleton_SecondaryWolf()
        {
            IReadOnlyList<DungeonFloorMonsterLayoutRules.FloorMonsterLine> lines =
                DungeonFloorMonsterLayoutRules.GetSpawnLines(4);
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdSkeleton, lines[0].MonsterTypeId);
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdWolf, lines[1].MonsterTypeId);
        }

        [Test]
        public void Floors1Through6_PrimaryMonsterIdsAreDistinct()
        {
            var seen = new HashSet<string>();
            for (int floor = 1; floor <= 6; floor++)
            {
                string id = DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(floor);
                Assert.IsTrue(seen.Add(id), $"Duplicate primary monster on floor {floor}: {id}");
            }
        }

        [Test]
        public void EachFloor_HasExpectedPrimaryMonsterId()
        {
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdSlime, DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(1));
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdGoblin, DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(2));
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdWolf, DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(3));
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdSkeleton, DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(4));
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdOrc, DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(5));
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdElemental, DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(6));
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdSkeleton, DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(7));
            Assert.AreEqual(DungeonFloorMonsterLayoutRules.IdWolf, DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(8));
        }

        [Test]
        public void Floor9_And_Floor10_UsePhantomPrimary()
        {
            Assert.AreEqual(
                DungeonFloorMonsterLayoutRules.IdPhantom,
                DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(9));
            Assert.AreEqual(
                DungeonFloorMonsterLayoutRules.IdPhantom,
                DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(10));
        }

        [Test]
        public void Floor10_IncludesAllPlanBMonsterTypes()
        {
            var ids = new HashSet<string>();
            IReadOnlyList<DungeonFloorMonsterLayoutRules.FloorMonsterLine> lines =
                DungeonFloorMonsterLayoutRules.GetSpawnLines(10);
            for (int i = 0; i < lines.Count; i++)
            {
                ids.Add(lines[i].MonsterTypeId);
            }

            Assert.IsTrue(ids.Contains(DungeonFloorMonsterLayoutRules.IdSlime));
            Assert.IsTrue(ids.Contains(DungeonFloorMonsterLayoutRules.IdGoblin));
            Assert.IsTrue(ids.Contains(DungeonFloorMonsterLayoutRules.IdWolf));
            Assert.IsTrue(ids.Contains(DungeonFloorMonsterLayoutRules.IdSkeleton));
            Assert.IsTrue(ids.Contains(DungeonFloorMonsterLayoutRules.IdOrc));
            Assert.IsTrue(ids.Contains(DungeonFloorMonsterLayoutRules.IdElemental));
            Assert.IsTrue(ids.Contains(DungeonFloorMonsterLayoutRules.IdPhantom));
        }

        [Test]
        public void CsvRows_MatchRules_AllFloors()
        {
            TextAsset csv = Resources.Load<TextAsset>("Data/DungeonFloors");
            Assert.IsNotNull(csv, "Missing Resources/Data/DungeonFloors");

            List<CsvRow> parsed = ParseCsv(csv.text);
            for (int floor = 1; floor <= DungeonFloorMonsterLayoutRules.MaxFloorPlanA; floor++)
            {
                IReadOnlyList<DungeonFloorMonsterLayoutRules.FloorMonsterLine> expected =
                    DungeonFloorMonsterLayoutRules.GetSpawnLines(floor);
                List<CsvRow> actual = parsed.FindAll(r => r.Floor == floor);
                Assert.AreEqual(expected.Count, actual.Count, $"Floor {floor} row count");

                for (int i = 0; i < expected.Count; i++)
                {
                    DungeonFloorMonsterLayoutRules.FloorMonsterLine exp = expected[i];
                    CsvRow act = actual[i];
                    Assert.AreEqual(exp.PrefabName, act.PrefabName, $"Floor {floor} line {i} prefab");
                    Assert.AreEqual(exp.MonsterTypeId, act.MonsterTypeId, $"Floor {floor} line {i} id");
                    Assert.AreEqual(exp.Count, act.Count, $"Floor {floor} line {i} count");
                    Assert.AreEqual(exp.ClearRewardGold, act.ClearRewardGold, $"Floor {floor} line {i} gold");
                }
            }
        }

        private struct CsvRow
        {
            public int Floor;
            public string PrefabName;
            public int Count;
            public int ClearRewardGold;
            public string MonsterTypeId;
        }

        private static List<CsvRow> ParseCsv(string text)
        {
            var rows = new List<CsvRow>();
            string[] lines = text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 6)
                {
                    continue;
                }

                if (!int.TryParse(cols[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int floor))
                {
                    continue;
                }

                if (!int.TryParse(cols[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int count))
                {
                    count = 1;
                }

                if (!int.TryParse(cols[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int gold))
                {
                    gold = 100;
                }

                rows.Add(new CsvRow
                {
                    Floor = floor,
                    PrefabName = cols[1].Trim(),
                    Count = count,
                    ClearRewardGold = gold,
                    MonsterTypeId = cols[5].Trim()
                });
            }

            return rows;
        }
    }
}
