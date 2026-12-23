using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorAscendRulesTests
    {
        [Test]
        public void GetNextFloor_FromFloor1_Returns2()
        {
            Assert.AreEqual(2, DungeonFloorAscendRules.GetNextFloor(1));
        }

        [Test]
        public void GetNextFloor_FromFloor10_Stays10()
        {
            Assert.AreEqual(10, DungeonFloorAscendRules.GetNextFloor(10));
        }

        [Test]
        public void CanAscendViaStairs_NoClearRequired_Floors1Through9()
        {
            Assert.IsTrue(DungeonFloorAscendRules.CanAscendViaStairs(1));
            Assert.IsTrue(DungeonFloorAscendRules.CanAscendViaStairs(9));
            Assert.IsFalse(DungeonFloorAscendRules.CanAscendViaStairs(10));
            Assert.IsTrue(DungeonFloorAscendRules.CanExitViaStairsOnMaxFloor(10));
        }

        [Test]
        public void ClearingAFloor_OpensTheWayOn_OnTheLastFloorToo([Values(1, 9, 10)] int floor)
        {
            DungeonFloorAscendAuthority.ResetForNewRun();
            DungeonFloorAscendAuthority.CompleteFloorClear(floor);
            Assert.IsTrue(DungeonFloorAscendAuthority.StairsUnlocked);
            DungeonFloorAscendAuthority.ResetForNewRun();
        }

        [Test]
        public void TryAscendViaStairs_AdvancesFloorAndRespawns()
        {
            var dungeonGo = new UnityEngine.GameObject("dungeon");
            var dungeon = dungeonGo.AddComponent<DungeonSystem>();
            dungeon.Initialize();
            DungeonFloorAscendAuthority.ResetForNewRun();
            dungeon.SetFloor(1);

            bool ascended = DungeonFloorAscendAuthority.TryAscendViaStairs(dungeon);
            Assert.IsTrue(ascended);
            Assert.AreEqual(2, dungeon.CurrentFloor);
            Assert.IsFalse(DungeonFloorAscendAuthority.StairsUnlocked);

            UnityEngine.Object.DestroyImmediate(dungeonGo);
        }
    }
}
