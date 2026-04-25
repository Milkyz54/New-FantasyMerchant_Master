using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public class MonsterSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject monsterPrefab;
        [SerializeField] private Transform[] spawnPoints;
        public event Action<SimpleEnemy> OnMonsterSpawned;
        public event Action<SimpleEnemy> OnMonsterDefeated;
        private readonly List<SimpleEnemy> activeMonsters = new List<SimpleEnemy>();

        public void SpawnAll()
        {
            if (monsterPrefab == null || spawnPoints == null)
            {
                return;
            }

            foreach (Transform point in spawnPoints)
            {
                if (point != null)
                {
                    GameObject instance = Instantiate(monsterPrefab, point.position, Quaternion.identity);
                    if (instance.TryGetComponent(out SimpleEnemy enemy))
                    {
                        activeMonsters.Add(enemy);
                        enemy.OnDefeated += HandleMonsterDefeated;
                        OnMonsterSpawned?.Invoke(enemy);
                    }
                }
            }
        }

        public int ActiveMonsterCount => activeMonsters.Count;

        private void HandleMonsterDefeated(SimpleEnemy enemy)
        {
            if (enemy == null)
            {
                return;
            }

            enemy.OnDefeated -= HandleMonsterDefeated;
            activeMonsters.Remove(enemy);
            OnMonsterDefeated?.Invoke(enemy);
        }
    }
}
