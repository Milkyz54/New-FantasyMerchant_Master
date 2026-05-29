using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorWarpPlacementRulesTests
    {
        [Test]
        public void AscendWarpPosition_ChangesEachFloor()
        {
            Vector3 f1 = DungeonFloorWarpPlacementRules.GetAscendWorldPosition(1);
            Vector3 f2 = DungeonFloorWarpPlacementRules.GetAscendWorldPosition(2);
            Vector3 f3 = DungeonFloorWarpPlacementRules.GetAscendWorldPosition(3);
            Assert.AreNotEqual(f1, f2);
            Assert.AreNotEqual(f2, f3);
        }

        [Test]
        public void DescendWarpPosition_ChangesEachFloor()
        {
            Vector3 f2 = DungeonFloorWarpPlacementRules.GetDescendWorldPosition(2);
            Vector3 f3 = DungeonFloorWarpPlacementRules.GetDescendWorldPosition(3);
            Vector3 f4 = DungeonFloorWarpPlacementRules.GetDescendWorldPosition(4);
            Assert.AreNotEqual(f2, f3);
            Assert.AreNotEqual(f3, f4);
        }

        [Test]
        public void Warps_OnSameFloor_AreOppositeCorners()
        {
            for (int floor = 1; floor <= 4; floor++)
            {
                Vector3 up = DungeonFloorWarpPlacementRules.GetAscendWorldPosition(floor);
                Vector3 down = DungeonFloorWarpPlacementRules.GetDescendWorldPosition(floor);
                Assert.Greater(Vector2.Distance(up, down), 15f);
            }
        }

        [Test]
        public void AscendWarpPosition_UniqueAcrossAllTenFloors()
        {
            var seen = new System.Collections.Generic.HashSet<Vector3>();
            for (int floor = 1; floor <= 10; floor++)
            {
                Vector3 up = DungeonFloorWarpPlacementRules.GetAscendWorldPosition(floor);
                Assert.IsTrue(seen.Add(up), $"Floor {floor} repeats ascend warp position");
            }
        }
    }
}
