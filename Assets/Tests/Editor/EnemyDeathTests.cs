using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Defeat events + <see cref="MonsterSpawner"/> cleanup between respawns.
    /// </summary>
    public class EnemyDeathTests
    {
        [Test]
        public void SimpleEnemy_DefeatFiresStaticEventOnce_OnLethalHitSequence()
        {
            int defeatCount = 0;
            void Handler(SimpleEnemy _)
            {
                defeatCount++;
            }

            SimpleEnemy.OnAnyDefeated += Handler;
            try
            {
                GameObject go = new GameObject("DeathTestEnemy");
                SimpleEnemy enemy = go.AddComponent<SimpleEnemy>();
                CombatEditModeTestUtil.EnsureInActiveLoadedScene(go);
                CombatEditModeTestUtil.EnsureSimpleEnemyHpForEditModeTest(enemy);

                float hp = enemy.RemainingHp;
                Assert.Greater(hp, 0f, "Enemy should spawn with positive HP.");
                enemy.TakeHit(hp - 1f);
                Assert.AreEqual(0, defeatCount);
                enemy.TakeHit(5f);
                Assert.AreEqual(1, defeatCount);

                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }
            finally
            {
                SimpleEnemy.OnAnyDefeated -= Handler;
            }
        }

        [Test]
        public void MonsterSpawner_SpawnAllTwice_ReplacesActiveMonsters()
        {
            GameObject host = new GameObject("SpawnerHost");
            MonsterSpawner spawner = host.AddComponent<MonsterSpawner>();
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(host);
            spawner.SetFallbackSpawnCount(2);

            spawner.SpawnAll();
            Assert.AreEqual(2, spawner.ActiveMonsterCount);

            spawner.SpawnAll();
            Assert.AreEqual(2, spawner.ActiveMonsterCount);

            Object.DestroyImmediate(host);
        }
    }
}
