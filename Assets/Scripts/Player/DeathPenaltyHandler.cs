using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Player
{
    /// <summary>
    /// Lightweight HP=0 flow: freeze input, confirm panel, gold penalty, warp home, partial HP restore.
    /// Does not trigger sleep or full game over.
    /// </summary>
    public sealed class DeathPenaltyHandler : MonoBehaviour
    {
        public static DeathPenaltyHandler Instance { get; private set; }

        public static bool IsDeathFlowActive => Instance != null && Instance.deathFlowActive;

        /// <summary>PlayMode tests: skip <see cref="SceneManager.LoadScene"/> so harness objects are not destroyed.</summary>
        public static bool BlockSceneLoadForTests;

        public static void ResetFlowForTests()
        {
            if (Instance == null)
            {
                DeathPenaltyPanel.Ensure().Hide();
                return;
            }

            Instance.deathFlowActive = false;
            Instance.activeStats = null;
            Instance.UnfreezePlayer();
            DeathPenaltyPanel.Ensure().Hide();
        }

        [SerializeField] private string mainSceneName = "Main";
        [SerializeField] private string houseSpawnTag = "HouseSpawn";
        [SerializeField, Range(0.01f, 0.25f)] private float goldPenaltyPercent = 0.05f;
        [SerializeField, Min(1)] private int goldPenaltyCap = 50;
        [SerializeField, Range(0.1f, 1f)] private float partialHpRestorePercent = 0.35f;

        private bool deathFlowActive;
        private PlayerStats activeStats;
        private PlayerController frozenController;
        private PlayerCombat frozenCombat;
        private bool frozenCombatWasEnabled = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(DeathPenaltyHandler));
            DontDestroyOnLoad(host);
            host.AddComponent<DeathPenaltyHandler>();
        }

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

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>Called from <see cref="PlayerStats"/> when HP reaches zero.</summary>
        public static void NotifyHpDepleted(PlayerStats stats)
        {
            if (stats == null || !Application.isPlaying)
            {
                return;
            }

            if (Instance == null)
            {
                EnsureRuntime();
            }

            Instance?.HandleHpDepleted(stats);
        }

        public static int CalculatePenaltyAmount(int currentGold, float percent, int cap)
        {
            if (currentGold <= 0)
            {
                return 0;
            }

            int fromPercent = Mathf.Max(1, Mathf.RoundToInt(currentGold * Mathf.Clamp01(percent)));
            return Mathf.Min(Mathf.Max(1, cap), fromPercent);
        }

        private void HandleHpDepleted(PlayerStats stats)
        {
            if (deathFlowActive || stats == null)
            {
                return;
            }

            deathFlowActive = true;
            activeStats = stats;
            PlayerStats.SetRuntimeInstance(stats);
            FreezePlayer(stats);

            int currentGold = LedgerSystem.Instance != null ? LedgerSystem.Instance.Gold : 0;
            int penalty = CalculatePenaltyAmount(currentGold, goldPenaltyPercent, goldPenaltyCap);
            DeathPenaltyPanel.Ensure().Show(penalty, ConfirmReturnHome);
        }

        private void ConfirmReturnHome()
        {
            if (!deathFlowActive)
            {
                return;
            }

            ApplyGoldPenalty();
            EnsureMainSceneAndWarpHome();
            RestorePartialHp();
            DeathPenaltyPanel.Ensure().Hide();
            UnfreezePlayer();
            deathFlowActive = false;
            activeStats = null;
        }

        private void ApplyGoldPenalty()
        {
            // The money is in the haul now, so that is what dying costs. Applied before the gold step
            // because it must happen even when the ledger is missing or the player is broke.
            FantasyMerchant.Combat.Dungeon.DungeonHaulPenaltyBridge.ApplyHaulLoss("You went down");

            LedgerSystem ledger = LedgerSystem.Instance;
            if (ledger == null)
            {
                return;
            }

            int penalty = CalculatePenaltyAmount(ledger.Gold, goldPenaltyPercent, goldPenaltyCap);
            if (penalty <= 0)
            {
                return;
            }

            int affordable = Mathf.Min(penalty, Mathf.Max(0, ledger.Gold));
            if (affordable > 0)
            {
                ledger.TryRecordExpense("DeathPenalty", affordable);
            }
        }

        private void EnsureMainSceneAndWarpHome()
        {
            if (!BlockSceneLoadForTests
                && !string.Equals(SceneManager.GetActiveScene().name, mainSceneName, StringComparison.OrdinalIgnoreCase)
                && Application.CanStreamedLevelBeLoaded(mainSceneName))
            {
                SceneManager.LoadScene(mainSceneName);
            }

            activeStats = PlayerStats.Instance != null
                ? PlayerStats.Instance
                : UnityEngine.Object.FindFirstObjectByType<PlayerStats>();
            WarpPlayerToHouseSpawn();
        }

        private void WarpPlayerToHouseSpawn()
        {
            PlayerStats stats = activeStats != null ? activeStats : PlayerStats.Instance;
            if (stats == null)
            {
                return;
            }

            GameObject spawn = null;
            if (!string.IsNullOrWhiteSpace(houseSpawnTag))
            {
                try
                {
                    spawn = GameObject.FindGameObjectWithTag(houseSpawnTag);
                }
                catch (UnityException)
                {
                    spawn = null;
                }
            }

            if (spawn == null)
            {
                spawn = GameObject.Find("House");
            }

            if (spawn != null)
            {
                stats.transform.position = spawn.transform.position;
            }
        }

        private void RestorePartialHp()
        {
            PlayerStats stats = PlayerStats.Instance != null
                ? PlayerStats.Instance
                : activeStats;
            if (stats == null)
            {
                return;
            }

            int restoreAmount = Mathf.Max(1, Mathf.RoundToInt(stats.MaxHp * Mathf.Clamp01(partialHpRestorePercent)));
            stats.Heal(restoreAmount);
        }

        private void FreezePlayer(PlayerStats stats)
        {
            if (stats == null)
            {
                return;
            }

            frozenController = stats.GetComponent<PlayerController>();
            frozenCombat = stats.GetComponent<PlayerCombat>();
            if (frozenController != null)
            {
                frozenController.CanMove = false;
            }

            if (frozenCombat != null)
            {
                frozenCombatWasEnabled = frozenCombat.enabled;
                frozenCombat.enabled = false;
            }
        }

        private void UnfreezePlayer()
        {
            if (frozenController != null)
            {
                frozenController.CanMove = true;
            }

            if (frozenCombat != null)
            {
                frozenCombat.enabled = frozenCombatWasEnabled;
            }

            frozenController = null;
            frozenCombat = null;
        }
    }
}
