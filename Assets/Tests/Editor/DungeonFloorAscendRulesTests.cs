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
        public void ShouldExitDungeonAfterClear_Floor9_False_Floor10_True()
        {
            Assert.IsFalse(DungeonFloorAscendRules.ShouldExitDungeonAfterClear(9));
            Assert.IsTrue(DungeonFloorAscendRules.ShouldExitDungeonAfterClear(10));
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
        public void TryCompleteFloorClear_Floor9_UnlocksStairs_Floor10_DoesNot()
        {
            DungeonFloorAscendAuthority.ResetForNewRun();
            Assert.IsTrue(DungeonFloorAscendAuthority.TryCompleteFloorClear(9));
            Assert.IsTrue(DungeonFloorAscendAuthority.StairsUnlocked);

            DungeonFloorAscendAuthority.ResetForNewRun();
            Assert.IsFalse(DungeonFloorAscendAuthority.TryCompleteFloorClear(10));
            Assert.IsFalse(DungeonFloorAscendAuthority.StairsUnlocked);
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
