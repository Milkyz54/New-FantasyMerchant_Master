using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorLayoutRulesTests
    {
        [Test]
        public void AllFloors_HaveAsciiGrid()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.IsTrue(
                    DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows),
                    $"Missing grid floor {floor}");
                Assert.Greater(DungeonFloorAsciiLayoutRules.GetColumnCount(rows), 8);
                Assert.Greater(DungeonFloorAsciiLayoutRules.GetRowCount(rows), 6);
            }
        }

        [Test]
        public void Floor1_HasSingleTreasure_PlayerStart_AndSpawnZones()
        {
            Assert.AreEqual(1, DungeonFloorAsciiLayoutRules.CountCells(1, DungeonFloorLayoutCell.TreasureChest));
            Assert.AreEqual(1, DungeonFloorAsciiLayoutRules.CountCells(1, DungeonFloorLayoutCell.PlayerStart));
            Assert.GreaterOrEqual(DungeonFloorAsciiLayoutRules.CountCells(1, DungeonFloorLayoutCell.SpawnZone), 3);
            Assert.Greater(DungeonFloorAsciiLayoutRules.CountCells(1, DungeonFloorLayoutCell.Wall), 10);
        }

        [Test]
        public void Floor2_Through_Floor5_HaveBossDoor_AndSpawnZones()
        {
            for (int floor = 2; floor <= 5; floor++)
            {
                Assert.AreEqual(1, DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.BossDoor));
                Assert.GreaterOrEqual(
                    DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.SpawnZone),
                    4,
                    $"Floor {floor} spawn zones");
            }
        }

        [Test]
        public void Floor6_And_Floor9_HaveHazardTiles()
        {
            Assert.GreaterOrEqual(DungeonFloorAsciiLayoutRules.CountCells(6, DungeonFloorLayoutCell.Hazard), 8);
            Assert.GreaterOrEqual(DungeonFloorAsciiLayoutRules.CountCells(9, DungeonFloorLayoutCell.Hazard), 4);
        }

        [Test]
        public void Floor7_HasHiddenTreasureRoom()
        {
            Assert.GreaterOrEqual(DungeonFloorAsciiLayoutRules.CountCells(7, DungeonFloorLayoutCell.TreasureChest), 1);
            Assert.GreaterOrEqual(DungeonFloorAsciiLayoutRules.CountCells(7, DungeonFloorLayoutCell.SpawnZone), 3);
        }

        [Test]
        public void Floor8_HasTreeObstacles()
        {
            Assert.GreaterOrEqual(DungeonFloorAsciiLayoutRules.CountCells(8, DungeonFloorLayoutCell.Tree), 12);
        }

        [Test]
        public void EveryFloor_UsesItsMap()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.IsTrue(DungeonFloorDataCatalog.Load(floor).IsEnabledAtRuntime, $"Floor {floor} is an empty hall");
            }
        }

        [Test]
        public void EveryFloor_HoldsOnlyWhatItsMapMeans()
        {
            // Words written on a map were once read letter by letter: "CENTER" put two exits, a chest and a tree on floor 5.
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows));
                Assert.Zero(DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.Empty), $"Floor {floor} has letters that mean nothing");
                StringAssert.DoesNotMatch("[A-Z]{3}", string.Join("\n", rows), $"Floor {floor} has a word on it");
                Assert.AreEqual(1, DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.PlayerStart), $"Floor {floor} starts");
                Assert.AreEqual(1, DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.EscapeExit), $"Floor {floor} way back");
                Assert.AreEqual(1, DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.BossSpawn), $"Floor {floor} bosses");
                Assert.AreEqual(1, DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.ExitPortal), $"Floor {floor} exits");
                Assert.AreEqual(floor == 10 ? 2 : 1, DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.TreasureChest), $"Floor {floor} chests");
                if (floor != 8) Assert.Zero(DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.Tree), $"Trees grow on floor {floor}");
            }
        }

        [Test]
        public void Floor9_CanOnlyBePassedThroughItsTwoChokes()
        {
            Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(9, out string[] rows));
            float cell = DungeonFloorAsciiLayoutRules.ResolveCellSize(rows);
            int chokes = 0;
            int bossDoor = System.Array.FindIndex(rows, r => r.Contains("B"));
            for (int row = 1; row < bossDoor; row++)
            {
                string open = rows[row].Trim('#');
                if (rows[row].Length - open.Length < 30 || open.Contains("#")) continue;
                chokes++;
                Assert.Greater(open.Length * cell, 2f, "the hero is a unit wide");
                Assert.Less(open.Length * cell, 4f, "row " + row + " is not narrow");
            }

            Assert.AreEqual(4, chokes, "two walls, two cells thick");
        }

        [Test]
        public void Floor10_BossRoomOpensToEverySide_AndOnlyLeadsOut()
        {
            Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(10, out string[] rows));
            int bossRow = System.Array.FindIndex(rows, r => r.Contains("K"));
            int bossCol = rows[bossRow].IndexOf('K');
            Assert.AreEqual(rows[0].Length / 2f, bossCol, 1.5f);
            StringAssert.DoesNotContain("#", rows[bossRow].Trim('#'), "closed to the left or right");
            for (int row = 1; row < rows.Length - 1; row++)
            {
                Assert.AreNotEqual('#', rows[row][bossCol], "closed in row " + row);
            }

            Assert.Zero(DungeonFloorAsciiLayoutRules.CountCells(10, DungeonFloorLayoutCell.StairDown));
            Assert.AreEqual(1, DungeonFloorAsciiLayoutRules.CountCells(10, DungeonFloorLayoutCell.ExitPortal));
        }

        [Test]
        public void FloorLayouts_DifferAcrossFloors()
        {
            Assert.IsFalse(
                CountSignature(1) == CountSignature(2) &&
                CountSignature(2) == CountSignature(3));
        }

        [Test]
        public void PlayerSpawn_UsesLayoutMarker_NotArenaCenter()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Vector3 spawn = DungeonFloorLayoutBootstrap.GetPlayerSpawnWorld(floor);
                Vector3 marker = DungeonFloorAsciiLayoutRules.GetFirstCellWorld(
                    floor,
                    DungeonFloorLayoutCell.PlayerStart,
                    DungeonArenaLayoutRules.ArenaCenter);
                Assert.AreEqual(marker.x, spawn.x, 0.01f);
                Assert.AreEqual(marker.y, spawn.y, 0.01f);
                Assert.IsTrue(DungeonArenaLayoutRules.IsInsideArena(spawn));
            }
        }

        [Test]
        public void FloorDataCatalog_RuntimeFallback_HasValidFloorNumber()
        {
            for (int floor = 1; floor <= 10; floor++)
            {
                FloorData data = DungeonFloorDataCatalog.Load(floor);
                Assert.IsNotNull(data);
                Assert.AreEqual(floor, data.FloorNumber);
                Assert.IsFalse(string.IsNullOrWhiteSpace(data.FloorName));
            }
        }

        private static string CountSignature(int floor)
        {
            return $"{DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.Wall)}:" +
                   $"{DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.SpawnZone)}";
        }
    }
}
