using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorPathLayoutRulesTests
    {
        [Test]
        public void Floor1_And_Floor2_WalkableSets_Differ()
        {
            HashSet<Vector2Int> f1 = DungeonFloorPathLayoutRules.BuildWalkableCells(1);
            HashSet<Vector2Int> f2 = DungeonFloorPathLayoutRules.BuildWalkableCells(2);
            Assert.Greater(f1.Count, 8);
            Assert.Greater(f2.Count, 8);
            Assert.IsFalse(SetsEqual(f1, f2));
        }

        [Test]
        public void Stairs_And_PlayerSpawn_OnWalkableCells()
        {
            for (int floor = 1; floor <= 3; floor++)
            {
                Assert.Greater(DungeonFloorPathLayoutRules.BuildWalkableCells(floor).Count, 0);
                Vector3 spawn = DungeonFloorPathLayoutRules.GetPlayerSpawnWorld(floor);
                Vector3 stairs = DungeonFloorPathLayoutRules.GetStairsWorldPosition(floor);
                Assert.IsTrue(DungeonFloorPathLayoutRules.IsWalkableWorld(floor, spawn));
                Assert.IsTrue(DungeonFloorPathLayoutRules.IsWalkableWorld(floor, stairs));
            }
        }

        [Test]
        public void MonsterSpawns_StayOnWalkablePath()
        {
            IReadOnlyList<Vector3> spawns = DungeonFloorPathLayoutRules.BuildMonsterSpawnPositions(5, 12);
            Assert.GreaterOrEqual(spawns.Count, 4);
            for (int i = 0; i < spawns.Count; i++)
            {
                Assert.IsTrue(
                    DungeonFloorPathLayoutRules.IsWalkableWorld(5, spawns[i]),
                    $"Spawn {i} off path");
            }
        }

        private static bool SetsEqual(HashSet<Vector2Int> a, HashSet<Vector2Int> b)
        {
            if (a.Count != b.Count)
            {
                return false;
            }

            foreach (Vector2Int cell in a)
            {
                if (!b.Contains(cell))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
