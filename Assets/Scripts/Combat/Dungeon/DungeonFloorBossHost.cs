using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// §3b — spawns the floor boss once the mobs are gone and remembers whether it has been beaten, which
    /// is what the stairs now ask before letting the player descend. One host for the whole dungeon;
    /// state resets whenever the floor changes.
    /// The boss is built the same way <c>MonsterSpawner</c> builds its fallback monster, so it inherits
    /// the existing combat, health bar, death event and loot path rather than introducing a second one.
    /// </summary>
    [DisallowMultipleComponent]
    internal sealed class DungeonFloorBossHost : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";
        private const string BossSpawnMarkerPrefix = "BossSpawn";
        private const float CheckInterval = 0.5f;

        private static DungeonFloorBossHost instance;

        private int trackedFloor = -1;
        private bool bossSpawned;
        private bool bossDefeated;
        private SimpleEnemy boss;
        private float nextCheckTime;

        /// <summary>Read by the stairs: the way down stays shut until this is true.</summary>
        public static bool IsFloorBossDefeated =>
            instance == null || instance.bossDefeated;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindFirstObjectByType<DungeonFloorBossHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(DungeonFloorBossHost));
            DontDestroyOnLoad(go);
            go.AddComponent<DungeonFloorBossHost>();
        }

        private void OnEnable()
        {
            instance = this;
            SimpleEnemy.OnAnyDefeated += HandleDefeated;
        }

        private void OnDisable()
        {
            SimpleEnemy.OnAnyDefeated -= HandleDefeated;
            if (instance == this)
            {
                instance = null;
            }
        }

        private void HandleDefeated(SimpleEnemy enemy)
        {
            if (enemy != null && boss != null && enemy == boss)
            {
                bossDefeated = true;
                boss = null;
                UI.UIManager.Instance?.ShowPrompt("Boss defeated — the stairs down are open");
            }
        }

        private void Update()
        {
            if (!IsDungeonScene() || DungeonSystem.Instance == null)
            {
                return;
            }

            if (Time.time < nextCheckTime)
            {
                return;
            }

            nextCheckTime = Time.time + CheckInterval;

            int floor = DungeonSystem.Instance.CurrentFloor;
            if (floor != trackedFloor)
            {
                trackedFloor = floor;
                bossSpawned = false;
                bossDefeated = false;
                boss = null;
                return;
            }

            MonsterSpawner spawner = FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Include);
            if (spawner == null)
            {
                return;
            }

            if (DungeonFloorBossRules.ShouldSpawnBoss(spawner.ActiveMonsterCount, bossSpawned, bossDefeated))
            {
                SpawnBoss(floor);
            }
        }

        private static bool IsDungeonScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            return scene.IsValid()
                && string.Equals(scene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private void SpawnBoss(int floor)
        {
            bossSpawned = true;

            Vector3 position = ResolveBossSpawnPosition();
            var go = new GameObject($"FloorBoss_{floor:00}");
            go.transform.position = position;
            go.transform.localScale = Vector3.one * DungeonFloorBossRules.VisualScale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = UI.ShopPlaceholderSprites.GetOrCreate($"FloorBoss{floor}", 96);
            sr.color = new Color(0.75f, 0.15f, 0.35f, 1f);
            sr.sortingOrder = 16;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.bodyType = RigidbodyType2D.Kinematic;

            SimpleEnemy enemy = go.AddComponent<SimpleEnemy>();
            enemy.ApplySpawnTableMonsterType(DungeonFloorBossRules.ResolveBossMonsterTypeId(floor));
            enemy.ApplyHpMultiplier(DungeonFloorBossRules.HpMultiplier);
            enemy.ApplyAttackMultiplier(DungeonFloorBossRules.AttackMultiplier);
            go.AddComponent<EnemyChaseAI>();

            boss = enemy;
            UI.UIManager.Instance?.ShowPrompt($"The floor {floor} boss awakens!");
        }

        /// <summary>The layout drops a tagged marker on the <c>K</c> cell; fall back to the player.</summary>
        private static Vector3 ResolveBossSpawnPosition()
        {
            GameObject[] all = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != null
                    && all[i].name.StartsWith(BossSpawnMarkerPrefix, System.StringComparison.Ordinal))
                {
                    return all[i].transform.position;
                }
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            return player != null
                ? player.transform.position + new Vector3(3f, 0f, 0f)
                : Vector3.zero;
        }
    }
}
