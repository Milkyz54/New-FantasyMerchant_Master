using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorWarpRulesTests
    {
        [Test]
        public void CanDescendViaStairs_Floor1_False_Floor2_True()
        {
            Assert.IsFalse(DungeonFloorAscendRules.CanDescendViaStairs(1));
            Assert.IsTrue(DungeonFloorAscendRules.CanDescendViaStairs(2));
            Assert.AreEqual(1, DungeonFloorAscendRules.GetPreviousFloor(2));
        }

        [Test]
        public void AscendWarpPosition_DiffersBetweenFloors()
        {
            Vector3 up1 = DungeonFloorWarpLayoutRules.GetAscendWorldPosition(1);
            Vector3 up2 = DungeonFloorWarpLayoutRules.GetAscendWorldPosition(2);
            Assert.AreNotEqual(up1, up2);
        }

        [Test]
        public void AscendAndDescendWarpPositions_AreOppositeCorners_OnSameFloor()
        {
            Vector3 up = DungeonFloorWarpLayoutRules.GetAscendWorldPosition(2);
            Vector3 down = DungeonFloorWarpLayoutRules.GetDescendWorldPosition(2);
            Assert.Greater(Vector2.Distance(up, down), 15f);
        }

        [Test]
        public void TryDescendViaStairs_AdvancesDownOneFloor()
        {
            var dungeonGo = new GameObject("dungeon");
            var dungeon = dungeonGo.AddComponent<DungeonSystem>();
            dungeon.Initialize();
            dungeon.SetFloor(3);

            bool descended = DungeonFloorAscendAuthority.TryDescendViaStairs(dungeon);
            Assert.IsTrue(descended);
            Assert.AreEqual(2, dungeon.CurrentFloor);

            Object.DestroyImmediate(dungeonGo);
        }
    }
}
