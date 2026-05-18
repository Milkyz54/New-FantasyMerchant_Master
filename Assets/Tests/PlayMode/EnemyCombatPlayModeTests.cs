using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    public class EnemyCombatPlayModeTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            ResetPlayerStatsInstance();
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null)
                {
                    Object.Destroy(_created[i]);
                }
            }

            _created.Clear();
            ResetPlayerStatsInstance();
        }

        [UnityTest]
        public IEnumerator SimpleEnemy_Attack_ReducesPlayerHp()
        {
            GameObject player = CreatePlayer(stamina: 100f, hp: 50f);
            PlayerStats stats = player.GetComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(stats);
            GameObject enemyGo = CreateEnemyNearPlayer(player, proximity: 0.35f);
            SimpleEnemy enemy = enemyGo.GetComponent<SimpleEnemy>();
            int hpBefore = stats.CurrentHp;

            yield return null;
            Physics2D.SyncTransforms();
            SetField(enemy, "_lastAttackTime", -100f);
            SetField(enemy, "attackCooldown", 0.05f);

            MethodInfo applyAttack = typeof(SimpleEnemy).GetMethod(
                "ApplyAttack",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(applyAttack);
            applyAttack.Invoke(enemy, new object[] { stats });

            Assert.That(stats.CurrentHp, Is.LessThan(hpBefore));
            yield return null;
        }

        [UnityTest]
        public IEnumerator SimpleEnemy_LethalHit_DestroysEnemy()
        {
            GameObject enemyGo = new GameObject("PlayMode_LethalEnemy");
            SimpleEnemy enemy = enemyGo.AddComponent<SimpleEnemy>();
            Track(enemyGo);

            yield return null;

            float hp = enemy.RemainingHp;
            Assert.Greater(hp, 0f);
            enemy.TakeHit(hp + 1f);

            yield return null;
            Assert.IsTrue(enemyGo == null || !enemyGo, "Lethal hit should destroy the enemy GameObject in Play Mode.");
            yield return null;
        }

        [UnityTest]
        public IEnumerator SimpleEnemy_Defeat_FiresEventOnce()
        {
            int defeatCount = 0;
            void Handler(SimpleEnemy _) => defeatCount++;

            SimpleEnemy.OnAnyDefeated += Handler;
            try
            {
                GameObject enemyGo = new GameObject("PlayMode_DefeatEnemy");
                SimpleEnemy enemy = enemyGo.AddComponent<SimpleEnemy>();
                Track(enemyGo);

                yield return null;

                float hp = enemy.RemainingHp;
                enemy.TakeHit(hp - 1f);
                Assert.AreEqual(0, defeatCount);
                enemy.TakeHit(5f);
                Assert.AreEqual(1, defeatCount);
            }
            finally
            {
                SimpleEnemy.OnAnyDefeated -= Handler;
            }

            yield return null;
        }

        private GameObject CreatePlayer(float stamina, float hp)
        {
            GameObject player = new GameObject("PlayMode_Player");
            player.tag = "Player";
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            player.AddComponent<PlayerController>();
            CircleCollider2D body = player.AddComponent<CircleCollider2D>();
            body.isTrigger = false;
            body.radius = 0.4f;
            PlayerStats stats = player.AddComponent<PlayerStats>();
            SetField(stats, "maxHp", hp);
            SetField(stats, "currentHp", hp);
            SetField(stats, "currentStamina", stamina);
            Track(player);
            return player;
        }

        private GameObject CreateEnemyNearPlayer(GameObject player, float proximity)
        {
            GameObject enemyGo = new GameObject("PlayMode_AttackerEnemy");
            enemyGo.transform.position = player.transform.position + Vector3.right * proximity;
            enemyGo.AddComponent<SimpleEnemy>();
            Track(enemyGo);
            return enemyGo;
        }

        private void Track(GameObject go)
        {
            _created.Add(go);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field);
            field.SetValue(target, value);
        }

        private static void ResetPlayerStatsInstance()
        {
            PropertyInfo property = typeof(PlayerStats).GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
