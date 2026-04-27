using FantasyMerchant.Economy;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Core;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    public class DungeonSystem : MonoBehaviour
    {
        [System.Serializable]
        private class DungeonItemDropRow
        {
            public int floor = 1;
            public string itemId = "LOOT_COMMON";
            public int minAmount = 1;
            public int maxAmount = 1;
            public float dropRate = 0.25f;
        }

        [SerializeField] private int currentFloor = 1;
        [SerializeField] private MonsterSpawner spawner;
        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private InventorySystem inventory;
        [SerializeField] private int clearRewardGold = 100;
        [SerializeField] private string returnSceneName = "Main";
        [SerializeField] private TextAsset dungeonItemDropCsv;
        [SerializeField] private string dungeonItemDropCsvPath = "Data/DungeonItemDropTable";
        [SerializeField] private List<DungeonItemDropRow> dropRows = new List<DungeonItemDropRow>();
        [SerializeField] private string noLootMessage = "Dungeon clear: no loot dropped";
        [SerializeField] private BossHeartManager bossHeartManager;
        [SerializeField] private PlayerStats playerStats;
        private int clearCount;

        public int CurrentFloor => currentFloor;
        public int ClearCount => clearCount;

        public void Initialize()
        {
            LoadDropRows();
            if (spawner != null)
            {
                spawner.OnMonsterSpawned -= HandleMonsterSpawned;
                spawner.OnMonsterSpawned += HandleMonsterSpawned;
                spawner.OnMonsterDefeated -= HandleMonsterDefeated;
                spawner.OnMonsterDefeated += HandleMonsterDefeated;
                spawner.SpawnAll();
            }
            else
            {
                Debug.LogWarning("[DungeonSystem] MonsterSpawner missing; dungeon clear flow will not auto-trigger.");
            }
        }

        public void SetFloor(int floor)
        {
            currentFloor = Mathf.Max(1, floor);
        }

        private void HandleMonsterDefeated(SimpleEnemy _)
        {
            if (spawner != null && spawner.ActiveMonsterCount > 0)
            {
                return;
            }

            ledger?.RecordIncome("DungeonClear", clearRewardGold);
            clearCount++;
            TryGrantItemDropsForCurrentFloor();
            TryRollBossHeartDropFromDungeon();
            SceneManager.LoadScene(returnSceneName);
        }

        public bool TryGrantItemDropsForCurrentFloor()
        {
            if (inventory == null || dropRows == null || dropRows.Count == 0)
            {
                return false;
            }

            bool droppedAny = false;
            StringBuilder lootSummary = new StringBuilder();
            for (int i = 0; i < dropRows.Count; i++)
            {
                DungeonItemDropRow row = dropRows[i];
                if (row == null || row.floor != currentFloor || string.IsNullOrWhiteSpace(row.itemId))
                {
                    continue;
                }

                float clampedRate = Mathf.Clamp01(row.dropRate);
                if (Random.value > clampedRate)
                {
                    continue;
                }

                int minAmount = Mathf.Max(1, row.minAmount);
                int maxAmount = Mathf.Max(minAmount, row.maxAmount);
                int amount = Random.Range(minAmount, maxAmount + 1);
                inventory.AddItem(row.itemId, amount);
                AppendLootSummary(lootSummary, row.itemId, amount);
                droppedAny = true;
            }

            string message = droppedAny
                ? $"Dungeon loot: {lootSummary}"
                : noLootMessage;
            UIManager.Instance?.ShowPrompt(message);
            return droppedAny;
        }

        private void LoadDropRows()
        {
            TextAsset source = dungeonItemDropCsv != null ? dungeonItemDropCsv : Resources.Load<TextAsset>(dungeonItemDropCsvPath);
            if (source == null)
            {
                EnsureDefaultDropRows();
                return;
            }

            List<DungeonItemDropRow> loaded = new List<DungeonItemDropRow>();
            string[] lines = source.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 5)
                {
                    continue;
                }

                if (!int.TryParse(cols[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int floor))
                {
                    continue;
                }

                string itemId = cols[1].Trim();
                if (string.IsNullOrWhiteSpace(itemId))
                {
                    continue;
                }

                if (!int.TryParse(cols[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int minAmount))
                {
                    minAmount = 1;
                }

                if (!int.TryParse(cols[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int maxAmount))
                {
                    maxAmount = minAmount;
                }

                if (!float.TryParse(cols[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float dropRate))
                {
                    dropRate = 0f;
                }

                loaded.Add(new DungeonItemDropRow
                {
                    floor = Mathf.Max(1, floor),
                    itemId = itemId,
                    minAmount = Mathf.Max(1, minAmount),
                    maxAmount = Mathf.Max(1, maxAmount),
                    dropRate = Mathf.Clamp01(dropRate)
                });
            }

            dropRows = loaded.Count > 0 ? loaded : new List<DungeonItemDropRow>();
            if (dropRows.Count == 0)
            {
                EnsureDefaultDropRows();
            }
        }

        private void EnsureDefaultDropRows()
        {
            if (dropRows != null && dropRows.Count > 0)
            {
                return;
            }

            dropRows = new List<DungeonItemDropRow>
            {
                new DungeonItemDropRow { floor = 1, itemId = "LOOT_HERB", minAmount = 1, maxAmount = 2, dropRate = 0.60f },
                new DungeonItemDropRow { floor = 1, itemId = "LOOT_ORE", minAmount = 1, maxAmount = 1, dropRate = 0.35f },
                new DungeonItemDropRow { floor = 2, itemId = "LOOT_ORE", minAmount = 1, maxAmount = 2, dropRate = 0.60f },
                new DungeonItemDropRow { floor = 2, itemId = "LOOT_CRYSTAL", minAmount = 1, maxAmount = 1, dropRate = 0.25f }
            };
        }

        private static void AppendLootSummary(StringBuilder summary, string itemId, int amount)
        {
            if (summary == null || string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            {
                return;
            }

            if (summary.Length > 0)
            {
                summary.Append(", ");
            }

            summary.Append(itemId);
            summary.Append(" x");
            summary.Append(amount);
        }

        private void TryRollBossHeartDropFromDungeon()
        {
            if (bossHeartManager == null)
            {
                return;
            }

            int bossTier = Mathf.Clamp(currentFloor, 1, 3);
            string bossId = $"BOSS_T{bossTier}";
            bossHeartManager.TryRollAndGrant(
                bossId,
                new DropContext { DungeonFloor = currentFloor, PlayerProxy = playerStats },
                "DungeonClear");
        }

        private void HandleMonsterSpawned(SimpleEnemy enemy)
        {
            if (enemy == null)
            {
                return;
            }

            enemy.ApplyHpMultiplier(GetEnemyHPMultiplier());
        }

        private static float GetEnemyHPMultiplier()
        {
            return GamePhaseManager.Current switch
            {
                GamePhase.Phase1 => 0.3f,
                GamePhase.Phase2 => 0.7f,
                _ => 1f
            };
        }
    }
}
