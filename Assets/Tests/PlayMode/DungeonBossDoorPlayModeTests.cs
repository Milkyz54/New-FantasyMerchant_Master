#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The real dungeon, floor by floor (owner, 2026-12-26, item 17): every ordinary monster waits in the hall, the door to the boss is shut
    /// as long as one of them lives, and whoever comes back down the stairs is neither in the door nor locked in behind it.
    /// </summary>
    public sealed class DungeonBossDoorPlayModeTests
    {
        [UnityTearDown]
        public IEnumerator Leave()
        {
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheBossDoor"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator EveryFloor_KeepsItsMonstersInTheHall_AndLocksNobodyIn()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Dungeon.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSecondsRealtime(1f);
            DungeonSystem dungeon = DungeonSystem.Instance;
            Assert.IsNotNull(dungeon);
            var spawner = Object.FindFirstObjectByType<MonsterSpawner>();
            Assert.IsNotNull(spawner);
            PlayerStats hero = PlayerStats.Instance;
            Assert.IsNotNull(hero);

            // Up the stairs, floor by floor, as the game does it.
            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                if (floor == DungeonFloorAscendRules.MinFloor)
                {
                    dungeon.SetFloor(floor);
                    dungeon.RefreshSpawnForCurrentFloor();
                    DungeonFloorWarpPlayerPlacementBridge.PlacePlayerAfterAscendingToFloor(floor);
                }
                else Assert.IsTrue(DungeonFloorAscendAuthority.TryAscendViaStairs(dungeon), "floor " + floor);
                Vector2 stood = hero.transform.position;
                SimpleEnemy[] monsters = Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None).Where(m => m.isActiveAndEnabled).ToArray();
                hero.ApplyRuntimeVitals(9999, 9999, 100, 100);
                yield return null;
                yield return null;
                Assert.AreEqual(floor, dungeon.CurrentFloor);
                Assert.AreEqual(10 + 2 * floor, spawner.MinionCount, "floor " + floor); // DungeonFloors.csv
                DungeonBossDoorGate[] gates = Object.FindObjectsByType<DungeonBossDoorGate>(FindObjectsSortMode.None);
                if (!DungeonBossDoorRules.TryGetGap(floor, out Rect door))
                {
                    Assert.AreEqual(DungeonFloorAscendRules.MaxFloor, floor);
                    Assert.IsEmpty(gates);
                    continue;
                }

                Assert.AreEqual(1, gates.Length, "floor " + floor);
                Assert.IsTrue(gates[0].GetComponent<Collider2D>().enabled, $"floor {floor}: the door stands open before the fight, the hero at {hero.transform.position}");
                Assert.Less(stood.y, door.yMin, $"floor {floor}: the hero comes up behind the door");
                foreach (SimpleEnemy one in monsters.Where(m => m)) Assert.Less(one.transform.position.y, door.yMin, $"floor {floor}: {one.name} waits at {(Vector2)one.transform.position}, behind the door");
            }

            // And back down.
            for (int floor = DungeonFloorAscendRules.MaxFloor - 1; floor >= DungeonFloorAscendRules.MinFloor; floor--)
            {
                Assert.IsTrue(DungeonFloorAscendAuthority.TryDescendViaStairs(dungeon), "floor " + floor);
                Vector2 at = hero.transform.position;
                hero.ApplyRuntimeVitals(9999, 9999, 100, 100);
                Physics2D.SyncTransforms();
                Assert.AreEqual(floor, dungeon.CurrentFloor);
                Collider2D stuck = Physics2D.OverlapCircleAll(at, .3f, DungeonEnemyWallCollisionRules.BlockingLayerMask)
                    .FirstOrDefault(c => !c.isTrigger && !c.transform.IsChildOf(hero.transform) && !c.GetComponentInParent<SimpleEnemy>());
                Assert.IsNull(stuck, $"floor {floor}: the hero is set down at {at} in {(stuck ? stuck.name : "")}");
                yield return null;
                yield return null;
                Assert.IsTrue(DungeonBossDoorRules.TryGetGap(floor, out Rect door));
                bool behind = at.y > door.center.y;
                bool shut = Object.FindFirstObjectByType<DungeonBossDoorGate>().GetComponent<Collider2D>().enabled;
                TestContext.WriteLine($"[BossDoor] back on floor {floor} at {at}, {(behind ? "in the boss's room" : "in the hall")}, the door is {(shut ? "shut" : "open")}");
                Assert.AreEqual(!behind, shut, $"floor {floor}: the hero stands at {at}, the door from {door.min} to {door.max}");
            }
        }
    }
}
#endif
