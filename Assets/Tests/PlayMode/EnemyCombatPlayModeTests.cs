using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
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

        /// <summary>Leaves the scene the fights ended in; its own hero would take the place of the one the next test brings.</summary>
        [UnityTearDown]
        public IEnumerator LeaveTheScene()
        {
            FantasyMerchant.UI.BossVictoryPanel.Hide();     // it lies over everything until somebody presses Continue, over the next test as well
            var last = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (!last.path.StartsWith("Assets/Scenes/")) yield break;
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(UnityEngine.SceneManagement.SceneManager.CreateScene("AfterTheFights"));
            yield return UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(last);
            // The bridge gives the next hero it meets what the last one had more; let it do so with nobody.
            var nobody = new GameObject("__Nobody");
            Object.FindFirstObjectByType<FantasyMerchant.Hero.HeroStatsAndRingsBridge>()?.Apply(nobody.AddComponent<PlayerStats>());
            Object.DestroyImmediate(nobody);
            ResetPlayerStatsInstance();
            FantasyMerchant.Player.PlayerVitalsScenePersistBridge.ClearSnapshotForTests();      // nor is the next hero the one who walked out of the dungeon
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
            player.transform.position = new Vector3(400f, 400f, 0f);        // away from the hero of a scene an earlier test left open, who would draw the blow
            PlayerStats stats = player.GetComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(stats);
            GameObject enemyGo = CreateEnemyNearPlayer(player, proximity: 0.35f);
            SimpleEnemy enemy = enemyGo.GetComponent<SimpleEnemy>();
            // The blows below are given by hand, whatever a long frame lets the enemy do by itself.
            enemy.enabled = false;
            foreach (Collider2D reach in enemyGo.GetComponentsInChildren<Collider2D>()) reach.enabled = false;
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

        /// <summary>Re-check of 2026-12-26: on floors 1, 5, 6, 7 and 8 a monster stood within reach of whoever came in, on floor 8 on the same spot.</summary>
        [UnityTest]
        public IEnumerator DungeonScene_NobodyStandsWhereTheHeroComesIn_OnAnyFloor()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Dungeon");
            yield return null;
            yield return null;
            DungeonSystem dungeon = DungeonSystem.Instance;
            Assert.IsNotNull(dungeon, "Dungeon system was not initialized");
            float oldSpeed = Time.timeScale;
            try
            {
                Time.timeScale = 0f;      // where they are put, not where they have run to since
                for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
                {
                    dungeon.SetFloor(floor);
                    dungeon.RefreshSpawnForCurrentFloor();
                    yield return null;
                    Vector2 entry = DungeonFloorAscendPlayerPlacementRules.GetStandPositionAfterAscendingTo(floor);
                    SimpleEnemy[] foes = Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None);
                    Assert.AreEqual(10 + 2 * floor, foes.Length, "floor " + floor);
                    foreach (SimpleEnemy foe in foes)
                        Assert.GreaterOrEqual(Vector2.Distance(foe.transform.position, entry), DungeonSpawnPointTopUpRules.DefaultKeepClearRadius, $"floor {floor}: {foe.name} stands at {(Vector2)foe.transform.position}, the hero comes in at {entry}");
                }
            }
            finally
            {
                Time.timeScale = oldSpeed;
            }
        }

        [UnityTest, Explicit("Loads Dungeon in an isolated QA project. Run separately from fixture tests.")]
        public IEnumerator DungeonScene_FloorsSevenThroughTen()
        {
            const string spear = "WP-DK04";
            const string hero = "HR006";
            var oldSpeed = Time.timeScale;
            var wearKey = EquipmentDurabilitySaveBridge.PlayerPrefsKey;
            var stored = PlayerPrefs.HasKey(wearKey) ? PlayerPrefs.GetString(wearKey) : null;
            var chestKey = DungeonChestSaveBridge.PlayerPrefsKey;
            var openedChests = PlayerPrefs.HasKey(chestKey) ? PlayerPrefs.GetString(chestKey) : null;
            DungeonChestSaveBridge.ClearSaved();
            var oldTier = EquipmentUpgradeTierStore.GetTier(spear);
            var oldWeapon = HeroFiveSlotEquipmentStore.GetEquipped(hero, EquipmentFiveSlotKind.Weapon);
            string[] oldHeroes = null;
            string oldActive = null;
            int oldExp = 0;
            try
            {
                yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Dungeon");
                yield return null;
                yield return null;
                var dungeon = DungeonSystem.Instance;
                Assert.IsNotNull(dungeon, "Dungeon system was not initialized");
                var player = Object.FindFirstObjectByType<PlayerController>();
                Assert.IsNotNull(player);
                var stats = player.GetComponent<PlayerStats>();
                var combat = player.GetComponent<PlayerCombat>();
                Assert.IsNotNull(stats);
                var actor = combat != null && combat.enabled ? (MonoBehaviour)combat : player;
                var attack = actor.GetType().GetMethod("TryAttack", BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.IsNotNull(attack);
                stats.ApplyRuntimeVitals(130, 150, 130, 150);
                var roster = FantasyMerchant.Hero.HeroUnlockStateSystem.Instance;
                if (roster == null) roster = player.gameObject.AddComponent<FantasyMerchant.Hero.HeroUnlockStateSystem>();
                oldHeroes = roster.CaptureUnlockedHeroIds();
                oldActive = roster.ActiveHeroId;
                roster.ApplyUnlockedHeroIds(new[] { "HR006" }, "HR006");
                var bridge = Object.FindFirstObjectByType<FantasyMerchant.Hero.HeroStatsAndRingsBridge>();
                Assert.IsNotNull(bridge);
                var exp = HeroProgressionSystem.Instance;
                if (exp == null) exp = player.gameObject.AddComponent<HeroProgressionSystem>();
                oldExp = exp.GetTotalExp(hero);
                exp.SetTotalExp(hero, 36500);
                Assert.AreEqual(20, exp.GetLevel(hero));
                PlayerStats.SetRuntimeInstance(stats);
                HeroFiveSlotEquipmentStore.SetEquipped(hero, EquipmentFiveSlotKind.Weapon, spear);
                EquipmentUpgradeTierStore.SetTier(spear, 5);
                EquipmentDurabilityStore.ApplySnapshot(null, null);
                // A spread-out spawn can take 100+ swings. Supply an actual spare in
                // the bag and account for BOTH copies, including the broken one.
                var bag = FantasyMerchant.Inventory.HeroInventorySystem.Instance;
                if (bag == null) bag = player.gameObject.AddComponent<FantasyMerchant.Inventory.HeroInventorySystem>();
                Assert.IsTrue(bag.TryAddItem(hero, spear, 1, 5));
                EquipmentDurabilityStore.RegisterFresh(spear, 2);
                int RemainingWear()
                {
                    EquipmentDurabilityStore.CaptureSnapshot(out var ids, out var wear);
                    int sum = 0, count = 0;
                    for (int j = 0; j < ids.Length; j++)
                        if (ids[j] == hero + "|" + spear) { sum += wear[j]; count++; }
                    Assert.AreEqual(2, count);
                    return sum;
                }
                Assert.AreEqual(200, RemainingWear());
                var equipment = FantasyMerchant.Economy.EquipmentSystem.Instance;
                Assert.IsNotNull(equipment);
                equipment.ApplyPersistenceEquippedState(spear, null);
                EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
                bridge.Apply(stats);
                Assert.AreEqual(306f, stats.Attack, .01f, "Level 20, legendary spear +5");
                Assert.AreEqual(220, stats.CurrentHp);
                dungeon.SetFloor(7);
                dungeon.RefreshSpawnForCurrentFloor();
                Time.timeScale = 4;
                for (int floor = 7; floor <= 10; floor++)
                {
                    yield return null;
                    yield return null;
                    Assert.AreEqual(floor, dungeon.CurrentFloor);
                    var enemies = Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None);
                    Assert.AreEqual(10 + 2 * floor, enemies.Length, "floor " + floor);
                    int before = dungeon.ClearCount;
                    int beforeWear = RemainingWear();
                    int swings = 0;
                    float start = Time.time;
                    // Where a player could stand: not in a wall, and none between the two, for nobody strikes through one (2026-12-26).
                    Vector3 Beside(SimpleEnemy enemy)
                    {
                        Vector3 at = enemy.transform.position, back = -(Vector3)player.FacingDir * .35f;
                        for (int turn = 0; turn < 8; turn++)
                        {
                            Vector3 stand = at + Quaternion.Euler(0f, 0f, turn * 45f) * back;
                            if (!DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(stand, .24f) && !DungeonWallBetweenRules.Between(stand, at)) return stand;
                        }

                        Assert.Fail($"floor {floor}: nobody can stand beside {enemy.name} at {at}");
                        return at;
                    }

                    IEnumerator Beat(SimpleEnemy enemy)
                    {
                        while (enemy != null && enemy.RemainingHp > 0)
                        {
                            Assert.Greater(stats.CurrentHp, 0);
                            Assert.Less(swings++, 120, "stalled on floor " + floor);
                            // Controlled positioning and equipped endgame spear, real physics, cooldown, damage and death events.
                            player.transform.position = Beside(enemy);
                            Physics2D.SyncTransforms();
                            Assert.AreEqual(306f, stats.Attack, .01f);
                            attack.Invoke(actor, null);
                            yield return new WaitForSeconds(.45f);
                        }
                    }

                    foreach (var enemy in enemies) yield return Beat(enemy);
                    SimpleEnemy boss = Object.FindFirstObjectByType<MonsterSpawner>().FloorBoss;
                    Assert.IsNotNull(boss, "no boss on floor " + floor);
                    Assert.AreEqual(DungeonFloorBosses.For(floor).Id, boss.MonsterTypeId);
                    Assert.AreEqual(before, dungeon.ClearCount, "the floor counts as cleared while its boss lives");
                    Assert.IsFalse(DungeonFloorAscendAuthority.StairsUnlocked);
                    yield return Beat(boss);
                    Assert.AreEqual(before + 1, dungeon.ClearCount);
                    int remaining = RemainingWear();
                    Assert.Less(remaining, beforeWear);
                    Assert.Greater(remaining, 0);
                    Assert.AreEqual(swings, beforeWear - remaining, "wear once per successful attack");
                    Debug.Log($"[DungeonSceneQA] floor={floor} remaining={remaining} enemies={enemies.Length} swings={swings} hp={stats.CurrentHp} stamina={stats.CurrentStamina} seconds={Time.time-start} actor={actor.GetType().Name}");
                    if (floor < 10)
                    {
                        Assert.IsTrue(DungeonFloorAscendAuthority.StairsUnlocked);
                        Assert.IsTrue(DungeonFloorAscendAuthority.TryAscendViaStairs(dungeon));
                    }
                }

                // Clearing the last floor leaves the player there: loot stays, both chests open, and E at the portal goes home.
                yield return new WaitForSeconds(12f);
                Assert.AreEqual("Dungeon", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, "Sent home before the loot was picked up");
                Assert.IsTrue(DungeonFloorAscendAuthority.StairsUnlocked);
                Assert.IsNotEmpty(Object.FindObjectsByType<DungeonItemPickup>(FindObjectsSortMode.None), "The loot is gone");
                var chests = Object.FindObjectsByType<DungeonTreasureChest>(FindObjectsSortMode.None);
                Assert.AreEqual(2, chests.Length);
                foreach (var chest in chests) Assert.IsTrue(chest.TryOpen());
                DungeonItemPickupFloorChangeCleanupBridge.ClearPickupsOnFloorTransition();
                player.transform.position = GameObject.Find("ExitPortal_00").transform.position;
                Physics2D.SyncTransforms();
                yield return new WaitForSeconds(.5f);
                var manager = FantasyMerchant.Core.InteractionManager.Instance;
                var target = manager.GetType().GetMethod("PickClosest", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(manager, new object[] { player.transform.position });
                Assert.IsNotNull(target, "E does nothing at the exit portal");
                ((System.Action)target.GetType().GetField("onInteract").GetValue(target))();
                for (int i = 0; i < 240 && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Dungeon"; i++)
                    yield return null;
                Assert.AreEqual("ForestZone", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }
            finally
            {
                Time.timeScale = oldSpeed;
                EquipmentUpgradeTierStore.SetTier(spear, oldTier);
                HeroFiveSlotEquipmentStore.SetEquipped(hero, EquipmentFiveSlotKind.Weapon, oldWeapon);
                FantasyMerchant.Economy.EquipmentSystem.Instance?.ApplyPersistenceEquippedState(null, null);
                if (HeroProgressionSystem.Instance) HeroProgressionSystem.Instance.SetTotalExp(hero, oldExp);
                if (oldHeroes != null && FantasyMerchant.Hero.HeroUnlockStateSystem.Instance)
                    FantasyMerchant.Hero.HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(oldHeroes, oldActive);
                EquipmentDurabilityStore.ClearForTests();
                if (openedChests == null) PlayerPrefs.DeleteKey(chestKey);
                else PlayerPrefs.SetString(chestKey, openedChests);
                if (stored == null) PlayerPrefs.DeleteKey(wearKey);
                else
                {
                    PlayerPrefs.SetString(wearKey, stored);
                    EquipmentDurabilitySaveBridge.TryApplySaved();
                }
                PlayerPrefs.Save();
            }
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
