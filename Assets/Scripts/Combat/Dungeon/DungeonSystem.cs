using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    public class DungeonSystem : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";
        public static DungeonSystem Instance { get; private set; }
        [System.Serializable]
        private class DungeonItemDropRow
        {
            public int floor = 1;
            public string monsterTypeId = string.Empty;
            public string itemId = "LOOT_COMMON";
            public int minAmount = 1;
            public int maxAmount = 1;
            public float dropRate = 0.25f;
        }

        [System.Serializable]
        private class DungeonFloorScalingRow
        {
            public int floor = 1;
            public float hpMultiplier = 1f;
            public float attackMultiplier = 1f;
            public int monsterCount = 25;
        }

        [System.Serializable]
        private class DungeonFloorConfigRow
        {
            public int floor = 1;
            public string prefabName = string.Empty;
            public int monsterCount = 12;
            public int clearRewardGold = 100;
            public bool skipFloorScaling = true;
            public string monsterTypeId = string.Empty;
        }

        [SerializeField] private int currentFloor = 1;
        [SerializeField] private MonsterSpawner spawner;
        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private InventorySystem inventory;
        [SerializeField] private int clearRewardGold = 100;
        [SerializeField] private string returnSceneName = "Main";
        [SerializeField] private string exitButtonLabel = "Exit Dungeon";
        [SerializeField] private Vector2 exitButtonAnchoredPosition = new Vector2(-380f, -16f);     // beside the minimap, not on it
        [SerializeField] private Vector2 exitButtonSize = new Vector2(180f, 42f);
        [SerializeField] private TextAsset dungeonItemDropCsv;
        [SerializeField] private string dungeonItemDropCsvPath = "Data/DungeonItemDropTable";
        [SerializeField] private List<DungeonItemDropRow> dropRows = new List<DungeonItemDropRow>();
        [SerializeField] private TextAsset dungeonFloorScalingCsv;
        [SerializeField] private string dungeonFloorScalingCsvPath = "Data/DungeonFloorScaling";
        [SerializeField] private List<DungeonFloorScalingRow> floorScalingRows = new List<DungeonFloorScalingRow>();
        [SerializeField] private TextAsset dungeonFloorsCsv;
        [SerializeField] private string dungeonFloorsCsvPath = "Data/DungeonFloors";
        [SerializeField] private List<DungeonFloorConfigRow> dungeonFloorRows = new List<DungeonFloorConfigRow>();
        [SerializeField] private string noLootMessage = "Dungeon clear: no loot dropped";
        [SerializeField] private bool showNoLootOnMonsterDefeat = false;
        [SerializeField, Min(0f)] private float dropScatterRadius = 0.45f;
        // TEST-ONLY: enable drops outside the Dungeon scene during fast iteration.
        [SerializeField] private bool allowDropsOutsideDungeonForTesting = false;
        [SerializeField] private BossHeartManager bossHeartManager;
        [SerializeField] private PlayerStats playerStats;
        private int clearCount;
        private bool initialized;
        private GameObject exitButtonCanvasObject;
        private Button exitDungeonButton;
        private int runtimeClearRewardGold;
        private bool skipFloorScalingForCurrentDungeonEntry;
        private bool bossAnnounced;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            DungeonSystem[] existing = UnityEngine.Object.FindObjectsByType<DungeonSystem>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            if (existing != null && existing.Length > 0)
            {
                return;
            }

            GameObject host = new GameObject(nameof(DungeonSystem));
            host.AddComponent<DungeonSystem>();
        }

        public int CurrentFloor => currentFloor;
        public int ClearCount => clearCount;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            SimpleEnemy.OnAnyDefeated -= HandleAnyMonsterDefeated;
            SimpleEnemy.OnAnyDefeated += HandleAnyMonsterDefeated;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SimpleEnemy.OnAnyDefeated -= HandleAnyMonsterDefeated;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            ClearExitButton();
        }

        private void Start()
        {
            if (!initialized)
            {
                Initialize();
            }

            HandleSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        public void Initialize()
        {
            ResolveSystemsIfNeeded();
            LoadDropRows();
            LoadFloorScalingRows();
            LoadDungeonFloorRows();
            initialized = true;

            if (spawner == null)
            {
                spawner = GetComponent<MonsterSpawner>();
            }

            if (spawner == null)
            {
                spawner = UnityEngine.Object.FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Exclude);
            }

            if (spawner != null)
            {
                spawner.OnMonsterSpawned -= HandleMonsterSpawned;
                spawner.OnMonsterSpawned += HandleMonsterSpawned;
                spawner.OnMonsterDefeated -= HandleMonsterDefeated;
                spawner.OnMonsterDefeated += HandleMonsterDefeated;
                ApplyDungeonSpawnForCurrentFloor();
                spawner.SpawnAll();
            }
            else
            {
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ResolveSystemsIfNeeded();

            if (string.Equals(scene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                MonsterSpawner sceneSpawner = UnityEngine.Object.FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Exclude);
                if (sceneSpawner == null)
                {
                    // TEST-ONLY fallback: keep dungeon loop playable even when scene wiring is incomplete.
                    GameObject host = new GameObject("RuntimeMonsterSpawner");
                    sceneSpawner = host.AddComponent<MonsterSpawner>();
                }

                if (sceneSpawner != null && spawner != sceneSpawner)
                {
                    if (spawner != null)
                    {
                        spawner.OnMonsterSpawned -= HandleMonsterSpawned;
                        spawner.OnMonsterDefeated -= HandleMonsterDefeated;
                    }

                    spawner = sceneSpawner;
                    spawner.OnMonsterSpawned -= HandleMonsterSpawned;
                    spawner.OnMonsterSpawned += HandleMonsterSpawned;
                    spawner.OnMonsterDefeated -= HandleMonsterDefeated;
                    spawner.OnMonsterDefeated += HandleMonsterDefeated;
                }

                DungeonFloorAscendAuthority.PrepareDungeonEntry(this);
                UI.TrophyBook.Enter(currentFloor, true);
                ApplyDungeonSpawnForCurrentFloor();
                DungeonArenaLayoutBootstrap.EnsureArenaLayout(currentFloor, relocatePlayerToEntrySpawn: true);
                spawner?.SpawnAll();
                EnsureExitButtonForDungeon();
                return;
            }

            ClearExitButton();
        }

        private void EnsureExitButtonForDungeon()
        {
            EnsureEventSystemForUi();

            if (exitButtonCanvasObject == null)
            {
                exitButtonCanvasObject = UI.PixelUi.Overlay(null, "DungeonExitCanvas", 32000).gameObject;
            }

            if (exitDungeonButton == null)
            {
                GameObject buttonObject = new GameObject("ExitDungeonButton", typeof(RectTransform), typeof(Image), typeof(Button));
                buttonObject.transform.SetParent(exitButtonCanvasObject.transform, false);

                RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
                buttonRect.anchorMin = new Vector2(1f, 1f);
                buttonRect.anchorMax = new Vector2(1f, 1f);
                buttonRect.pivot = new Vector2(1f, 1f);
                buttonRect.anchoredPosition = exitButtonAnchoredPosition;
                buttonRect.sizeDelta = exitButtonSize;

                Image buttonImage = buttonObject.GetComponent<Image>();
                buttonImage.color = new Color(0.18f, 0.22f, 0.28f, 0.92f);

                exitDungeonButton = buttonObject.GetComponent<Button>();

                GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
                textObject.transform.SetParent(buttonObject.transform, false);
                RectTransform textRect = textObject.GetComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = Vector2.zero;
                textRect.offsetMax = Vector2.zero;

                Text text = textObject.GetComponent<Text>();
                text.text = exitButtonLabel;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = Color.white;
                text.fontSize = 18;
                text.raycastTarget = false;
                text.font = Font.CreateDynamicFontFromOSFont("Arial", 18);
                if (text.font == null)
                {
                    text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
            }

            if (exitDungeonButton != null)
            {
                exitDungeonButton.onClick.RemoveListener(ExitDungeon);
                exitDungeonButton.onClick.AddListener(ExitDungeon);
            }
        }

        private void ClearExitButton()
        {
            if (exitDungeonButton != null)
            {
                exitDungeonButton.onClick.RemoveListener(ExitDungeon);
                exitDungeonButton = null;
            }

            if (exitButtonCanvasObject != null)
            {
                Destroy(exitButtonCanvasObject);
                exitButtonCanvasObject = null;
            }
        }

        private void ExitDungeon()
        {
            LoadReturnFromDungeon();
        }

        public void RequestExitFromDungeon()
        {
            if (SceneManager.GetActiveScene().name == DungeonSceneName) UI.TrophyBook.ExitDungeon(currentFloor);
            LoadReturnFromDungeon();
        }

        private void LoadReturnFromDungeon()
        {
            string scene = DungeonNavContext.GetReturnSceneName(ForestNavContext.ForestSceneName);
            Vector3 pos = DungeonNavContext.HasReturn ? DungeonNavContext.ReturnWorldPosition : Vector3.zero;
            BuildingSystem.Instance?.CacheTransientFarmPlotsNow();
            // Held there while the scene settles, as with every other gate: the castle is moved to its place after loading.
            ZoneWarpReturnLateApplyBridge.Schedule(scene, ZoneReturnAnchorRules.DungeonGateName, pos);
            ZoneSceneTeleport.LoadSceneWithSpawn(scene, pos);
        }

        private static void EnsureEventSystemForUi()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject eventSystemGo = GameObject.Find("EventSystem");
            EventSystem existing = eventSystemGo != null ? eventSystemGo.GetComponent<EventSystem>() : null;
            if (existing == null)
            {
                GameObject host = eventSystemGo ?? new GameObject("EventSystem");
                host.AddComponent<EventSystem>();
                host.AddComponent<StandaloneInputModule>();
                return;
            }

            if (eventSystemGo != null && eventSystemGo.GetComponent<StandaloneInputModule>() == null)
            {
                eventSystemGo.AddComponent<StandaloneInputModule>();
            }
        }

        public void SetFloor(int floor)
        {
            currentFloor = Mathf.Max(1, floor);
        }

        /// <summary>§Dg2 — re-apply CSV spawn plan and respawn monsters after stairs ascend.</summary>
        public void RefreshSpawnForCurrentFloor()
        {
            ApplyDungeonSpawnForCurrentFloor();
            DungeonArenaLayoutBootstrap.EnsureArenaLayout(currentFloor);
            spawner?.SpawnAll();
        }

        private void ApplyDungeonSpawnForCurrentFloor()
        {
            runtimeClearRewardGold = clearRewardGold;
            skipFloorScalingForCurrentDungeonEntry = false;
            if (spawner != null)
            {
                spawner.ClearDungeonPrefabOverride();
                spawner.ClearDungeonSpawnEntries();
                spawner.SetFloorBoss(DungeonFloorBosses.For(currentFloor), DungeonFloorAsciiLayoutRules.GetFirstCellWorld(currentFloor, DungeonFloorLayoutCell.BossSpawn, spawner.transform.position));
            }

            bossAnnounced = false;
            if (SceneManager.GetActiveScene().name == DungeonSceneName) UI.TrophyBook.Enter(currentFloor, false);

            List<DungeonFloorConfigRow> floorRows = BuildDungeonFloorRowsForFloor(currentFloor);
            if (floorRows != null && floorRows.Count > 0)
            {
                DungeonFloorConfigRow first = floorRows[0];
                runtimeClearRewardGold = first.clearRewardGold;
                skipFloorScalingForCurrentDungeonEntry = first.skipFloorScaling;

                int totalPlanned = 0;
                for (int r = 0; r < floorRows.Count; r++)
                {
                    totalPlanned += Mathf.Max(1, floorRows[r].monsterCount);
                }

                if (spawner != null)
                {
                    spawner.SetFallbackSpawnCount(Mathf.Max(1, totalPlanned));
                    List<DungeonSpawnEntry> spawnEntries = new List<DungeonSpawnEntry>();
                    for (int i = 0; i < floorRows.Count; i++)
                    {
                        DungeonFloorConfigRow drow = floorRows[i];
                        if (string.IsNullOrWhiteSpace(drow.prefabName))
                        {
                            continue;
                        }

                        GameObject prefab = Resources.Load<GameObject>($"Prefabs/Enemies/{drow.prefabName}");
                        if (prefab == null)
                        {
                            Debug.LogWarning($"[DungeonSystem] Missing enemy prefab: Prefabs/Enemies/{drow.prefabName}");
                            continue;
                        }

                        spawnEntries.Add(new DungeonSpawnEntry
                        {
                            Prefab = prefab,
                            Count = Mathf.Max(1, drow.monsterCount),
                            MonsterTypeId = drow.monsterTypeId ?? string.Empty
                        });
                    }

                    if (spawnEntries.Count > 0)
                    {
                        spawner.SetDungeonSpawnEntries(spawnEntries);
                    }
                }

                return;
            }

            if (spawner != null && TryGetFloorScaling(currentFloor, out DungeonFloorScalingRow floorRow))
            {
                spawner.SetFallbackSpawnCount(floorRow.monsterCount);
            }
        }

        private List<DungeonFloorConfigRow> BuildDungeonFloorRowsForFloor(int floor)
        {
            List<DungeonFloorConfigRow> result = new List<DungeonFloorConfigRow>();
            if (dungeonFloorRows == null || dungeonFloorRows.Count == 0)
            {
                return result;
            }

            int targetFloor = Mathf.Max(1, floor);
            for (int i = 0; i < dungeonFloorRows.Count; i++)
            {
                DungeonFloorConfigRow candidate = dungeonFloorRows[i];
                if (candidate != null && candidate.floor == targetFloor)
                {
                    result.Add(candidate);
                }
            }

            return result;
        }

        private void HandleMonsterDefeated(SimpleEnemy fallen)
        {
            if (spawner != null && spawner.ActiveMonsterCount > 0)
            {
                return;
            }

            if (DungeonFloorClearRewardPolicy.ShouldRecordFloorClearIncome(runtimeClearRewardGold))
            {
                ledger?.RecordIncome("DungeonClear", runtimeClearRewardGold);
            }

            clearCount++;
            bool heartDropped = TryRollBossHeartDropFromDungeon(fallen);
            BossVictoryBossDefeatNotifyBridge.TryShow(new BossVictoryShowRequest
            {
                BossId = fallen != null && fallen.FloorBoss != null ? fallen.FloorBoss.Id : $"BOSS_T{Mathf.Clamp(currentFloor, 1, 3)}",
                Floor = currentFloor,
                HeartDropped = heartDropped,
                GoldReward = DungeonFloorClearRewardPolicy.ShouldRecordFloorClearIncome(runtimeClearRewardGold)
                    ? runtimeClearRewardGold
                    : 0
            });
            if (SceneManager.GetActiveScene().name == DungeonSceneName && fallen != null && fallen.FloorBoss != null)
            {
                if (currentFloor == 5) UI.TrophyBook.Did(28);
                if (currentFloor == 10) UI.TrophyBook.Did(30);
            }
            DungeonFloorAscendAuthority.CompleteFloorClear(currentFloor);
        }

        private void HandleAnyMonsterDefeated(SimpleEnemy enemy)
        {
            if (enemy == null)
            {
                return;
            }

            Scene activeScene = SceneManager.GetActiveScene();
            bool isDungeonScene = string.Equals(activeScene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
            if (isDungeonScene) UI.TrophyBook.Killed(enemy.FloorBoss != null);
            if (!isDungeonScene && !allowDropsOutsideDungeonForTesting)
            {
                return;
            }

            if (enemy.FloorBoss != null)
            {
                if(isDungeonScene && currentFloor==7)
                    FantasyMerchant.Story.FourthPage.Fallen(enemy.FloorBoss.Floor,enemy.FloorBoss.Id);
                DropBossLoot(enemy.FloorBoss, enemy.transform.position);
                return;
            }

            // Minimum required loop: kill monster -> drop item object -> press E to collect.
            TryGrantItemDropsForMonster(
                enemy,
                successPrefix: "Monster loot: ",
                noLootFallback: "No loot from this monster",
                showNoLootMessage: showNoLootOnMonsterDefeat);
            if (!bossAnnounced && spawner != null && spawner.FloorBoss != null)
            {
                bossAnnounced = true;
                UIManager.Instance?.ShowPrompt($"The boss door is open. {spawner.FloorBoss.FloorBoss.Name} is waiting behind it.");
            }
        }

        /// <summary>What a floor boss leaves, laid out beside it: the certain part always, the rest by chance like any other loot.</summary>
        private void DropBossLoot(DungeonFloorBoss boss, Vector3 place)
        {
            var summary = new StringBuilder();
            int pile = 0;
            float luck = DungeonDayNightCombatMultiplier.GetCombinedDropRateScale() * FantasyMerchant.Hero.HeroStatsAndRingsRules.DropChanceScale();
            foreach (DungeonFloorBoss.Drop drop in boss.Drops)
            {
                if (drop.Chance < 1f && Random.value > drop.Chance * luck)
                {
                    continue;
                }

                SpawnPickup(drop.ItemId, drop.Amount, place + DungeonChestRules.LootOffset(pile++), 0f);
                AppendLootSummary(summary, drop.ItemId, drop.Amount);
            }

            if (summary.Length > 0)
            {
                UIManager.Instance?.ShowPrompt($"{boss.Name}: {summary}");
            }
        }

        public bool TryGrantItemDropsForMonster(
            SimpleEnemy enemy,
            string successPrefix = "Dungeon loot: ",
            string noLootFallback = null,
            bool showNoLootMessage = true)
        {
            if (dropRows == null || dropRows.Count == 0)
            {
                return false;
            }

            string defeatedMonsterType = enemy != null ? enemy.MonsterTypeId : string.Empty;
            bool droppedAny = false;
            StringBuilder lootSummary = new StringBuilder();
            for (int i = 0; i < dropRows.Count; i++)
            {
                DungeonItemDropRow row = dropRows[i];
                if (row == null || row.floor != currentFloor || string.IsNullOrWhiteSpace(row.itemId))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(row.monsterTypeId) &&
                    !string.Equals(row.monsterTypeId, defeatedMonsterType, System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                float clampedRate = Mathf.Clamp01(row.dropRate)
                    * DungeonDayNightCombatMultiplier.GetCombinedDropRateScale()
                    * FantasyMerchant.Hero.HeroStatsAndRingsRules.DropChanceScale();
                if (Random.value > clampedRate)
                {
                    continue;
                }

                int minAmount = Mathf.Max(1, row.minAmount);
                int maxAmount = Mathf.Max(minAmount, row.maxAmount);
                int amount = Random.Range(minAmount, maxAmount + 1);
                SpawnPickup(row.itemId, amount, enemy != null ? enemy.transform.position : Vector3.zero);
                AppendLootSummary(lootSummary, row.itemId, amount);
                droppedAny = true;
            }

            if (droppedAny)
            {
                UIManager.Instance?.ShowPrompt($"{successPrefix}{lootSummary}");
            }
            else if (showNoLootMessage)
            {
                UIManager.Instance?.ShowPrompt(string.IsNullOrWhiteSpace(noLootFallback) ? noLootMessage : noLootFallback);
            }

            return droppedAny;
        }

        /// <summary>
        /// Drops what a chest holds beside it: a few picks from this floor's own monster loot, a common drop more often than a
        /// rare one. The night and the hero's rings do not count here; they reward fighting.
        /// </summary>
        public bool TryDropChestLoot(int floor, Vector3 chest)
        {
            List<DungeonItemDropRow> rows = dropRows?.FindAll(r => r != null && r.floor == floor && !string.IsNullOrWhiteSpace(r.itemId));
            int rolls = DungeonFloorDataCatalog.Load(floor)?.ChestRolls ?? 0;
            if (rows == null || rows.Count == 0 || rolls <= 0)
            {
                return false;
            }

            List<float> weights = rows.ConvertAll(r => Mathf.Clamp01(r.dropRate));
            var found = new SortedDictionary<string, int>(System.StringComparer.Ordinal);
            for (int i = 0; i < rolls; i++)
            {
                int pick = DungeonChestRules.Pick(weights, Random.value);
                if (pick < 0)
                {
                    return false;
                }

                DungeonItemDropRow row = rows[pick];
                int least = Mathf.Max(1, row.minAmount);
                found.TryGetValue(row.itemId, out int already);
                found[row.itemId] = already + Random.Range(least, Mathf.Max(least, row.maxAmount) + 1);
            }

            StringBuilder summary = new StringBuilder();
            int pile = 0;
            foreach (KeyValuePair<string, int> item in found)
            {
                SpawnPickup(item.Key, item.Value, chest + DungeonChestRules.LootOffset(pile++), 0f);
                AppendLootSummary(summary, item.Key, item.Value);
            }

            UIManager.Instance?.ShowPrompt($"Chest: {summary}");
            return true;
        }

        // TEST-ONLY compatibility: kept for existing editor tests/tools.
        // Grants drops directly to inventory (no pickup object required).
        public bool TryGrantItemDropsForCurrentFloor()
        {
            if (inventory == null || dropRows == null || dropRows.Count == 0)
            {
                return false;
            }

            bool droppedAny = false;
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
                droppedAny = true;
            }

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

                string monsterTypeId = cols.Length >= 6 ? cols[5].Trim() : string.Empty;

                loaded.Add(new DungeonItemDropRow
                {
                    floor = Mathf.Max(1, floor),
                    monsterTypeId = monsterTypeId,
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

        private void LoadFloorScalingRows()
        {
            TextAsset source = dungeonFloorScalingCsv != null
                ? dungeonFloorScalingCsv
                : Resources.Load<TextAsset>(dungeonFloorScalingCsvPath);
            if (source == null)
            {
                EnsureDefaultFloorScalingRows();
                return;
            }

            List<DungeonFloorScalingRow> loaded = new List<DungeonFloorScalingRow>();
            string[] lines = source.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 4)
                {
                    continue;
                }

                if (!int.TryParse(cols[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int floor))
                {
                    continue;
                }

                if (!float.TryParse(cols[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float hpMultiplier))
                {
                    hpMultiplier = 1f;
                }

                if (!float.TryParse(cols[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float attackMultiplier))
                {
                    attackMultiplier = 1f;
                }

                if (!int.TryParse(cols[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int monsterCount))
                {
                    monsterCount = 25;
                }

                loaded.Add(new DungeonFloorScalingRow
                {
                    floor = Mathf.Max(1, floor),
                    hpMultiplier = Mathf.Max(0.1f, hpMultiplier),
                    attackMultiplier = Mathf.Max(0.1f, attackMultiplier),
                    monsterCount = Mathf.Max(1, monsterCount)
                });
            }

            floorScalingRows = loaded.Count > 0 ? loaded : new List<DungeonFloorScalingRow>();
            if (floorScalingRows.Count == 0)
            {
                EnsureDefaultFloorScalingRows();
            }
        }

        private void LoadDungeonFloorRows()
        {
            TextAsset source = dungeonFloorsCsv != null
                ? dungeonFloorsCsv
                : Resources.Load<TextAsset>(dungeonFloorsCsvPath);
            if (source == null)
            {
                dungeonFloorRows = new List<DungeonFloorConfigRow>();
                return;
            }

            List<DungeonFloorConfigRow> loaded = new List<DungeonFloorConfigRow>();
            string[] lines = source.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 4)
                {
                    continue;
                }

                if (!int.TryParse(cols[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int floor))
                {
                    continue;
                }

                string prefabName = cols[1].Trim();
                if (!int.TryParse(cols[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int monsterCount))
                {
                    monsterCount = 12;
                }

                if (!int.TryParse(cols[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int rewardGold))
                {
                    rewardGold = clearRewardGold;
                }

                bool skipScaling = true;
                if (cols.Length >= 5)
                {
                    string skipCell = cols[4].Trim();
                    if (skipCell == "0" || skipCell.Equals("false", System.StringComparison.OrdinalIgnoreCase))
                    {
                        skipScaling = false;
                    }
                }

                string monsterTypeCsv = cols.Length >= 6 ? cols[5].Trim() : string.Empty;

                loaded.Add(new DungeonFloorConfigRow
                {
                    floor = Mathf.Max(1, floor),
                    prefabName = prefabName,
                    monsterCount = Mathf.Max(1, monsterCount),
                    clearRewardGold = Mathf.Max(0, rewardGold),
                    skipFloorScaling = skipScaling,
                    monsterTypeId = monsterTypeCsv
                });
            }

            dungeonFloorRows = loaded.Count > 0 ? loaded : new List<DungeonFloorConfigRow>();
        }

        private void EnsureDefaultFloorScalingRows()
        {
            if (floorScalingRows != null && floorScalingRows.Count > 0)
            {
                return;
            }

            floorScalingRows = new List<DungeonFloorScalingRow>
            {
                new DungeonFloorScalingRow { floor = 1, hpMultiplier = 1.0f, attackMultiplier = 1.0f, monsterCount = 25 },
                new DungeonFloorScalingRow { floor = 2, hpMultiplier = 1.25f, attackMultiplier = 1.18f, monsterCount = 25 },
                new DungeonFloorScalingRow { floor = 3, hpMultiplier = 1.55f, attackMultiplier = 1.40f, monsterCount = 25 },
                new DungeonFloorScalingRow { floor = 4, hpMultiplier = 1.90f, attackMultiplier = 1.65f, monsterCount = 25 },
                new DungeonFloorScalingRow { floor = 5, hpMultiplier = 2.30f, attackMultiplier = 1.95f, monsterCount = 25 }
            };
        }

        private bool TryGetFloorScaling(int floor, out DungeonFloorScalingRow row)
        {
            row = null;
            if (floorScalingRows == null || floorScalingRows.Count == 0)
            {
                return false;
            }

            int targetFloor = Mathf.Max(1, floor);
            DungeonFloorScalingRow best = null;
            for (int i = 0; i < floorScalingRows.Count; i++)
            {
                DungeonFloorScalingRow candidate = floorScalingRows[i];
                if (candidate == null)
                {
                    continue;
                }

                if (candidate.floor == targetFloor)
                {
                    row = candidate;
                    return true;
                }

                if (candidate.floor < targetFloor && (best == null || candidate.floor > best.floor))
                {
                    best = candidate;
                }
            }

            row = best;
            return row != null;
        }

        private void EnsureDefaultDropRows()
        {
            if (dropRows != null && dropRows.Count > 0)
            {
                return;
            }

            dropRows = new List<DungeonItemDropRow>
            {
                new DungeonItemDropRow { floor = 1, monsterTypeId = "GENERIC", itemId = "LOOT_HERB", minAmount = 1, maxAmount = 2, dropRate = 0.60f },
                new DungeonItemDropRow { floor = 1, monsterTypeId = "GENERIC", itemId = "LOOT_ORE", minAmount = 1, maxAmount = 1, dropRate = 0.35f },
                new DungeonItemDropRow { floor = 2, monsterTypeId = "GENERIC", itemId = "LOOT_ORE", minAmount = 1, maxAmount = 2, dropRate = 0.60f },
                new DungeonItemDropRow { floor = 2, monsterTypeId = "GENERIC", itemId = "LOOT_CRYSTAL", minAmount = 1, maxAmount = 1, dropRate = 0.25f }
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

            summary.Append(ItemDatabase.GetItemDisplayName(itemId));
            summary.Append(" x");
            summary.Append(amount);
        }

        private void SpawnPickup(string itemId, int amount, Vector3 origin) => SpawnPickup(itemId, amount, origin, dropScatterRadius);

        private void SpawnPickup(string itemId, int amount, Vector3 origin, float scatterRadius)
        {
            GameObject pickupObject = new GameObject($"Drop_{itemId}");
            Vector2 scatter = UnityEngine.Random.insideUnitCircle * Mathf.Max(0f, scatterRadius);
            pickupObject.transform.position = origin + new Vector3(scatter.x, scatter.y, 0f);
            DungeonItemPickup pickup = pickupObject.AddComponent<DungeonItemPickup>();
            if (pickup == null)
            {
                Debug.LogError("[DungeonSystem] Failed to create DungeonItemPickup.");
                Destroy(pickupObject);
                return;
            }
            pickup.Initialize(itemId, amount, inventory);
        }

        private bool TryRollBossHeartDropFromDungeon(SimpleEnemy fallen)
        {
            if (bossHeartManager == null)
            {
                // No scene bakes this manager — GameBootstrapper spawns it at runtime, so the
                // serialized reference is always empty in the Dungeon scene and floor bosses were
                // rolling no heart at all, silently.
                bossHeartManager = Object.FindFirstObjectByType<BossHeartManager>(FindObjectsInactive.Include);
            }

            if (bossHeartManager == null)
            {
                // The raid side logs this; the dungeon side used to fail silently, so there was no way
                // to tell a missing manager apart from an unlucky roll.
                Debug.LogWarning("[Dungeon] BossHeartManager not found — no heart roll.");
                return false;
            }

            int bossTier = Mathf.Clamp(currentFloor, 1, 3);
            string bossId = $"BOSS_T{bossTier}";
            bool granted = bossHeartManager.TryRollAndGrant(
                bossId,
                new DropContext { DungeonFloor = currentFloor, PlayerProxy = playerStats, FellAt = fallen != null ? fallen.transform.position : null },
                "DungeonClear");

            // heart=False is the normal result: the table is 10/8/6%. What this line proves is that the
            // roll happened at all.
            Debug.Log($"[Dungeon] Boss heart roll: boss={bossId} floor={currentFloor} heart={granted}");

            // Only RaidBossEnemy recorded drops, so a heart won in the dungeon never reached the day's
            // "Boss loot" line and the summary looked as if nothing had dropped. Gold is 0 here: the
            // dungeon pays its gold through its own reward path, not this roll.
            BossRaidDailyLootTracker.RecordDrop(granted, 0);
            return granted;
        }

        private void HandleMonsterSpawned(SimpleEnemy enemy)
        {
            if (enemy == null)
            {
                return;
            }

            if (enemy.FloorBoss != null && SceneManager.GetActiveScene().name == DungeonSceneName)
                UI.TrophyBook.BeginBoss(false);

            if (skipFloorScalingForCurrentDungeonEntry)
            {
                return;
            }

            float nightAttackScale = DungeonDayNightCombatMultiplier.GetCombinedAttackScale();
            if (enemy.FloorBoss != null)
            {
                enemy.ApplyAttackMultiplier(nightAttackScale);        // its own numbers are for its floor already
                return;
            }

            if (TryGetFloorScaling(currentFloor, out DungeonFloorScalingRow row))
            {
                enemy.ApplyHpMultiplier(row.hpMultiplier);
                enemy.ApplyAttackMultiplier(row.attackMultiplier * nightAttackScale);
                return;
            }

            enemy.ApplyHpMultiplier(GetEnemyHPMultiplier());
            enemy.ApplyAttackMultiplier(GetEnemyAttackMultiplier() * nightAttackScale);
        }

        private float GetEnemyHPMultiplier()
        {
            float phaseMultiplier = GamePhaseManager.Current switch
            {
                GamePhase.Phase1 => 0.3f,
                GamePhase.Phase2 => 0.7f,
                _ => 1f
            };

            float floorMultiplier = 1f + (Mathf.Max(1, currentFloor) - 1) * 0.22f;
            return phaseMultiplier * floorMultiplier;
        }

        private float GetEnemyAttackMultiplier()
        {
            float phaseMultiplier = GamePhaseManager.Current switch
            {
                GamePhase.Phase1 => 0.5f,
                GamePhase.Phase2 => 0.8f,
                _ => 1f
            };

            float floorMultiplier = 1f + (Mathf.Max(1, currentFloor) - 1) * 0.18f;
            return phaseMultiplier * floorMultiplier;
        }

        private void ResolveSystemsIfNeeded()
        {
            if (inventory == null)
            {
                inventory = InventorySystem.Instance;
                if (inventory == null)
                {
                    InventorySystem[] inventories = UnityEngine.Object.FindObjectsByType<InventorySystem>(FindObjectsSortMode.None);
                    if (inventories.Length > 0)
                    {
                        inventory = inventories[0];
                    }
                }
            }

            if (ledger == null)
            {
                ledger = LedgerSystem.Instance;
                if (ledger == null)
                {
                    LedgerSystem[] ledgers = UnityEngine.Object.FindObjectsByType<LedgerSystem>(FindObjectsSortMode.None);
                    if (ledgers.Length > 0)
                    {
                        ledger = ledgers[0];
                    }
                }
            }
        }
    }
}
