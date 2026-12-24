using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Prefab + count per monster line in <c>DungeonFloors.csv</c>.</summary>
    public struct DungeonSpawnEntry
    {
        public GameObject Prefab;
        public int Count;
        public string MonsterTypeId;
    }

    public class MonsterSpawner : MonoBehaviour
    {
        private struct DungeonResolvedSpawnSlot
        {
            public GameObject Prefab;
            public string MonsterTypeId;
        }

        [SerializeField] private GameObject monsterPrefab;
        /// <summary>When set (e.g. from DungeonFloors.csv), instantiated instead of <see cref="monsterPrefab"/>.</summary>
        private GameObject dungeonPrefabOverride;
        private List<DungeonResolvedSpawnSlot> dungeonMixedSpawnQueue;
        [SerializeField] private Transform[] spawnPoints;
        // TEST-ONLY fallback spawning when scene spawn points are not wired yet.
        [SerializeField, Min(1)] private int fallbackSpawnCount = 25;
        [SerializeField, Min(0.5f)] private float fallbackSpawnRadius = 6f;
        [SerializeField, Min(0f)] private float chaseDetectionExtra = 4f;
        public event Action<SimpleEnemy> OnMonsterSpawned;
        public event Action<SimpleEnemy> OnMonsterDefeated;
        private readonly List<SimpleEnemy> activeMonsters = new List<SimpleEnemy>();

        private const string BossBody = "Prefabs/Enemies/BasicEnemy";
        private DungeonFloorBoss bossPlan;
        private Vector3 bossPlace;

        /// <summary>The floor's boss while it is there.</summary>
        public SimpleEnemy FloorBoss { get; private set; }

        /// <summary>The ordinary monsters still standing. The boss door opens when there are none.</summary>
        public int MinionCount => activeMonsters.Count - (FloorBoss != null && activeMonsters.Contains(FloorBoss) ? 1 : 0);

        /// <summary>Who appears, and where, when the last ordinary monster has fallen. Null for a floor without a boss.</summary>
        public void SetFloorBoss(DungeonFloorBoss boss, Vector3 place)
        {
            bossPlan = boss;
            bossPlace = place;
        }

        private void BringFloorBoss()
        {
            DungeonFloorBoss plan = bossPlan;
            bossPlan = null;
            SimpleEnemy boss = SpawnAtPosition(bossPlace, Resources.Load<GameObject>(BossBody));
            boss.name = "FloorBoss_" + plan.Id;
            FloorBoss = boss;
            boss.BecomeFloorBoss(plan);
            FinishSpawnedEnemy(boss);
            boss.GetComponent<EnemyChaseAI>().SetMoveSpeed(plan.Speed);
            BossMeeting.Await(boss.gameObject, plan.Id, plan.Name);
        }

        public void SetFallbackSpawnCount(int count)
        {
            fallbackSpawnCount = Mathf.Max(1, count);
        }

        /// <summary>§Dg2 — wide arena spawn grid from <see cref="DungeonArenaLayoutBootstrap"/>.</summary>
        public void ApplyRuntimeSpawnGrid(Transform[] points, float innerFallbackRadius)
        {
            if (points != null && points.Length > 0)
            {
                spawnPoints = points;
            }

            fallbackSpawnRadius = Mathf.Max(0.5f, innerFallbackRadius);
        }

        public void SetDungeonPrefabOverride(GameObject prefab)
        {
            dungeonPrefabOverride = prefab;
        }

        public void ClearDungeonPrefabOverride()
        {
            dungeonPrefabOverride = null;
        }

        /// <summary>When non-empty after <see cref="SetDungeonSpawnEntries"/>, spawning uses shuffled prefabs + CSV monster ids instead of a single override prefab.</summary>
        public void ClearDungeonSpawnEntries()
        {
            dungeonMixedSpawnQueue = null;
        }

        /// <summary>Registers multiple prefab slots for the current dungeon entry (sizes + ordering come from DungeonFloors.csv).</summary>
        public void SetDungeonSpawnEntries(IReadOnlyList<DungeonSpawnEntry> entries)
        {
            ClearDungeonSpawnEntries();
            if (entries == null || entries.Count == 0)
            {
                return;
            }

            List<DungeonResolvedSpawnSlot> flat = new List<DungeonResolvedSpawnSlot>();
            for (int e = 0; e < entries.Count; e++)
            {
                DungeonSpawnEntry row = entries[e];
                GameObject prefab = row.Prefab;
                if (prefab == null)
                {
                    continue;
                }

                int c = Mathf.Max(1, row.Count);
                for (int i = 0; i < c; i++)
                {
                    flat.Add(new DungeonResolvedSpawnSlot
                    {
                        Prefab = prefab,
                        MonsterTypeId = row.MonsterTypeId ?? string.Empty
                    });
                }
            }

            if (flat.Count == 0)
            {
                return;
            }

            ShuffleStableIndexOrder(flat);
            dungeonMixedSpawnQueue = flat;
        }

        public void SpawnAll()
        {
            CleanupExistingMonsters();
            Vector3[] positions = ResolveSpawnPositions();
            if (positions.Length == 0)
            {
                return;
            }

            if (dungeonMixedSpawnQueue != null && dungeonMixedSpawnQueue.Count > 0)
            {
                SpawnUsingMixedPlan(positions);
                return;
            }

            for (int i = 0; i < positions.Length; i++)
            {
                SimpleEnemy enemy = SpawnAtPosition(positions[i], null);
                if (enemy == null)
                {
                    continue;
                }

                FinishSpawnedEnemy(enemy);
            }
        }

        private void SpawnUsingMixedPlan(Vector3[] positions)
        {
            List<DungeonResolvedSpawnSlot> queue = dungeonMixedSpawnQueue;
            int n = Mathf.Min(positions.Length, queue.Count);

            if (positions.Length != queue.Count)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogWarning(
                    $"{nameof(MonsterSpawner)} spawn count mismatch (positions:{positions.Length} vs pooled:{queue.Count}). Spawning first {n} only.");
#endif
            }

            for (int i = 0; i < n; i++)
            {
                DungeonResolvedSpawnSlot slot = queue[i];
                SimpleEnemy enemy = SpawnAtPosition(positions[i], slot.Prefab);
                if (enemy == null)
                {
                    continue;
                }

                enemy.ApplySpawnTableMonsterType(slot.MonsterTypeId);
                FinishSpawnedEnemy(enemy);
            }
        }

        private void FinishSpawnedEnemy(SimpleEnemy enemy)
        {
            EnsureChaseAiForSpawnedEnemy(enemy);
            activeMonsters.Add(enemy);
            enemy.OnDefeated += HandleMonsterDefeated;
            OnMonsterSpawned?.Invoke(enemy);
        }

        public int ActiveMonsterCount => activeMonsters.Count;

        public int GetDungeonPlannedSpawnCount()
        {
            return dungeonMixedSpawnQueue != null ? dungeonMixedSpawnQueue.Count : 0;
        }

        private void HandleMonsterDefeated(SimpleEnemy enemy)
        {
            if (enemy == null)
            {
                return;
            }

            enemy.OnDefeated -= HandleMonsterDefeated;
            activeMonsters.Remove(enemy);
            // Before anyone is told: with its boss there the floor is not empty yet.
            if (activeMonsters.Count == 0 && bossPlan != null) BringFloorBoss();
            OnMonsterDefeated?.Invoke(enemy);
        }

        private void CleanupExistingMonsters()
        {
            for (int i = activeMonsters.Count - 1; i >= 0; i--)
            {
                SimpleEnemy enemy = activeMonsters[i];
                if (enemy != null)
                {
                    enemy.OnDefeated -= HandleMonsterDefeated;
                    Destroy(enemy.gameObject);
                }
            }

            activeMonsters.Clear();
            FloorBoss = null;
        }

        private Vector3[] ResolveSpawnPositions()
        {
            if (spawnPoints != null && spawnPoints.Length > 0)
            {
                List<Vector3> positions = new List<Vector3>(spawnPoints.Length);
                for (int i = 0; i < spawnPoints.Length; i++)
                {
                    Transform point = spawnPoints[i];
                    if (point != null)
                    {
                        positions.Add(point.position);
                    }
                }

                if (positions.Count > 0)
                {
                    return positions.ToArray();
                }
            }

            int count = Mathf.Max(1, fallbackSpawnCount);
            float radius = Mathf.Max(0.5f, fallbackSpawnRadius);
            Vector3 center = transform.position;
            Vector3[] fallback = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                float t = count <= 1 ? 0f : (float)i / count;
                float angle = t * Mathf.PI * 2f;
                Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                fallback[i] = center + new Vector3(offset.x, offset.y, 0f);
            }

            return fallback;
        }

        private SimpleEnemy SpawnAtPosition(Vector3 position, GameObject explicitPrefab)
        {
            GameObject prefabSource = explicitPrefab != null
                ? explicitPrefab
                : (dungeonPrefabOverride != null ? dungeonPrefabOverride : monsterPrefab);
            if (prefabSource != null)
            {
                GameObject instance = Instantiate(prefabSource, position, Quaternion.identity);
                if (instance != null && instance.TryGetComponent(out SimpleEnemy prefabEnemy))
                {
                    return prefabEnemy;
                }
            }

            // TEST-ONLY fallback monster for prototype scenes without a prefab.
            GameObject fallbackMonster = new GameObject("RuntimeMonster");
            fallbackMonster.transform.position = position;
            SpriteRenderer renderer = fallbackMonster.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateDebugSprite();
            renderer.color = new Color(0.8f, 0.25f, 0.25f, 1f);
            renderer.sortingOrder = 15;
            fallbackMonster.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
            Rigidbody2D rb = fallbackMonster.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.bodyType = RigidbodyType2D.Kinematic;
            return fallbackMonster.AddComponent<SimpleEnemy>();
        }

        /// <summary>Fisher-Yates shuffle (UnityEngine.Random).</summary>
        private static void ShuffleStableIndexOrder(List<DungeonResolvedSpawnSlot> list)
        {
            if (list == null || list.Count < 2)
            {
                return;
            }

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                DungeonResolvedSpawnSlot tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        /// <summary>
        /// Ensures dungeon-spawned enemies can move with <see cref="EnemyChaseAI"/> (not added on prefab by default).
        /// </summary>
        private void EnsureChaseAiForSpawnedEnemy(SimpleEnemy enemy)
        {
            if (enemy == null)
            {
                return;
            }

            GameObject go = enemy.gameObject;
            Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = go.AddComponent<Rigidbody2D>();
            }

            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.bodyType = RigidbodyType2D.Kinematic;

            EnemyChaseAI chase = go.GetComponent<EnemyChaseAI>();
            if (chase == null)
            {
                chase = go.AddComponent<EnemyChaseAI>();
            }

            float ringRadius = fallbackSpawnRadius;
            if (spawnPoints != null && spawnPoints.Length > 0)
            {
                Vector3 center = transform.position;
                for (int i = 0; i < spawnPoints.Length; i++)
                {
                    Transform pt = spawnPoints[i];
                    if (pt == null)
                    {
                        continue;
                    }

                    ringRadius = Mathf.Max(ringRadius, Vector3.Distance(center, pt.position));
                }
            }

            float minDetect = Mathf.Max(0.5f, ringRadius + chaseDetectionExtra);
            chase.SetDetectionRadiusFromSpawner(minDetect);
            DungeonEnemySpawnPhysicsBridge.EnsureWallCollisionReady(go);
        }

        private static Sprite CreateDebugSprite()
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }
    }
}
