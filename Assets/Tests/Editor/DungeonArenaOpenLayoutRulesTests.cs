using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonArenaOpenLayoutRulesTests
    {
        [Test]
        public void Warps_AreOppositeCorners_OnFloor2()
        {
            Vector3 down = DungeonFloorWarpPlacementRules.GetDescendWorldPosition(2);
            Vector3 up = DungeonFloorWarpPlacementRules.GetAscendWorldPosition(2);
            Assert.Greater(Vector2.Distance(down, up), 20f);
        }

        [Test]
        public void MonsterSpawns_SpreadAcrossArena()
        {
            var spawns = DungeonArenaOpenLayoutRules.BuildSpreadMonsterSpawnPositions(1, 12);
            Assert.GreaterOrEqual(spawns.Count, 8);
            float maxDistFromCenter = 0f;
            for (int i = 0; i < spawns.Count; i++)
            {
                maxDistFromCenter = Mathf.Max(
                    maxDistFromCenter,
                    Vector2.Distance(spawns[i], DungeonArenaLayoutRules.ArenaCenter));
                Assert.IsTrue(DungeonArenaLayoutRules.IsInsideArena(spawns[i]));
            }

            Assert.Greater(maxDistFromCenter, 6f);
            for (int i = 0; i < spawns.Count; i++)
            {
                for (int j = i + 1; j < spawns.Count; j++)
                {
                    Assert.Greater(Vector2.Distance(spawns[i], spawns[j]), 2f);
                }
            }
        }
    }
}
