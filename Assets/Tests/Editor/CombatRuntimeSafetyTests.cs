using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// <see cref="PlayerCombat"/> stamina gating + null-safe paths (EditMode).
    /// </summary>
    public class CombatRuntimeSafetyTests
    {
        private bool _savedQueriesHitTriggers;

        [SetUp]
        public void SetUp()
        {
            _savedQueriesHitTriggers = Physics2D.queriesHitTriggers;
            Physics2D.queriesHitTriggers = true;
        }

        [TearDown]
        public void TearDown()
        {
            Physics2D.queriesHitTriggers = _savedQueriesHitTriggers;
            ResetStaticSingletonProperty(typeof(PlayerStats), "Instance");
        }

        [Test]
        public void PlayerCombat_TryAttack_WithZeroStamina_DoesNotSpendOrHit()
        {
            GameObject player = CreatePlayerWithCombat(stamina: 0f);
            GameObject enemyGo = CreateEnemyInPlayerAttackOrigin(player);
            SimpleEnemy enemy = enemyGo.GetComponent<SimpleEnemy>();
            float hpBefore = enemy.RemainingHp;

            InvokeTryAttack(player.GetComponent<PlayerCombat>());

            Assert.AreEqual(0f, player.GetComponent<PlayerStats>().CurrentStaminaRaw, 0.001f);
            Assert.AreEqual(hpBefore, enemy.RemainingHp, 0.001f);

            Object.DestroyImmediate(enemyGo);
            Object.DestroyImmediate(player);
        }

        // Physics2D.OverlapCircle does not function in EditMode.
        // Verify manually in PlayMode or move to PlayMode test suite.
        [Test]
        [Ignore("Physics2D.OverlapCircle does not function in EditMode. Verify manually in PlayMode or move to PlayMode test suite.")]
        public void PlayerCombat_TryAttack_WithStamina_ReducesEnemyHpAndSpendsStamina()
        {
            GameObject player = CreatePlayerWithCombat(stamina: 100f);
            GameObject enemyGo = CreateEnemyInPlayerAttackOrigin(player);
            SimpleEnemy enemy = enemyGo.GetComponent<SimpleEnemy>();
            float hpBefore = enemy.RemainingHp;
            float stBefore = player.GetComponent<PlayerStats>().CurrentStaminaRaw;

            InvokeTryAttack(player.GetComponent<PlayerCombat>());

            Assert.That(enemy.RemainingHp, Is.LessThan(hpBefore));
            Assert.That(player.GetComponent<PlayerStats>().CurrentStaminaRaw, Is.LessThan(stBefore));

            Object.DestroyImmediate(enemyGo);
            Object.DestroyImmediate(player);
        }

        // Physics2D.OverlapCircle does not function in EditMode.
        // Verify manually in PlayMode or move to PlayMode test suite.
        [Test]
        [Ignore("Physics2D.OverlapCircle does not function in EditMode. Verify manually in PlayMode or move to PlayMode test suite.")]
        public void PlayerCombat_TryAttack_WithoutPlayerStats_DoesNotThrow_AndCanStillDamageEnemy()
        {
            GameObject player = new GameObject("PlayerNoStats");
            player.tag = "Player";
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            player.AddComponent<PlayerController>();
            PlayerCombat combat = player.AddComponent<PlayerCombat>();
            ConfigurePlayerCombatForEditModeTest(combat);
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(player);

            GameObject enemyGo = CreateEnemyInPlayerAttackOrigin(player);
            SimpleEnemy enemy = enemyGo.GetComponent<SimpleEnemy>();
            float hpBefore = enemy.RemainingHp;

            Assert.DoesNotThrow(() => InvokeTryAttack(player.GetComponent<PlayerCombat>()));
            Assert.That(enemy.RemainingHp, Is.LessThan(hpBefore));

            Object.DestroyImmediate(enemyGo);
            Object.DestroyImmediate(player);
        }

        private static GameObject CreatePlayerWithCombat(float stamina)
        {
            GameObject player = new GameObject("PlayerCombatTest");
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
            ConfigurePlayerCombatForEditModeTest(combat);
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(player);
            return player;
        }

        /// <summary>
        /// Places the enemy at <see cref="PlayerCombat"/> overlap origin (matches default <see cref="PlayerController.FacingDir"/> until Update runs).
        /// </summary>
        private static GameObject CreateEnemyInPlayerAttackOrigin(GameObject player)
        {
            PlayerController controller = player.GetComponent<PlayerController>();
            Vector2 facing = controller != null ? controller.FacingDir : Vector2.down;
            Vector2 origin = (Vector2)player.transform.position + facing * 0.5f;
            GameObject enemyGo = new GameObject("NearEnemy");
            enemyGo.transform.position = origin;
            SimpleEnemy spawned = enemyGo.AddComponent<SimpleEnemy>();
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(enemyGo);
            CombatEditModeTestUtil.EnsureSimpleEnemyHpForEditModeTest(spawned);
            // EditMode: SimpleEnemy's CircleCollider2D is a trigger; OverlapCircleAll ignores triggers when
            // Physics2D.queriesHitTriggers is false. A non-trigger box guarantees TryAttack's overlap path runs.
            BoxCollider2D hitVolume = enemyGo.AddComponent<BoxCollider2D>();
            hitVolume.isTrigger = false;
            hitVolume.size = new Vector2(2.5f, 2.5f);
            return enemyGo;
        }

        private static void ConfigurePlayerCombatForEditModeTest(PlayerCombat pc)
        {
            if (pc == null)
            {
                return;
            }

            // EditMode: widen overlap + force "all layers" mask so TryAttack reliably finds the test enemy.
            SetField(pc, "attackRange", 8f);
            SetField(pc, "enemyLayer", default(LayerMask));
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

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field);
            field.SetValue(target, value);
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
