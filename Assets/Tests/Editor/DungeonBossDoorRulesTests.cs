using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Owner, 2026-12-26 (item 17): nobody walks past a wall. The door of the boss's room shut only the middle of its doorway, one could walk
    /// round it, and some of the monsters that must fall before it opens stood behind it. DUNGEON_FloorLayouts.md: "B = Boss Door", open once
    /// every ordinary monster is beaten.
    /// </summary>
    public sealed class DungeonBossDoorRulesTests
    {
        private static readonly Vector2Int[] Ways = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        private static string[] Map(int floor)
        {
            Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows), "floor " + floor);
            return rows;
        }

        private static bool Solid(string[] rows, int col, int row) => row < 0 || row >= rows.Length || col < 0 || col >= rows[row].Length
            || DungeonFloorAsciiLayoutRules.ParseCell(rows[row][col]) is DungeonFloorLayoutCell.Wall or DungeonFloorLayoutCell.Tree or DungeonFloorLayoutCell.Empty;

        // Every cell somebody gets to on foot from where the hero enters the floor.
        private static HashSet<Vector2Int> Walk(string[] rows, bool doorShut)
        {
            bool hasDoor = DungeonBossDoorRules.TryGetGap(rows, out int doorRow, out int first, out int last);
            int startRow = System.Array.FindIndex(rows, r => r.Contains('P'));
            var start = new Vector2Int(rows[startRow].IndexOf('P'), startRow);
            var been = new HashSet<Vector2Int> { start };
            var next = new Queue<Vector2Int>(been);
            while (next.Count > 0)
            {
                Vector2Int at = next.Dequeue();
                foreach (Vector2Int way in Ways)
                {
                    Vector2Int to = at + way;
                    if (Solid(rows, to.x, to.y) || (doorShut && hasDoor && to.y == doorRow && to.x >= first && to.x <= last)) continue;
                    if (been.Add(to)) next.Enqueue(to);
                }
            }
            return been;
        }

        private static IEnumerable<Vector2Int> Cells(string[] rows, params DungeonFloorLayoutCell[] kinds)
        {
            for (int row = 0; row < rows.Length; row++)
                for (int col = 0; col < rows[row].Length; col++)
                    if (kinds.Contains(DungeonFloorAsciiLayoutRules.ParseCell(rows[row][col]))) yield return new Vector2Int(col, row);
        }

        [Test]
        public void EveryFloorWithADoor_HasItFromWallToWall()
        {
            for (int floor = DungeonFloorAscendRules.MinFloor; floor < DungeonFloorAscendRules.MaxFloor; floor++)
            {
                string[] rows = Map(floor);
                Assert.IsTrue(DungeonBossDoorRules.TryGetGap(rows, out int row, out int first, out int last), "floor " + floor);
                Assert.AreEqual('B', rows[row][(first + last) / 2], $"floor {floor}: the door stands in the middle of its doorway");
                for (int col = 0; col < rows[row].Length; col++)
                    Assert.AreEqual(col < first || col > last, Solid(rows, col, row), $"floor {floor}: the wall of the door has another hole at column {col}: {rows[row]}");
                Assert.IsTrue(DungeonBossDoorRules.TryGetGap(floor, out Rect gap));
                float cell = DungeonFloorAsciiLayoutRules.ResolveCellSize(rows);
                Assert.AreEqual((last - first + 1) * cell, gap.width, .01f, "floor " + floor);
                Assert.AreEqual(cell, gap.height, .01f, "floor " + floor);
                Assert.IsTrue(gap.Contains((Vector2)DungeonFloorAsciiLayoutRules.CellToWorld(rows, first, row)) && gap.Contains((Vector2)DungeonFloorAsciiLayoutRules.CellToWorld(rows, last, row)));
            }

            Assert.IsFalse(DungeonBossDoorRules.TryGetGap(DungeonFloorAscendRules.MaxFloor, out Rect none), "the last floor is one great hall");
            Assert.AreEqual(default(Rect), none);
            Assert.IsFalse(DungeonBossDoorRules.TryGetGap(null, out _, out _, out _));
        }

        [Test]
        public void BehindTheShutDoor_WaitsOnlyTheBoss_AndTheOpenDoorLeadsEverywhere()
        {
            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                string[] rows = Map(floor);
                bool hasDoor = DungeonBossDoorRules.TryGetGap(rows, out _, out _, out _);
                HashSet<Vector2Int> shut = Walk(rows, doorShut: true), open = Walk(rows, doorShut: false);
                foreach (Vector2Int cell in Cells(rows, DungeonFloorLayoutCell.SpawnZone, DungeonFloorLayoutCell.EscapeExit))
                    Assert.IsTrue(shut.Contains(cell), $"floor {floor}: a monster's place or the way out at {cell} lies behind the shut door");
                foreach (Vector2Int cell in Cells(rows, DungeonFloorLayoutCell.BossSpawn, DungeonFloorLayoutCell.StairDown, DungeonFloorLayoutCell.ExitPortal))
                    Assert.AreEqual(!hasDoor, shut.Contains(cell), $"floor {floor}: one gets past the shut door to {cell}");
                foreach (Vector2Int cell in Cells(rows, DungeonFloorLayoutCell.SpawnZone, DungeonFloorLayoutCell.EscapeExit, DungeonFloorLayoutCell.BossSpawn, DungeonFloorLayoutCell.StairDown,
                             DungeonFloorLayoutCell.ExitPortal, DungeonFloorLayoutCell.TreasureChest, DungeonFloorLayoutCell.Trap, DungeonFloorLayoutCell.Hazard))
                    Assert.IsTrue(open.Contains(cell), $"floor {floor}: nobody ever gets to {cell}");
            }
        }

        [Test]
        public void NoOrdinaryMonster_IsPutBehindTheDoorItKeepsShut()
        {
            MethodInfo fill = typeof(DungeonArenaLayoutBootstrap).GetMethod("CollectFillCells", BindingFlags.NonPublic | BindingFlags.Static);
            for (int floor = DungeonFloorAscendRules.MinFloor; floor < DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.IsTrue(DungeonBossDoorRules.TryGetGap(floor, out Rect door));
                Assert.IsTrue(DungeonFloorLayoutBootstrap.TryGetSpawnZonePositions(floor, out IReadOnlyList<Vector3> zones), "floor " + floor);
                var free = (List<Vector3>)fill.Invoke(null, new object[] { floor });
                int planned = 10 + 2 * floor; // DungeonFloors.csv
                Assert.GreaterOrEqual(zones.Count + free.Count, planned, $"floor {floor}: the hall is too small for its monsters");
                Vector3[] places = DungeonSpawnPointTopUpRules.BuildSpawnPositions(zones, free, DungeonFloorLayoutBootstrap.GetPlayerSpawnWorld(floor),
                    DungeonSpawnPointTopUpRules.DefaultKeepClearRadius, DungeonSpawnPointTopUpRules.DefaultDuplicateOffset, planned);
                Assert.AreEqual(planned, places.Length, "floor " + floor);
                foreach (Vector3 place in places) Assert.Less(place.y, door.yMin, $"floor {floor}: a monster at {place} is behind the door or in it, {door}");
                Vector2 den = DungeonFloorAsciiLayoutRules.GetFirstCellWorld(floor, DungeonFloorLayoutCell.BossSpawn, Vector3.zero);
                Assert.IsTrue(DungeonBossDoorRules.IsBeyond(door, den), $"floor {floor}: the boss is not behind its door");
                Assert.IsFalse(DungeonBossDoorRules.IsBeyond(door, DungeonFloorLayoutBootstrap.GetPlayerSpawnWorld(floor)), "floor " + floor);
            }
        }

        [Test]
        public void PictureOfEveryDoor_IsAsWideAsItsDoorway_AndEndsWithTheWall()
        {
            float wallFoot = WorldArt.Get("d_wall_1").bounds.min.y;
            for (int floor = DungeonFloorAscendRules.MinFloor; floor < DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.IsTrue(DungeonBossDoorRules.TryGetGap(floor, out Rect gap));
                string id = "d_bossdoor_" + floor;
                Assert.IsTrue(WorldArt.Has(id), id);
                Bounds door = WorldArt.Get(id).bounds;
                Assert.AreEqual(gap.width, door.size.x, .06f, id + " leaves a slit beside it or lies on the walls");
                Assert.AreEqual(0f, door.center.x, .03f, id);
                Assert.AreEqual(wallFoot, door.min.y - .325f, .1f, id + " ends higher or lower than the wall beside it");   // it stands on the lower edge of an object .65 high
            }
        }

        [Test]
        public void SmallMap_ShowsTheWholeDoor()
        {
            for (int floor = DungeonFloorAscendRules.MinFloor; floor < DungeonFloorAscendRules.MaxFloor; floor++)
            {
                string[] rows = Map(floor);
                Assert.IsTrue(DungeonBossDoorRules.TryGetGap(rows, out int row, out int first, out int last));
                Color32[] plan = MiniMapRules.Plan(rows, out int width, out int height);
                int cols = rows.Max(r => r.Length), dots = width / cols;
                Assert.AreEqual(rows.Length * dots, height);
                var wood = new HashSet<Color32> { new(240, 188, 84, 255), new(138, 78, 38, 255) };
                for (int col = 0; col < rows[row].Length; col++)
                {
                    int painted = 0;
                    for (int j = 0; j < dots; j++)
                        for (int i = 0; i < dots; i++)
                            painted += wood.Contains(plan[(row * dots + j) * width + col * dots + i]) ? 1 : 0;
                    Assert.AreEqual(col >= first && col <= last ? dots * dots : 0, painted, $"floor {floor}, column {col}");
                }
            }
        }
    }
}
