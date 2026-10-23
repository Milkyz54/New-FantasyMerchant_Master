using System.Collections.Generic;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Stops the hero walking through dungeon monsters. Runs after
    /// <see cref="DungeonFloorLayoutMovementClamp"/> (order 200) so the floor grid still has the final say
    /// on where the walkable tiles are, and only ever nudges the hero — the enemies' own clamp and the
    /// Ground-layer mask are left exactly as they were. Dungeon only: open-world scenes get the same
    /// behaviour from the §NC actor solids instead.
    /// </summary>
    [DefaultExecutionOrder(210)]
    [DisallowMultipleComponent]
    internal sealed class DungeonActorBlockingHost : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";
        private const float RescanInterval = 0.5f;

        private readonly List<Transform> enemies = new List<Transform>();
        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindFirstObjectByType<DungeonActorBlockingHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(DungeonActorBlockingHost));
            DontDestroyOnLoad(go);
            go.AddComponent<DungeonActorBlockingHost>();
        }

        private void FixedUpdate()
        {
            if (!IsDungeonScene())
            {
                return;
            }

            if (Time.unscaledTime >= nextScanTime)
            {
                nextScanTime = Time.unscaledTime + RescanInterval;
                Rescan();
            }

            PushHeroOutOfEnemies();
        }

        private static bool IsDungeonScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            return scene.IsValid()
                && string.Equals(scene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private void Rescan()
        {
            enemies.Clear();

            SimpleEnemy[] simple = FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None);
            for (int i = 0; i < simple.Length; i++)
            {
                if (simple[i] != null)
                {
                    enemies.Add(simple[i].transform);
                }
            }

            EnemyChaseAI[] chasers = FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None);
            for (int i = 0; i < chasers.Length; i++)
            {
                if (chasers[i] != null && !enemies.Contains(chasers[i].transform))
                {
                    enemies.Add(chasers[i].transform);
                }
            }
        }

        private void PushHeroOutOfEnemies()
        {
            if (enemies.Count == 0)
            {
                return;
            }

            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player == null)
            {
                return;
            }

            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            Vector2 heroPosition = body != null ? body.position : (Vector2)player.transform.position;
            float combined = DungeonActorBlockingRules.CombinedRadius;
            bool moved = false;

            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Transform enemy = enemies[i];
                if (enemy == null)
                {
                    enemies.RemoveAt(i);
                    continue;
                }

                Vector2 enemyPosition = enemy.position;
                if (!DungeonActorBlockingRules.Overlaps(heroPosition, enemyPosition, combined))
                {
                    continue;
                }

                heroPosition = DungeonActorBlockingRules.ResolvePushOut(heroPosition, enemyPosition, combined);
                moved = true;
            }

            if (!moved)
            {
                return;
            }

            if (body != null)
            {
                body.position = heroPosition;
            }

            player.transform.position = new Vector3(heroPosition.x, heroPosition.y, player.transform.position.z);
        }
    }
}
