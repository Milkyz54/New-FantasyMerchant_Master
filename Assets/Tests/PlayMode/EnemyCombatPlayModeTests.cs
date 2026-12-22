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
        public IEnumerator SwapHero_Warrior_Paladin_Dragon_BurnAndHealOnce()
        {
            var player = CreatePlayer(stamina: 100f, hp: 100f);
            var stats = player.GetComponent<PlayerStats>();
            var roster = FantasyMerchant.Hero.HeroUnlockStateSystem.Instance;
            if (roster == null) roster = player.AddComponent<FantasyMerchant.Hero.HeroUnlockStateSystem>();
            var saved = roster.CaptureUnlockedHeroIds();
            var active = roster.ActiveHeroId;
            try
            {
                string[] heroes = { "HR001", "HR004", "HR006" };
                roster.ApplyUnlockedHeroIds(heroes, "HR001");
                Assert.AreEqual(90, FantasyMerchant.Hero.HeroStatsAndRingsRules.ScaleDamageTaken(100));
                stats.ApplyRuntimeVitals(40, 100, 100, 100);
                var go = new GameObject("BurnTarget");
                Track(go);
                go.transform.position = Vector3.right * 30f;
                var enemy = go.AddComponent<SimpleEnemy>();
                enemy.ApplyHpMultiplier(20f);
                roster.ApplyUnlockedHeroIds(heroes, "HR004");
                for (int i = 0; i < 2; i++)
                {
                    var heal = new HeroSwing(1);
                    heal.Hit(enemy);
                    heal.Recover(stats);
                }
                Assert.AreEqual(45, stats.CurrentHp);
                roster.ApplyUnlockedHeroIds(heroes, "HR006");
                float before = enemy.RemainingHp;
                var swing = new HeroSwing(20);
                swing.Hit(enemy);
                swing.Hit(enemy);
                swing.Recover(stats);
                Assert.AreEqual(46, stats.CurrentHp);
                Assert.AreEqual(before - 20, enemy.RemainingHp);
                yield return new WaitForSeconds(2.2f);
                Assert.AreEqual(before - 24, enemy.RemainingHp);
            }
            finally
            {
                roster.ApplyUnlockedHeroIds(saved, active);
                // Release the Dragon Knight's 90 bonus HP on this object, before the persistent
                // bridge sees the next fixture's hero and subtracts it from that hero instead.
                Object.FindFirstObjectByType<FantasyMerchant.Hero.HeroStatsAndRingsBridge>()?.Apply(stats);
            }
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
            SetField(enemy, "inRangeSince", -1f);
            applyAttack.Invoke(enemy, new object[] { stats });
            Assert.AreEqual(hpBefore, stats.CurrentHp);
            yield return new WaitForSeconds(SimpleEnemy.ContactDelay(5) + .1f);
            applyAttack.Invoke(enemy, new object[] { stats });
            int after = stats.CurrentHp;
            stats.TakeMonsterHit(10);
            Assert.AreEqual(after, stats.CurrentHp, "a second contact cannot stack immediately");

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
