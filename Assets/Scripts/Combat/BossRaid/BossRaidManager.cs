using FantasyMerchant.Core;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    public class BossRaidManager : MonoBehaviour
    {
        public enum RaidState
        {
            Idle,
            Warning,
            Active,
            Cleared,
            Failed
        }

        [Serializable]
        public class RaidWaveConfig
        {
            public string bossId;
            public int raidHour;
            public float warningSeconds = 60f;
            public int goldReward;
            public RaidBossEnemy bossPrefab;
        }

        [SerializeField] private string bossEventTablePath = "Data/BossEventTable";
        [SerializeField] private TextAsset bossEventTableCsv;
        [SerializeField] private TimeSystem timeSystem;
        [SerializeField] private CityDefenseSystem defenseSystem;
        [SerializeField] private RaidAlertUI alertUI;
        [SerializeField] private Transform citySpawnPoint;
        [SerializeField] private List<RaidWaveConfig> raidWaves = new List<RaidWaveConfig>();
        [SerializeField] private bool softIntroRaidMode;
        [SerializeField] private bool allowRaidActivationDuringSoftIntro;
        [SerializeField] private bool phase3Only;
        [SerializeField] private string raidBossPrefabResourcesSubfolder = "Prefabs";
        private bool forceRaidBypassSoftIntro;

        /// <summary>V9 R8 §8.2 — active raid window (TARGET 100–150 s; owner measures time-to-kill). Was 1,200.
        /// Counted with Time.deltaTime (real seconds, pauses with Time.timeScale = 0), not with the game clock.</summary>
        public const float RaidActiveDurationSeconds = 120f;
        private const float FiveMinuteWarningSeconds = 300f;
        private bool buildingDestroyedThisRaid;
        private bool raidClearPaidThisRaid;
        private float raidTimeRemaining;
        private bool raidFiveMinuteWarningIssued;

        private ILedgerSystem ledger;
        private CityBuildingSystem city;
        private RaidWaveConfig activeWave;
        private RaidBossEnemy activeBoss;
        private Coroutine raidRoutine;
        private bool raidScheduleActive;
        private Action<GamePhase> phaseChangedHandler;

        public RaidState State { get; private set; } = RaidState.Idle;
        public int LoadedWaveCount => raidWaves.Count;
        public bool HasActiveBoss => activeBoss != null;

        public float GetRaidTimeRemainingForPersistence()
        {
            return State == RaidState.Active ? Mathf.Max(0f, raidTimeRemaining) : 0f;
        }

        /// <summary>Called after <see cref="AbortRaidStateForPersistence"/> on load so stale countdown state is cleared.</summary>
        public void ClearRaidTimerAfterPersistenceAbort()
        {
            StopRaidCountdownFields();
        }

        /// <summary>EditMode tests: simulates active raid countdown without spawning a boss.</summary>
        public void EditModeTests_SetActiveRaidCountdown(float remainingSeconds)
        {
            State = RaidState.Active;
            raidTimeRemaining = Mathf.Max(0f, remainingSeconds);
            raidFiveMinuteWarningIssued = false;
        }

        public float EditModeTests_GetRaidTimeRemaining() => raidTimeRemaining;

        public bool EditModeTests_GetFiveMinuteWarningIssued() => raidFiveMinuteWarningIssued;

        /// <summary>EditMode tests: advances the active-raid countdown (same logic as runtime <see cref="Update"/>).</summary>
        public void EditModeTests_AdvanceRaidCountdown(float deltaSeconds)
        {
            TickRaidCountdown(deltaSeconds);
        }

        public void Initialize(ILedgerSystem ledgerSystem, CityBuildingSystem cityBuildingSystem, TimeSystem sharedTimeSystem = null)
        {
            ledger = ledgerSystem;
            city = cityBuildingSystem;
            if (sharedTimeSystem != null)
            {
                timeSystem = sharedTimeSystem;
            }

            WireRaidSceneReferencesIfMissing();
            LoadWavesFromCsv();
        }

        private void WireRaidSceneReferencesIfMissing()
        {
            if (defenseSystem == null)
            {
                CityDefenseSystem[] defenses = FindObjectsByType<CityDefenseSystem>(
                    FindObjectsInactive.Include,
                    FindObjectsSortMode.None);
                for (int i = 0; i < defenses.Length; i++)
                {
                    CityDefenseSystem candidate = defenses[i];
                    if (candidate != null && candidate.gameObject.name == "CityDefenseSystem")
                    {
                        defenseSystem = candidate;
                        break;
                    }
                }

                if (defenseSystem == null && defenses.Length > 0)
                {
                    defenseSystem = defenses[0];
                }
            }

            if (citySpawnPoint == null)
            {
                GameObject spawnGo = GameObject.Find("RaidSpawnPoint");
                if (spawnGo != null)
                {
                    citySpawnPoint = spawnGo.transform;
                }
            }

            if (alertUI == null)
            {
                RaidAlertUI[] alerts = FindObjectsByType<RaidAlertUI>(
                    FindObjectsInactive.Include,
                    FindObjectsSortMode.None);
                for (int i = 0; i < alerts.Length; i++)
                {
                    RaidAlertUI candidate = alerts[i];
                    if (candidate != null && candidate.gameObject.name == "RaidAlertUI")
                    {
                        alertUI = candidate;
                        break;
                    }
                }

                if (alertUI == null && alerts.Length > 0)
                {
                    alertUI = alerts[0];
                }
            }
        }

        private void Start()
        {
            phaseChangedHandler = p =>
            {
                if (!phase3Only || p == GamePhase.Phase3)
                {
                    ActivateRaidSchedule();
                }
            };
            GamePhaseManager.OnPhaseChanged += phaseChangedHandler;
            if (!phase3Only || GamePhaseManager.Current >= GamePhase.Phase3)
            {
                ActivateRaidSchedule();
            }
        }

        private void OnDestroy()
        {
            DeactivateRaidSchedule();
            if (phaseChangedHandler != null)
            {
                GamePhaseManager.OnPhaseChanged -= phaseChangedHandler;
            }
        }

        private void Update()
        {
            TickRaidCountdown(Time.deltaTime);
        }

        private void StopRaidCountdownFields()
        {
            raidTimeRemaining = 0f;
            raidFiveMinuteWarningIssued = false;
        }

        private void TickRaidCountdown(float deltaSeconds)
        {
            if (State != RaidState.Active || deltaSeconds <= 0f)
            {
                return;
            }

            raidTimeRemaining -= deltaSeconds;
            // V9 R8: a 120 s raid would show "5 minutes left" at once — only warn when the raid is longer than 5 min.
            if (!raidFiveMinuteWarningIssued && RaidActiveDurationSeconds > FiveMinuteWarningSeconds && raidTimeRemaining <= FiveMinuteWarningSeconds)
            {
                raidFiveMinuteWarningIssued = true;
                UIManager.Instance?.ShowGlobalStatus("The boss returns to its lair in 5 minutes!");
            }

            if (raidTimeRemaining > 0f)
            {
                return;
            }

            raidTimeRemaining = 0f;
            UIManager.Instance?.ShowGlobalStatus("The boss has gone back to its lair. The raid is over, with no reward.");
            AbortRaidStateForPersistence();
            StopRaidCountdownFields();
        }

        // TEST-ONLY: immediate raid clear shortcut for manual validation.
        public void ForceClearActiveRaid()
        {
            if (State != RaidState.Active || activeWave == null)
            {
                return;
            }

            OnRaidCleared();
        }

        /// <summary>Save/load Option B: drop in-flight raid with no rewards (warning or active).</summary>
        public void AbortRaidStateForPersistence()
        {
            if (raidRoutine != null)
            {
                StopCoroutine(raidRoutine);
                raidRoutine = null;
            }

            CleanupActiveBoss(destroyBossIfStillPresent: true);
            BossRaidCommerceSpawnBridge.ForgetPendingSpawn();
            BossRaidWarningCountdownHost.Cancel();
            BossRaidCommerceAlertPanel.Close();
            activeWave = null;
            State = RaidState.Idle;
            forceRaidBypassSoftIntro = false;
            alertUI?.SetRaidPresentationActive(false);
        }

        [ContextMenu("Force Start Raid")]
        public void ForceStartRaid()
        {
            WireRaidSceneReferencesIfMissing();
            if (raidWaves == null || raidWaves.Count == 0)
            {
                Debug.LogError("No raid waves configured!");
                return;
            }

            if (State == RaidState.Warning || State == RaidState.Active)
            {
                Debug.LogWarning("[BossRaidManager] ForceStartRaid ignored: raid already in progress.");
                return;
            }

            forceRaidBypassSoftIntro = true;
            StartRaidCoroutine(raidWaves[0]);
            Debug.Log("Force started raid for testing");
        }

        public bool IsReady()
        {
            return ledger != null && city != null;
        }

        private void HandleHourChanged(int hour)
        {
            if (!raidScheduleActive || State == RaidState.Warning || State == RaidState.Active)
            {
                return;
            }

            RaidWaveConfig wave = raidWaves.Find(w => w.raidHour == hour);
            if (wave != null)
            {
                StartRaidCoroutine(wave);
            }
        }

        private void StartRaidCoroutine(RaidWaveConfig wave)
        {
            if (raidRoutine != null)
            {
                StopCoroutine(raidRoutine);
            }

            raidRoutine = StartCoroutine(RaidCoroutine(wave));
        }

        private IEnumerator RaidCoroutine(RaidWaveConfig wave)
        {
            StopRaidCountdownFields();
            activeWave = wave;
            State = RaidState.Warning;
            if (BossRaidAlertUiGuard.TryShowWarning(alertUI, wave.warningSeconds, out RaidAlertUI resolvedWarning))
            {
                alertUI = resolvedWarning;
            }
            UIManager.Instance?.ShowGlobalStatus($"Raid warning: {NameOf(wave)} incoming soon.");

            // The board shows in every scene and counts the seconds; the status line keeps a written trace of the same.
            BossRaidWarningCountdownHost.Schedule(NameOf(wave), wave.warningSeconds);
            BossRaidCommerceAlertPanel.Warn(BossOf(wave), wave.warningSeconds);
            BossRaidDontDestroyOnLoadBridge.EnsurePinnedForRaid();
            yield return new WaitForSeconds(Mathf.Max(0f, wave.warningSeconds));

            bool bypassSoftIntro = forceRaidBypassSoftIntro;
            forceRaidBypassSoftIntro = false;
            if (softIntroRaidMode && !allowRaidActivationDuringSoftIntro && !bypassSoftIntro)
            {
                BossRaidAlertUiGuard.TryShowSoftIntroResolved(alertUI, out alertUI);
                BossRaidCommerceAlertPanel.CallOff();
                UIManager.Instance?.ShowGlobalStatus("Raid scouts spotted. No attack yet - prepare defenses.");
                State = RaidState.Idle;
                activeWave = null;
                raidRoutine = null;
                StopRaidCountdownFields();
                BossRaidAlertUiGuard.TrySetRaidPresentationActive(alertUI, false);
                yield break;
            }

            if (activeWave == null)
            {
                State = RaidState.Idle;
                raidRoutine = null;
                StopRaidCountdownFields();
                BossRaidAlertUiGuard.TrySetRaidPresentationActive(alertUI, false);
                yield break;
            }

            if (!BossRaidCommerceSpawnRules.CanStartActiveRaid(activeWave.bossPrefab))
            {
                State = RaidState.Failed;
                UIManager.Instance?.ShowGlobalStatus("Raid start failed: boss prefab missing.");
                raidRoutine = null;
                StopRaidCountdownFields();
                BossRaidAlertUiGuard.TrySetRaidPresentationActive(alertUI, false);
                yield break;
            }

            State = RaidState.Active;
            raidTimeRemaining = RaidActiveDurationSeconds;
            UI.TrophyBook.BeginBoss(true);
            raidFiveMinuteWarningIssued = false;
            buildingDestroyedThisRaid = false; // V9 R8 §8.3: per-raid flags
            raidClearPaidThisRaid = false;
            activeBoss = BossRaidCommerceSpawnBridge.SpawnBossOrDefer(activeWave.bossPrefab, citySpawnPoint);
            if (activeBoss != null)
            {
                TryAssignRaidBossTargetsFromScene(activeBoss);
                activeBoss.OnDefeated += OnBossDefeated;
                activeBoss.OnCityStructureDestroyed += OnCityStructureRuined;
            }
            else
            {
                BossRaidCommerceSpawnBridge.BindDeferredSpawn(this, activeWave.bossPrefab);
            }

            BossRaidCommerceAlertPanel.Arrive(BossOf(activeWave));

            BossRaidAlertUiGuard.TryShowRaidStartFlash(alertUI, out alertUI);
            raidRoutine = null;
        }

        /// <summary>Who really comes: the wave's own name may be only the name of its prefab.</summary>
        private static string BossOf(RaidWaveConfig wave) => wave.bossPrefab != null && !string.IsNullOrWhiteSpace(wave.bossPrefab.BossId) ? wave.bossPrefab.BossId : wave.bossId;

        private static string NameOf(RaidWaveConfig wave) => World.WorldArtCatalog.RaidBossName(BossOf(wave));

        internal void CompleteDeferredSpawn(RaidBossEnemy boss)
        {
            activeBoss = boss;
            if (activeBoss == null)
            {
                return;
            }

            TryAssignRaidBossTargetsFromScene(activeBoss);
            activeBoss.OnDefeated += OnBossDefeated;
            activeBoss.OnCityStructureDestroyed += OnCityStructureRuined;
        }

        internal void TryCommerceRespawnIfMissing()
        {
            if (State != RaidState.Active || activeBoss != null || activeWave?.bossPrefab == null)
            {
                return;
            }

            activeBoss = BossRaidCommerceSpawnBridge.SpawnBossOrDefer(activeWave.bossPrefab, citySpawnPoint);
            if (activeBoss != null)
            {
                TryAssignRaidBossTargetsFromScene(activeBoss);
                activeBoss.OnDefeated += OnBossDefeated;
                activeBoss.OnCityStructureDestroyed += OnCityStructureRuined;
                return;
            }

            BossRaidCommerceSpawnBridge.BindDeferredSpawn(this, activeWave.bossPrefab);
        }

        private static void TryAssignRaidBossTargetsFromScene(RaidBossEnemy boss)
        {
            if (boss == null)
            {
                return;
            }

            CityBuilding[] found = FindObjectsByType<CityBuilding>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (found == null || found.Length == 0)
            {
                return;
            }

            FieldInfo field = typeof(RaidBossEnemy).GetField(
                "targetBuildings",
                BindingFlags.NonPublic | BindingFlags.Instance);
            field?.SetValue(boss, found);
        }

        public void TickWarning(float deltaTime)
        {
            // Warning timing runs inside RaidCoroutine for Step 8 soft intro.
        }

        private void OnBossDefeated()
        {
            UI.TrophyBook.Defended();
            OnRaidCleared();
        }

        /// <summary>
        /// V9 R9 Q30 (owner): a ruined building no longer ends the raid. The raid ends only when the boss dies
        /// (BossDrop + heart roll in RaidBossEnemy.Defeat → OnRaidCleared) or when the 120 s window runs out
        /// (TickRaidCountdown → no reward). A ruin only marks the raid so RaidClear (+20) is not paid.
        /// The boss keeps sieging the same (nearest) building — AI/targeting unchanged.
        /// </summary>
        private void OnCityStructureRuined(GameObject building)
        {
            bool firstRuin = !buildingDestroyedThisRaid;
            buildingDestroyedThisRaid = true; // V9 R8 §8.3 — same event every ruin goes through (ApplyRaidDamage → OnCityStructureDestroyed)
            if (firstRuin)
            {
                string label = building == null ? "building" : !building.TryGetComponent(out CityBuilding hit) ? building.name
                    : CityRaidDurabilityHudRules.Plain(BuildingDataCatalog.GetBuildingDisplayName(hit.BuildingId));
                UIManager.Instance?.ShowGlobalStatus($"City ruined: {label} — no raid-clear bonus. Defeat the boss before time runs out!");
            }
        }

        private void OnRaidCleared()
        {
            StopRaidCountdownFields();
            State = RaidState.Cleared;
            if (activeWave != null && !raidClearPaidThisRaid)
            {
                // V9 R8 §8.3: RaidClear bonus only when the boss died and no building was destroyed; paid once per raid.
                int clearGold = BossRaidRewardRules.ResolveRaidClearGold(activeWave.goldReward, buildingDestroyedThisRaid);
                raidClearPaidThisRaid = true;
                if (clearGold > 0)
                {
                    ledger?.RecordIncome("RaidClear", clearGold);
                }
            }

            if (BossRaidAlertUiGuard.TryShowVictory(alertUI, out RaidAlertUI resolvedAlert))
            {
                alertUI = resolvedAlert;
            }

            CleanupActiveBoss(destroyBossIfStillPresent: true);
            State = RaidState.Idle;
            BossRaidAlertUiGuard.TrySetRaidPresentationActive(alertUI, false);
        }

        private void CleanupActiveBoss(bool destroyBossIfStillPresent = false)
        {
            if (activeBoss == null)
            {
                return;
            }

            activeBoss.OnDefeated -= OnBossDefeated;
            activeBoss.OnCityStructureDestroyed -= OnCityStructureRuined;
            RaidBossEnemy boss = activeBoss;
            activeBoss = null;
            activeWave = null;
            if (destroyBossIfStillPresent && boss != null)
            {
                Destroy(boss.gameObject);
            }
        }

        private void ActivateRaidSchedule()
        {
            if (raidScheduleActive || timeSystem == null)
            {
                return;
            }

            raidScheduleActive = true;
            timeSystem.OnHourChanged -= HandleHourChanged;
            timeSystem.OnHourChanged += HandleHourChanged;
        }

        private void DeactivateRaidSchedule()
        {
            if (!raidScheduleActive)
            {
                return;
            }

            raidScheduleActive = false;
            if (timeSystem != null)
            {
                timeSystem.OnHourChanged -= HandleHourChanged;
            }
        }

        private void LoadWavesFromCsv()
        {
            raidWaves.Clear();
            TextAsset csv = bossEventTableCsv != null ? bossEventTableCsv : Resources.Load<TextAsset>(bossEventTablePath);
            if (csv == null)
            {
                return;
            }

            string[] lines = csv.text.Split('\n');
            if (lines.Length == 0)
            {
                return;
            }

            string header = lines[0].Trim();
            bool newWaveFormat = header.IndexOf("wave_id", StringComparison.OrdinalIgnoreCase) >= 0
                && header.IndexOf("boss_prefab", StringComparison.OrdinalIgnoreCase) >= 0;

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (newWaveFormat)
                {
                    if (cols.Length < 4)
                    {
                        continue;
                    }

                    string waveId = cols[0].Trim();
                    if (!int.TryParse(cols[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int raidHour))
                    {
                        continue;
                    }

                    if (!float.TryParse(cols[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float warningSeconds))
                    {
                        warningSeconds = 60f;
                    }

                    string prefabName = cols[3].Trim();
                    int goldReward = BossRaidRewardRules.DefaultRaidClearGold; // V9 R8: was 100
                    if (cols.Length >= 5 && int.TryParse(cols[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedGold))
                    {
                        goldReward = parsedGold;
                    }

                    RaidBossEnemy bossPrefab = ResolveRaidBossPrefab(prefabName);
                    raidWaves.Add(new RaidWaveConfig
                    {
                        bossId = waveId,
                        raidHour = raidHour,
                        warningSeconds = warningSeconds,
                        goldReward = goldReward,
                        bossPrefab = bossPrefab
                    });
                }
                else
                {
                    if (cols.Length < 3)
                    {
                        continue;
                    }

                    string bossId = cols[0].Trim();
                    if (!int.TryParse(cols[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int raidHour))
                    {
                        continue;
                    }

                    if (!float.TryParse(cols[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float warningSeconds))
                    {
                        warningSeconds = 60f;
                    }

                    int goldReward = BossRaidRewardRules.DefaultRaidClearGold; // V9 R8: was 100
                    if (cols.Length >= 4)
                    {
                        if (int.TryParse(cols[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedReward))
                        {
                            goldReward = parsedReward;
                        }
                    }

                    raidWaves.Add(new RaidWaveConfig
                    {
                        bossId = bossId,
                        raidHour = raidHour,
                        warningSeconds = warningSeconds,
                        goldReward = goldReward
                    });
                }
            }
        }

        private RaidBossEnemy ResolveRaidBossPrefab(string prefabName)
        {
            if (string.IsNullOrWhiteSpace(prefabName))
            {
                return null;
            }

            string folder = string.IsNullOrWhiteSpace(raidBossPrefabResourcesSubfolder)
                ? "Prefabs"
                : raidBossPrefabResourcesSubfolder.Trim().Trim('/');
            GameObject asset = Resources.Load<GameObject>($"{folder}/{prefabName}");
            return asset != null ? asset.GetComponent<RaidBossEnemy>() : null;
        }
    }
}
