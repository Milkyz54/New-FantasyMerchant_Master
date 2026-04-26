using FantasyMerchant.Core;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using System;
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

        private ILedgerSystem ledger;
        private CityBuildingSystem city;
        private RaidWaveConfig activeWave;
        private RaidBossEnemy activeBoss;
        private float warningTimer;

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

            if (timeSystem != null)
            {
                timeSystem.OnHourChanged -= HandleHourChanged;
                timeSystem.OnHourChanged += HandleHourChanged;
            }
        }

        private void OnDestroy()
        {
            if (timeSystem != null)
            {
                timeSystem.OnHourChanged -= HandleHourChanged;
            }
        }

        private void Update()
        {
            if (State == RaidState.Warning)
            {
                TickWarning(Time.deltaTime);
            }
        }

        public void TickWarning(float deltaTime)
        {
            if (State != RaidState.Warning)
            {
                return;
            }

            warningTimer -= deltaTime;
            if (warningTimer <= 0f)
            {
                if (softIntroRaidMode && !allowRaidActivationDuringSoftIntro)
                {
                    alertUI?.ShowSoftIntroResolved();
                    UIManager.Instance?.ShowGlobalStatus("Raid scouts spotted. No attack yet - prepare defenses.");
                    State = RaidState.Idle;
                    activeWave = null;
                    return;
                }

                ActivateRaid();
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
            if (State == RaidState.Warning || State == RaidState.Active)
            {
                return;
            }

            RaidWaveConfig wave = raidWaves.Find(w => w.raidHour == hour);
            if (wave != null)
            {
                StartWarning(wave);
            }
        }

        private void StartWarning(RaidWaveConfig wave)
        {
            activeWave = wave;
            State = RaidState.Warning;
            warningTimer = Mathf.Max(0f, wave.warningSeconds);
            alertUI?.ShowWarning(wave.warningSeconds);
            UIManager.Instance?.ShowGlobalStatus($"Raid warning: {wave.bossId} incoming soon.");
        }

        private void ActivateRaid()
        {
            if (activeWave == null)
            {
                State = RaidState.Idle;
                return;
            }

            if (citySpawnPoint == null)
            {
                var spawn = new GameObject("RaidSpawnPoint");
                spawn.transform.position = transform.position;
                citySpawnPoint = spawn.transform;
            }

            State = RaidState.Active;
            if (activeWave.bossPrefab != null)
            {
                activeBoss = Instantiate(activeWave.bossPrefab, citySpawnPoint.position, Quaternion.identity);
            }
            else
            {
                // Runtime fallback keeps raid flow alive even when prefab wiring is incomplete.
                var bossObj = new GameObject($"RaidBoss_{activeWave.bossId}");
                bossObj.transform.position = citySpawnPoint.position;
                activeBoss = bossObj.AddComponent<RaidBossEnemy>();
            }

            activeBoss.OnDefeated += OnBossDefeated;
            activeBoss.OnCityReached += OnBossReachedCity;
        }

        private void OnBossDefeated()
        {
            OnRaidCleared();
        }

        private void OnBossReachedCity(GameObject building)
        {
            defenseSystem?.DamageBuilding(building);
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
