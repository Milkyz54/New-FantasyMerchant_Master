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
        public void Floor9_And_10_PlanA_DisabledByDefault_WithoutCompileSymbol()
        {
            Assume.That(DungeonPlanAScope.IsCompileTimePlanAActive, Is.False);
            FloorData f9 = FloorData.CreateRuntimeStub(9, "Phantom Hall", "MS007", planAOnly: true);
            FloorData f10 = FloorData.CreateRuntimeStub(10, "Abyss", "MS007", planAOnly: true);
            Assert.IsFalse(f9.IsEnabledAtRuntime);
            Assert.IsFalse(f10.IsEnabledAtRuntime);
            Assert.IsTrue(FloorData.CreateRuntimeStub(8, "Cursed Forest", "MS003", false).IsEnabledAtRuntime);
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
            for (int floor = 1; floor <= 8; floor++)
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
