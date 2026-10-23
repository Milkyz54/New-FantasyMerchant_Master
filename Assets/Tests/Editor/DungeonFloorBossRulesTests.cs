using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §3b — a floor is finished by beating its boss, not by walking to the stairs. Clearing the mobs
    /// only opens the boss door; the boss then spawns and the stairs stay shut until it falls.
    /// </summary>
    public class DungeonFloorBossRulesTests
    {
        [Test]
        public void ShouldSpawnBoss_OnlyWhenTheFloorIsEmpty()
        {
            Assert.IsFalse(
                DungeonFloorBossRules.ShouldSpawnBoss(5, alreadySpawned: false, defeated: false),
                "Monsters still alive — the boss waits.");
            Assert.IsTrue(DungeonFloorBossRules.ShouldSpawnBoss(0, alreadySpawned: false, defeated: false));
        }

        [Test]
        public void ShouldSpawnBoss_NeverTwiceOnTheSameFloor()
        {
            Assert.IsFalse(
                DungeonFloorBossRules.ShouldSpawnBoss(0, alreadySpawned: true, defeated: false),
                "Re-entering a cleared floor must not stack bosses.");
            Assert.IsFalse(DungeonFloorBossRules.ShouldSpawnBoss(0, alreadySpawned: false, defeated: true));
        }

        [Test]
        public void CanUseStairs_RequiresTheBossToBeDown()
        {
            Assert.IsFalse(DungeonFloorBossRules.CanUseStairs(bossDefeated: false));
            Assert.IsTrue(DungeonFloorBossRules.CanUseStairs(bossDefeated: true));
        }

        [Test]
        public void ResolveBossMonsterTypeId_IsDistinctPerFloor()
        {
            Assert.AreEqual("BOSS_F1", DungeonFloorBossRules.ResolveBossMonsterTypeId(1));
            Assert.AreEqual("BOSS_F20", DungeonFloorBossRules.ResolveBossMonsterTypeId(20));
            Assert.AreNotEqual(
                DungeonFloorBossRules.ResolveBossMonsterTypeId(11),
                DungeonFloorBossRules.ResolveBossMonsterTypeId(12),
                "Each boss needs its own id so the drop table can give it unique loot.");
        }

        [Test]
        public void ResolveBossMonsterTypeId_ClampsOutOfRangeFloors()
        {
            Assert.AreEqual("BOSS_F1", DungeonFloorBossRules.ResolveBossMonsterTypeId(0));
            Assert.AreEqual(
                "BOSS_F" + DungeonFloorAscendRules.MaxFloor,
                DungeonFloorBossRules.ResolveBossMonsterTypeId(999));
        }

        [Test]
        public void IsBossMonsterTypeId_TellsBossesFromOrdinaryMonsters()
        {
            Assert.IsTrue(DungeonFloorBossRules.IsBossMonsterTypeId("BOSS_F7"));
            Assert.IsFalse(DungeonFloorBossRules.IsBossMonsterTypeId("MS007"));
            Assert.IsFalse(DungeonFloorBossRules.IsBossMonsterTypeId(""));
            Assert.IsFalse(DungeonFloorBossRules.IsBossMonsterTypeId(null));
        }

        [Test]
        public void BossIsStrongerThanAnOrdinaryMonster()
        {
            Assert.Greater(DungeonFloorBossRules.HpMultiplier, 1f);
            Assert.Greater(DungeonFloorBossRules.AttackMultiplier, 1f);
            Assert.Greater(
                DungeonFloorBossRules.HpMultiplier,
                DungeonFloorBossRules.AttackMultiplier,
                "A boss should take a while to bring down without deleting the player in two hits.");
        }
    }
}
