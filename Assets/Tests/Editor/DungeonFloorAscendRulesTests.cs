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
        public void GetNextFloor_FromMaxFloor_StaysAtMaxFloor()
        {
            Assert.AreEqual(
                DungeonFloorAscendRules.MaxFloor,
                DungeonFloorAscendRules.GetNextFloor(DungeonFloorAscendRules.MaxFloor));
            Assert.AreEqual(11, DungeonFloorAscendRules.GetNextFloor(10), "Floor 10 is a mid point now, not the end.");
        }

        [Test]
        public void ShouldExitDungeonAfterClear_OnlyOnMaxFloor()
        {
            Assert.IsFalse(DungeonFloorAscendRules.ShouldExitDungeonAfterClear(9));
            Assert.IsFalse(DungeonFloorAscendRules.ShouldExitDungeonAfterClear(10));
            Assert.IsTrue(DungeonFloorAscendRules.ShouldExitDungeonAfterClear(DungeonFloorAscendRules.MaxFloor));
        }

        [Test]
        public void CanAscendViaStairs_NoClearRequired_Floors1Through9()
        {
            Assert.IsTrue(DungeonFloorAscendRules.CanAscendViaStairs(1));
            Assert.IsTrue(DungeonFloorAscendRules.CanAscendViaStairs(9));
            Assert.IsTrue(DungeonFloorAscendRules.CanAscendViaStairs(10));
            Assert.IsFalse(DungeonFloorAscendRules.CanAscendViaStairs(DungeonFloorAscendRules.MaxFloor));
            Assert.IsFalse(DungeonFloorAscendRules.CanExitViaStairsOnMaxFloor(10));
            Assert.IsTrue(DungeonFloorAscendRules.CanExitViaStairsOnMaxFloor(DungeonFloorAscendRules.MaxFloor));
        }

        [Test]
        public void TryCompleteFloorClear_UnlocksStairs_ExceptOnMaxFloor()
        {
            DungeonFloorAscendAuthority.ResetForNewRun();
            Assert.IsTrue(DungeonFloorAscendAuthority.TryCompleteFloorClear(9));
            Assert.IsTrue(DungeonFloorAscendAuthority.StairsUnlocked);

            DungeonFloorAscendAuthority.ResetForNewRun();
            Assert.IsTrue(DungeonFloorAscendAuthority.TryCompleteFloorClear(10));
            Assert.IsFalse(
                DungeonFloorAscendAuthority.TryCompleteFloorClear(DungeonFloorAscendRules.MaxFloor));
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
