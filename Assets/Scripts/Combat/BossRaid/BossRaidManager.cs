using FantasyMerchant.Core;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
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
        [SerializeField] private bool softIntroRaidMode = true;
        [SerializeField] private bool allowRaidActivationDuringSoftIntro;
        [SerializeField] private bool phase3Only = true;

        private ILedgerSystem ledger;
        private CityBuildingSystem city;
        private RaidWaveConfig activeWave;
        private RaidBossEnemy activeBoss;
        private Coroutine raidRoutine;
        private bool raidScheduleActive;
        private Action<GamePhase> phaseChangedHandler;

        public RaidState State { get; private set; } = RaidState.Idle;
        public int LoadedWaveCount => raidWaves.Count;

        public void Initialize(ILedgerSystem ledgerSystem, CityBuildingSystem cityBuildingSystem, TimeSystem sharedTimeSystem = null)
        {
            ledger = ledgerSystem;
            city = cityBuildingSystem;
            if (sharedTimeSystem != null)
            {
                timeSystem = sharedTimeSystem;
            }

            LoadWavesFromCsv();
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

        public void ForceClearActiveRaid()
        {
            if (State != RaidState.Active || activeWave == null)
            {
                return;
            }

            OnRaidCleared();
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
            activeWave = wave;
            State = RaidState.Warning;
            alertUI?.ShowWarning(wave.warningSeconds);
            UIManager.Instance?.ShowGlobalStatus($"Raid warning: {wave.bossId} incoming soon.");
            yield return new WaitForSeconds(Mathf.Max(0f, wave.warningSeconds));

            if (softIntroRaidMode && !allowRaidActivationDuringSoftIntro)
            {
                alertUI?.ShowSoftIntroResolved();
                UIManager.Instance?.ShowGlobalStatus("Raid scouts spotted. No attack yet - prepare defenses.");
                State = RaidState.Idle;
                activeWave = null;
                raidRoutine = null;
                yield break;
            }

            if (activeWave == null)
            {
                State = RaidState.Idle;
                raidRoutine = null;
                yield break;
            }

            if (citySpawnPoint == null || activeWave.bossPrefab == null)
            {
                State = RaidState.Failed;
                UIManager.Instance?.ShowGlobalStatus("Raid start failed: spawn point or boss prefab missing.");
                raidRoutine = null;
                yield break;
            }

            State = RaidState.Active;
            activeBoss = Instantiate(activeWave.bossPrefab, citySpawnPoint.position, Quaternion.identity);
            alertUI?.ShowRaidStartFlash();
            activeBoss.OnDefeated += OnBossDefeated;
            activeBoss.OnCityReached += OnBossReachedCity;
            raidRoutine = null;
        }

        public void TickWarning(float deltaTime)
        {
            // Warning timing runs inside RaidCoroutine for Step 8 soft intro.
        }

        private void OnBossDefeated()
        {
            OnRaidCleared();
        }

        private void OnBossReachedCity(GameObject building)
        {
            defenseSystem?.DamageBuilding(building);
            State = RaidState.Failed;
            UIManager.Instance?.ShowGlobalStatus($"Raid hit city at {building?.name ?? "UnknownBuilding"}");
            CleanupActiveBoss();
            State = RaidState.Idle;
        }

        private void OnRaidCleared()
        {
            State = RaidState.Cleared;
            if (activeWave != null)
            {
                ledger?.RecordIncome("RaidClear", activeWave.goldReward);
            }

            alertUI?.ShowVictory();
            CleanupActiveBoss();
            State = RaidState.Idle;
        }

        private void CleanupActiveBoss()
        {
            if (activeBoss == null)
            {
                return;
            }

            activeBoss.OnDefeated -= OnBossDefeated;
            activeBoss.OnCityReached -= OnBossReachedCity;
            activeBoss = null;
            activeWave = null;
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
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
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

                int goldReward = 100;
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
}
