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
    /// <summary>V9 C01 (§22.4) — real attack path PlayerController.TryAttack: hit costs exactly 1, miss costs 0.</summary>
    public class AttackStaminaCostV9PlayModeTests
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
        public IEnumerator PlayerController_Hit_SpendsExactlyOneStamina()
        {
            GameObject player = CreatePlayer(new Vector3(0f, 0f, 0f), 100f);
            CreateEnemy(new Vector3(0.3f, 0f, 0f));
            PlayerStats stats = player.GetComponent<PlayerStats>();

            yield return WaitForPhysicsReady();
            float before = stats.CurrentStaminaRaw;
            InvokeTryAttack(player.GetComponent<PlayerController>());

            Assert.AreEqual(before - 1f, stats.CurrentStaminaRaw, 0.0001f);
        }

        [UnityTest]
        public IEnumerator PlayerController_Miss_SpendsNoStamina()
        {
            GameObject player = CreatePlayer(new Vector3(100f, 100f, 0f), 100f);
            CreateEnemy(new Vector3(-100f, -100f, 0f));
            PlayerStats stats = player.GetComponent<PlayerStats>();

            yield return WaitForPhysicsReady();
            float before = stats.CurrentStaminaRaw;
            InvokeTryAttack(player.GetComponent<PlayerController>());

            Assert.AreEqual(before, stats.CurrentStaminaRaw, 0.0001f);
        }

        private GameObject CreatePlayer(Vector3 position, float stamina)
        {
            GameObject player = new GameObject("V9_C01_Player");
            player.tag = "Player";
            player.transform.position = position;
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            player.AddComponent<PlayerController>();
            PlayerStats stats = player.AddComponent<PlayerStats>();
            stats.ResetTemporaryAttackMultiplier();
            SetField(stats, "attack", 10f);
            SetField(stats, "currentStamina", stamina);
            _created.Add(player);
            return player;
        }

        private void CreateEnemy(Vector3 position)
        {
            GameObject enemyGo = new GameObject("V9_C01_Enemy");
            enemyGo.transform.position = position;
            enemyGo.AddComponent<SimpleEnemy>();
            BoxCollider2D hitVolume = enemyGo.AddComponent<BoxCollider2D>();
            hitVolume.isTrigger = false;
            hitVolume.size = new Vector2(1f, 1f);
            _created.Add(enemyGo);
        }

        private static IEnumerator WaitForPhysicsReady()
        {
            yield return null;
            yield return new WaitForFixedUpdate();
            Physics2D.SyncTransforms();
        }

        private static void InvokeTryAttack(PlayerController controller)
        {
            Physics2D.SyncTransforms();
            MethodInfo method = typeof(PlayerController).GetMethod("TryAttack", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method);
            method.Invoke(controller, null);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, fieldName);
            field.SetValue(target, value);
        }

        private static void ResetPlayerStatsInstance()
        {
            PropertyInfo property = typeof(PlayerStats).GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
