using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §P2 — DungeonFloors.csv asks for 12 monsters a floor, the layouts carry 4-15 'S' cells, and
    /// MonsterSpawner clamps to Min(positions, pool). So the level art decided the monster count and
    /// the CSV column did nothing: floors 4, 5 and 7 shipped four monsters out of twelve, and raising
    /// monster_count would have changed nothing at all. These lock the layout to saying *where* and
    /// the CSV to saying *how many*.
    /// </summary>
    public class DungeonSpawnPointTopUpRulesTests
    {
        private static Vector3[] Build(
            IReadOnlyList<Vector3> marked,
            IReadOnlyList<Vector3> fill,
            Vector3 playerStart,
            int required)
        {
            return DungeonSpawnPointTopUpRules.BuildSpawnPositions(
                marked,
                fill,
                playerStart,
                DungeonSpawnPointTopUpRules.DefaultKeepClearRadius,
                DungeonSpawnPointTopUpRules.DefaultDuplicateOffset,
                required);
        }

        private static List<Vector3> Row(int count, float y = 0f, float spacing = 5f)
        {
            var cells = new List<Vector3>(count);
            for (int i = 0; i < count; i++)
            {
                cells.Add(new Vector3(i * spacing, y, 0f));
            }

            return cells;
        }

        [Test]
        public void ThePlanIsHonoured_WhenTheLayoutHasFewerMarkedCellsThanTheCsvAsksFor()
        {
            // Floor 4's real shape: four 'S' cells against a CSV asking for twelve monsters.
            Vector3[] result = Build(Row(4, 0f), Row(40, 40f), new Vector3(-100f, 0f, 0f), 12);

            Assert.AreEqual(12, result.Length, "monster_count decides the count, not the number of 'S' cells.");
        }

        [Test]
        public void MarkedCellsComeFirst_AndKeepTheirAuthoredOrder()
        {
            List<Vector3> marked = Row(3, 0f);
            Vector3[] result = Build(marked, Row(20, 40f), new Vector3(-100f, 0f, 0f), 10);

            for (int i = 0; i < marked.Count; i++)
            {
                Assert.AreEqual(marked[i], result[i], "A designer who placed an 'S' still gets a monster there.");
            }
        }

        [Test]
        public void NoPlan_LeavesTheAuthoredCellsExactlyAsTheyAre()
        {
            // Zero means no CSV row to honour - not "spawn nothing" and not "fill the floor".
            Vector3[] result = Build(Row(5), Row(50, 40f), Vector3.zero, 0);

            Assert.AreEqual(5, result.Length);
        }

        [Test]
        public void MoreMarkedCellsThanPlanned_TakesOnlyWhatThePlanAsksFor()
        {
            Vector3[] result = Build(Row(15), Row(50, 40f), new Vector3(-100f, 0f, 0f), 8);

            Assert.AreEqual(8, result.Length);
        }

        [Test]
        public void AddedMonstersSpreadOut_RatherThanClumpingBesideTheFirstOnes()
        {
            // One marked cell at the origin and a long row of free tiles. A naive "take the next
            // candidate" fill would stack the additions at one end of the floor.
            var marked = new List<Vector3> { Vector3.zero };
            Vector3[] result = Build(marked, Row(20, 0f, 5f), new Vector3(0f, -100f, 0f), 4);

            Assert.AreEqual(4, result.Length);

            float nearest = float.MaxValue;
            for (int i = 0; i < result.Length; i++)
            {
                for (int j = i + 1; j < result.Length; j++)
                {
                    nearest = Mathf.Min(nearest, Vector3.Distance(result[i], result[j]));
                }
            }

            Assert.Greater(nearest, 15f, "Farthest-first should push the additions across the floor.");
        }

        [Test]
        public void TilesBesideTheEntry_AreHeldBackWhileThereIsRoomElsewhere()
        {
            Vector3 playerStart = Vector3.zero;
            var beside = new Vector3(1f, 0f, 0f); // inside DefaultKeepClearRadius
            var fill = new List<Vector3> { beside };
            fill.AddRange(Row(10, 50f));

            Vector3[] result = Build(new List<Vector3>(), fill, playerStart, 5);

            Assert.AreEqual(5, result.Length);
            CollectionAssert.DoesNotContain(result, beside, "Arriving inside a mob is not difficulty.");
        }

        [Test]
        public void AMarkedCellBesideTheEntry_IsHeldBackToo_AndItsMonsterStandsElsewhere()
        {
            var beside = new Vector3(1f, 0f, 0f);
            var away = new Vector3(20f, 0f, 0f);

            Vector3[] result = Build(new List<Vector3> { beside, away }, Row(10, 50f), Vector3.zero, 5);

            Assert.AreEqual(5, result.Length);
            CollectionAssert.DoesNotContain(result, beside, "Arriving inside a mob is not difficulty.");
            CollectionAssert.Contains(result, away);
        }

        /// <summary>Re-check of 2026-12-26: on floors 1, 5, 6, 7 and 8 a marked monster stood 0 to 1.1 units from where the hero comes in.</summary>
        [Test]
        public void OnEveryRealFloor_NobodyStandsWhereTheHeroComesIn([NUnit.Framework.Range(1, 10)] int floor)
        {
            Assert.IsTrue(DungeonFloorLayoutBootstrap.TryGetSpawnZonePositions(floor, out IReadOnlyList<Vector3> marked));
            var fill = new List<Vector3>();
            DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.Floor, fill);
            if (DungeonBossDoorRules.TryGetGap(floor, out Rect door)) fill.RemoveAll(cell => DungeonBossDoorRules.IsBeyond(door, cell));
            Vector3 entry = DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterAscendingToFloor(floor);

            Vector3[] result = Build(marked, fill, entry, 30);

            Assert.AreEqual(30, result.Length);
            foreach (Vector3 at in result)
                Assert.GreaterOrEqual(Vector2.Distance(at, entry), DungeonSpawnPointTopUpRules.DefaultKeepClearRadius - .001f, $"Floor {floor}: a monster at {at}.");
        }

        [Test]
        public void TilesBesideTheEntry_AreUsedRatherThanLeaveMonstersUnspawned()
        {
            Vector3 playerStart = Vector3.zero;
            var beside = new Vector3(1f, 0f, 0f);
            var fill = new List<Vector3> { beside, new Vector3(50f, 0f, 0f) };

            Vector3[] result = Build(new List<Vector3>(), fill, playerStart, 2);

            Assert.AreEqual(2, result.Length);
            CollectionAssert.Contains(result, beside, "Holding a tile back must not cost a monster.");
        }

        [Test]
        public void AFloorWithFewerTilesThanMonsters_StillGetsItsMonsters_NudgedApart()
        {
            var marked = new List<Vector3> { Vector3.zero, new Vector3(10f, 0f, 0f) };
            Vector3[] result = Build(marked, new List<Vector3>(), new Vector3(0f, -100f, 0f), 6);

            Assert.AreEqual(6, result.Length);

            for (int i = 0; i < result.Length; i++)
            {
                for (int j = i + 1; j < result.Length; j++)
                {
                    Assert.AreNotEqual(result[i], result[j], "Two monsters must not be one sprite hiding another.");
                }
            }
        }

        [Test]
        public void TheResultIsReproducible_SoAFloorLooksTheSameEachEntry()
        {
            Vector3[] first = Build(Row(3), Row(30, 40f), Vector3.zero, 20);
            Vector3[] second = Build(Row(3), Row(30, 40f), Vector3.zero, 20);

            CollectionAssert.AreEqual(first, second);
        }

        [Test]
        public void EveryRealFloor_HasRoomForTheOwnersTargetOfThirty()
        {
            // The real ASCII layouts, not a fixture: 265-513 walkable tiles each, so the owner's
            // target needs no new level art - only a CSV row the spawner stops ignoring.
            var marked = new List<Vector3>();
            var fill = new List<Vector3>();

            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.SpawnZone, marked);
                DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.Floor, fill);

                Vector3[] result = Build(
                    new List<Vector3>(marked),
                    new List<Vector3>(fill),
                    DungeonFloorLayoutBootstrap.GetPlayerSpawnWorld(floor),
                    30);

                Assert.AreEqual(30, result.Length, $"Floor {floor} cannot hold 30 monsters.");

                var seen = new HashSet<Vector3>();
                for (int i = 0; i < result.Length; i++)
                {
                    Assert.IsTrue(seen.Add(result[i]), $"Floor {floor} put two monsters on one tile.");
                }
            }
        }
    }
}
