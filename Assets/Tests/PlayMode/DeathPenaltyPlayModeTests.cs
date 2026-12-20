using FantasyMerchant.Core;
using FantasyMerchant.House;
using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    public class DeathPenaltyPlayModeTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            DeathPenaltyHandler.BlockSceneLoadForTests = true;
            FantasyMerchant.Equipment.EquipmentDefenseDamageBridge.IgnoreWornGearForTests = true;
            PlayerPositionRestoreBridge.SuppressRestoreForTests = true;
            FantasyMerchant.World.WorldMovementBlockingScenePolicyRules.SuppressForTests = true;
            DeathPenaltyHandler.ResetFlowForTests();
            ResetPlayerStatsInstance();
            ResetLedgerInstance();
        }

        [TearDown]
        public void TearDown()
        {
            DeathPenaltyHandler.ResetFlowForTests();
            DeathPenaltyHandler.BlockSceneLoadForTests = false;
            FantasyMerchant.Equipment.EquipmentDefenseDamageBridge.IgnoreWornGearForTests = false;
            PlayerPositionRestoreBridge.SuppressRestoreForTests = false;
            FantasyMerchant.World.WorldMovementBlockingScenePolicyRules.SuppressForTests = false;
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null)
                {
                    Object.Destroy(_created[i]);
                }
            }

            _created.Clear();
            ResetPlayerStatsInstance();
            ResetLedgerInstance();
        }

        [UnityTest]
        public IEnumerator HpZero_OpensDeathPanel_AndFreezesInput()
        {
            PlayerStats player = CreatePlayer(hp: 100f, maxHp: 100f);
            DeathPenaltyHandlerTestAccess.EnsureRuntimeForTests();
            yield return null;

            player.TakeDamage(100);

            yield return null;
            Assert.IsTrue(DeathPenaltyHandler.IsDeathFlowActive);
            Assert.IsTrue(DeathPenaltyPanel.Ensure().gameObject.activeInHierarchy);
            PlayerController controller = player.GetComponent<PlayerController>();
            Assert.IsFalse(controller.CanMove);
            yield return null;
        }

        /// <summary>
        /// "Return Home" is a left click, and a left click is also a swing. The hero lay dead beside a
        /// slime, the click hit it, and the bar went home one point short: 76 became 75.
        /// </summary>
        [UnityTest]
        public IEnumerator ClickingWhileDead_DoesNotSwing_AndHeCanSwingAgainAtHome()
        {
            PlayerStats player = CreatePlayer(hp: 20f, maxHp: 100f);
            PlayerController controller = player.GetComponent<PlayerController>();
            DeathTestTarget slime = CreateTarget(new Vector3(0.5f, 0f, 0f));
            DeathPenaltyHandlerTestAccess.EnsureRuntimeForTests();
            yield return new WaitForFixedUpdate();

            float alive = player.CurrentStamina;
            Click(controller);
            Assert.AreEqual(1, slime.Hits, "The test itself is wrong: a living hero must reach the slime.");
            Assert.AreEqual(alive - 1f, player.CurrentStamina, 0.001f);

            player.TakeDamage(20);
            yield return null;
            float atDeath = player.CurrentStamina;
            Click(controller);
            Assert.AreEqual(1, slime.Hits, "A dead hero hit the slime.");
            Assert.AreEqual(atDeath, player.CurrentStamina, 0.001f, "Clicking Return Home cost stamina.");

            ClickDeathPanelConfirm();
            yield return null;
            Assert.IsTrue(controller.isActiveAndEnabled && controller.CanMove, "The hero woke up unable to move.");
            Assert.AreEqual(atDeath, player.CurrentStamina, 0.001f);
        }

        [UnityTest]
        public IEnumerator Confirm_AppliesPenalty_RestoresHp_AndWarpsHome()
        {
            PlayerStats player = CreatePlayer(hp: 50f, maxHp: 100f);
            LedgerSystem ledger = CreateLedger(gold: 200);
            GameObject spawn = CreateHouseSpawn(new Vector3(12f, 3f, 0f));
            DeathPenaltyHandlerTestAccess.EnsureRuntimeForTests();
            yield return null;

            player.TakeDamage(50);
            yield return null;

            int goldBefore = ledger.Gold;
            ClickDeathPanelConfirm();
            yield return null;

            Assert.IsFalse(DeathPenaltyHandler.IsDeathFlowActive);
            Assert.Less(ledger.Gold, goldBefore);
            Assert.Greater(player.CurrentHp, 0);
            // Owner decision 2026-11-29: death sends the player to bed inside the house, not to the
            // house exterior on Main. This expectation was updated with that change, not to fit code.
            HouseInteriorManager interior = HouseInteriorManager.Instance;
            Assert.IsNotNull(interior, "The house interior must exist for the player to wake in it.");
            Assert.IsTrue(interior.IsInsideHouse, "Death respawn must place the player inside the house.");
            Assert.IsTrue(
                DeathRespawnHouseBedBridge.TryResolveBedWorldPosition(interior, out Vector3 bedPosition),
                "The interior must expose a bed, or its own spawn point, to wake on.");
            Assert.Less(
                Vector2.Distance(player.transform.position, bedPosition),
                0.25f,
                "The player must wake up on the bed.");
            Assert.Greater(
                Vector2.Distance(player.transform.position, spawn.transform.position),
                0.25f,
                "...and no longer standing at the house exterior on Main.");
            yield return null;
        }

        /// <summary>
        /// The old scene lives on to the end of the frame that loads Main, with the healed hero still lying
        /// among the monsters. Their last hit cost a point of armor, and a hard one opened a second death.
        /// Loading Main from here would take the other tests down with it, so the mark is set by hand.
        /// </summary>
        [UnityTest]
        public IEnumerator TheBodyLeftBehind_TakesNoMoreHits_AndTheNextHeroDoes()
        {
            PlayerStats body = CreatePlayer(hp: 35f, maxHp: 100f);
            DeathPenaltyHandlerTestAccess.EnsureRuntimeForTests();
            yield return null;
            typeof(DeathPenaltyHandler).GetField("bodyLeftBehind", BindingFlags.Static | BindingFlags.NonPublic)
                .SetValue(null, body);

            body.TakeDamage(60);
            Assert.AreEqual(35, body.CurrentHp);
            Assert.IsFalse(DeathPenaltyHandler.IsDeathFlowActive, "The hero died a second time on the way home.");

            PlayerStats atHome = CreatePlayer(hp: 35f, maxHp: 100f);
            atHome.TakeDamage(5);
            Assert.AreEqual(30, atHome.CurrentHp, "The hero came home and nothing can hurt him.");
        }

        [UnityTest]
        public IEnumerator HpZeroWhileActive_DoesNotReopenDuplicateFlow()
        {
            PlayerStats player = CreatePlayer(hp: 20f, maxHp: 100f);
            DeathPenaltyHandlerTestAccess.EnsureRuntimeForTests();
            yield return null;

            player.TakeDamage(20);
            yield return null;
            Assert.IsTrue(DeathPenaltyHandler.IsDeathFlowActive);

            player.TakeDamage(5);
            yield return null;
            Assert.IsTrue(DeathPenaltyHandler.IsDeathFlowActive);
            ClickDeathPanelConfirm();
            yield return null;
            Assert.IsFalse(DeathPenaltyHandler.IsDeathFlowActive);
        }

        [Test]
        public void CalculatePenalty_UsesPercentAndCap()
        {
            Assert.AreEqual(50, DeathPenaltyHandler.CalculatePenaltyAmount(2000, 0.05f, 50));
            Assert.AreEqual(10, DeathPenaltyHandler.CalculatePenaltyAmount(200, 0.05f, 50));
            Assert.AreEqual(0, DeathPenaltyHandler.CalculatePenaltyAmount(0, 0.05f, 50));
        }

        private PlayerStats CreatePlayer(float hp, float maxHp)
        {
            GameObject playerGo = new GameObject("DeathTest_Player");
            playerGo.tag = "Player";
            playerGo.AddComponent<Rigidbody2D>();
            PlayerController controller = playerGo.AddComponent<PlayerController>();
            PlayerStats stats = playerGo.AddComponent<PlayerStats>();
            SetField(stats, "maxHp", maxHp);
            SetField(stats, "currentHp", hp);
            PlayerStats.SetRuntimeInstance(stats);
            Track(playerGo);
            return stats;
        }

        private DeathTestTarget CreateTarget(Vector3 position)
        {
            GameObject target = new GameObject("DeathTest_Slime");
            target.transform.position = position;
            target.AddComponent<BoxCollider2D>().isTrigger = true;
            Track(target);
            return target.AddComponent<DeathTestTarget>();
        }

        /// <summary>The mouse cannot be pressed from a test. Unity reads it in Update, which it only runs
        /// on an enabled component, so that is the condition here too.</summary>
        private static void Click(PlayerController controller)
        {
            if (controller.isActiveAndEnabled)
            {
                typeof(PlayerController)
                    .GetMethod("TryAttack", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(controller, null);
            }
        }

        private LedgerSystem CreateLedger(int gold)
        {
            GameObject ledgerGo = new GameObject("DeathTest_Ledger");
            LedgerSystem ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.SetStartingGold(gold);
            ledger.Initialize();
            Track(ledgerGo);
            return ledger;
        }

        private GameObject CreateHouseSpawn(Vector3 position)
        {
            GameObject spawnGo = new GameObject("House");
            spawnGo.transform.position = position;
            Track(spawnGo);
            return spawnGo;
        }

        private static void ClickDeathPanelConfirm()
        {
            DeathPenaltyPanel panel = DeathPenaltyPanel.Ensure();
            Button button = panel.GetComponentInChildren<Button>(true);
            Assert.IsNotNull(button);
            button.onClick.Invoke();
        }

        private void Track(GameObject go)
        {
            _created.Add(go);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private static void ResetPlayerStatsInstance()
        {
            PropertyInfo property = typeof(PlayerStats).GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }

        private static void ResetLedgerInstance()
        {
            PropertyInfo property = typeof(LedgerSystem).GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }

    internal sealed class DeathTestTarget : MonoBehaviour, FantasyMerchant.Combat.Dungeon.IHittable
    {
        public int Hits { get; private set; }

        public void TakeHit(float damage)
        {
            Hits++;
        }
    }

    internal static class DeathPenaltyHandlerTestAccess
    {
        public static void EnsureRuntimeForTests()
        {
            if (DeathPenaltyHandler.Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(DeathPenaltyHandler));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<DeathPenaltyHandler>();
        }
    }
}
