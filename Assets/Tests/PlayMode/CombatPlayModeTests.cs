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
    public class CombatPlayModeTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();
        private bool _savedQueriesHitTriggers;

        [SetUp]
        public void SetUp()
        {
            _savedQueriesHitTriggers = Physics2D.queriesHitTriggers;
            Physics2D.queriesHitTriggers = true;
            ResetPlayerStatsInstance();
        }

        [TearDown]
        public void TearDown()
        {
            Physics2D.queriesHitTriggers = _savedQueriesHitTriggers;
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
        public IEnumerator PlayerCombat_TryAttack_ReducesEnemyHp()
        {
            GameObject player = CreatePlayerWithCombat(stamina: 100f);
            GameObject enemyGo = CreateEnemyInAttackOrigin(player, useEnemyLayer: false);
            SimpleEnemy enemy = enemyGo.GetComponent<SimpleEnemy>();
            float hpBefore = enemy.RemainingHp;

            yield return WaitForPhysicsReady();
            InvokeTryAttack(player.GetComponent<PlayerCombat>());

            Assert.That(enemy.RemainingHp, Is.LessThan(hpBefore));
            yield return null;
        }

        [UnityTest]
        public IEnumerator PlayerCombat_TryAttack_SpendsStamina()
        {
            GameObject player = CreatePlayerWithCombat(stamina: 100f);
            CreateEnemyInAttackOrigin(player, useEnemyLayer: false);
            PlayerStats stats = player.GetComponent<PlayerStats>();
            float stBefore = stats.CurrentStaminaRaw;

            yield return WaitForPhysicsReady();
            InvokeTryAttack(player.GetComponent<PlayerCombat>());

            Assert.That(stats.CurrentStaminaRaw, Is.LessThan(stBefore));
            yield return null;
        }

        [UnityTest]
        public IEnumerator PlayerCombat_NoStamina_DoesNotAttack()
        {
            GameObject player = CreatePlayerWithCombat(stamina: 0f);
            GameObject enemyGo = CreateEnemyInAttackOrigin(player, useEnemyLayer: false);
            SimpleEnemy enemy = enemyGo.GetComponent<SimpleEnemy>();
            float hpBefore = enemy.RemainingHp;

            yield return WaitForPhysicsReady();
            InvokeTryAttack(player.GetComponent<PlayerCombat>());

            Assert.AreEqual(0f, player.GetComponent<PlayerStats>().CurrentStaminaRaw, 0.001f);
            Assert.AreEqual(hpBefore, enemy.RemainingHp, 0.001f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator PlayerCombat_OverlapCircle_HitsEnemy()
        {
            int layer = LayerMask.NameToLayer("Default");
            GameObject player = CreatePlayerWithCombat(stamina: 100f, enemyLayerMask: 1 << layer);
            GameObject enemyGo = CreateEnemyInAttackOrigin(player, useEnemyLayer: true, layer: layer);
            PlayerCombat combat = player.GetComponent<PlayerCombat>();
            PlayerController controller = player.GetComponent<PlayerController>();

            yield return WaitForPhysicsReady();

            Vector2 origin = (Vector2)player.transform.position + controller.FacingDir * 0.5f;
            float range = GetSerializedFloat(combat, "attackRange", 0.8f);
            LayerMask mask = GetSerializedLayerMask(combat, "enemyLayer");
            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, range, mask);

            bool foundHittable = false;
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] != null && hits[i].TryGetComponent(out IHittable _))
                {
                    foundHittable = true;
                    break;
                }
            }

            Assert.IsTrue(foundHittable, "OverlapCircleAll should detect an IHittable enemy collider on the configured layer.");
            yield return null;
        }

        private GameObject CreatePlayerWithCombat(float stamina, LayerMask? enemyLayerMask = null)
        {
            GameObject player = new GameObject("PlayMode_PlayerCombat");
            player.tag = "Player";
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            player.AddComponent<PlayerController>();
            PlayerStats stats = player.AddComponent<PlayerStats>();
            stats.ResetTemporaryAttackMultiplier();
            SetField(stats, "attack", 10f);
            SetField(stats, "currentStamina", stamina);
            PlayerCombat combat = player.AddComponent<PlayerCombat>();
            SetField(combat, "attackCooldown", 0f);
            SetField(combat, "attackRange", 2f);
            if (enemyLayerMask.HasValue)
            {
                SetField(combat, "enemyLayer", enemyLayerMask.Value);
            }
            else
            {
                SetField(combat, "enemyLayer", default(LayerMask));
            }

            Track(player);
            return player;
        }

        private GameObject CreateEnemyInAttackOrigin(GameObject player, bool useEnemyLayer, int layer = 0)
        {
            PlayerController controller = player.GetComponent<PlayerController>();
            Vector2 facing = controller != null ? controller.FacingDir : Vector2.down;
            Vector2 origin = (Vector2)player.transform.position + facing * 0.5f;
            GameObject enemyGo = new GameObject("PlayMode_Enemy");
            if (useEnemyLayer)
            {
                enemyGo.layer = layer;
            }

            enemyGo.transform.position = origin;
            enemyGo.AddComponent<SimpleEnemy>();
            BoxCollider2D hitVolume = enemyGo.AddComponent<BoxCollider2D>();
            hitVolume.isTrigger = false;
            hitVolume.size = new Vector2(1.5f, 1.5f);
            Track(enemyGo);
            return enemyGo;
        }

        private static IEnumerator WaitForPhysicsReady()
        {
            yield return null;
            yield return new WaitForFixedUpdate();
            Physics2D.SyncTransforms();
        }

        private static void InvokeTryAttack(PlayerCombat combat)
        {
            Physics2D.SyncTransforms();
            MethodInfo method = typeof(PlayerCombat).GetMethod(
                "TryAttack",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method);
            method.Invoke(combat, null);
        }

        private void Track(GameObject go)
        {
            _created.Add(go);
        }

        private static float GetSerializedFloat(PlayerCombat combat, string fieldName, float fallback)
        {
            FieldInfo field = typeof(PlayerCombat).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            return field != null && field.GetValue(combat) is float value ? value : fallback;
        }

        private static LayerMask GetSerializedLayerMask(PlayerCombat combat, string fieldName)
        {
            FieldInfo field = typeof(PlayerCombat).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            return field != null && field.GetValue(combat) is LayerMask mask ? mask : default;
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
