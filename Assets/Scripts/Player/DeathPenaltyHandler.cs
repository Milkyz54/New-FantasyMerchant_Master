using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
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

        private static PlayerStats bodyLeftBehind;

        /// <summary>
        /// Going home heals the hero, then loads Main, and the old scene lives on to the end of that frame.
        /// The monsters around the body got one more hit in: a point of armor, and deep down a second death.
        /// Nothing to reset: the body goes away with its scene.
        /// </summary>
        public static bool IsBodyLeftBehind(PlayerStats stats) => stats != null && stats == bodyLeftBehind;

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
            bodyLeftBehind = null;
            Instance.pendingPenalty = 0;
            Instance.UnfreezePlayer();
            DeathPenaltyPanel.Ensure().Hide();
        }

        [SerializeField] private string mainSceneName = "Main";
        [SerializeField] private string houseSpawnTag = "HouseSpawn";
        // V9 R8 §7.5: 10 % of carried gold, floor, cap 50 before loans unlock / 200 after (was 5 %, cap 50).
        [SerializeField, Range(0.01f, 0.25f)] private float goldPenaltyPercent = DefaultPenaltyPercent;
        [SerializeField, Min(1)] private int goldPenaltyCap = CapBeforeLoanUnlock;
        [SerializeField, Min(1)] private int goldPenaltyCapAfterLoanUnlock = CapAfterLoanUnlock;

        public const float DefaultPenaltyPercent = 0.10f;
        public const int CapBeforeLoanUnlock = 50;
        public const int CapAfterLoanUnlock = 200;

        /// <summary>Penalty fixed when HP hits 0 (shown on the panel) and charged once on confirm.</summary>
        private int pendingPenalty;
        [SerializeField, Range(0.1f, 1f)] private float partialHpRestorePercent = 0.35f;

        private bool deathFlowActive;
        private PlayerStats activeStats;
        private PlayerController frozenController;
        private bool frozenControllerWasEnabled = true;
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

        /// <summary>V9 R8 §7.5 — floor(gold × percent), never negative, ≤ cap. (Was round with a minimum of 1.)
        /// Computed in double with a tiny epsilon so 1,500 × 0.10f gives 150, not 149.</summary>
        public static int CalculatePenaltyAmount(int currentGold, float percent, int cap)
        {
            if (currentGold <= 0)
            {
                return 0;
            }

            double raw = currentGold * (double)Mathf.Clamp01(percent);
            int fromPercent = (int)System.Math.Floor(raw + 1e-6);
            return Mathf.Clamp(fromPercent, 0, Mathf.Max(0, cap));
        }

        /// <summary>Loans unlock with Phase 3 (GameBootstrapper.ApplyProgressionLocks: Phase3 &amp;&amp; enableLoanSharkInStep9).</summary>
        public static bool IsLoanUnlocked()
        {
            return GamePhaseManager.Current >= GamePhase.Phase3;
        }

        public static int ResolveCap(bool loanUnlocked, int capBefore = CapBeforeLoanUnlock, int capAfter = CapAfterLoanUnlock)
        {
            return loanUnlocked ? capAfter : capBefore;
        }

        /// <summary>V9 R8 §7.5 — penalty for one death with the current progression.</summary>
        public static int CalculateDeathPenalty(int currentGold, bool loanUnlocked)
        {
            return CalculatePenaltyAmount(currentGold, DefaultPenaltyPercent, ResolveCap(loanUnlocked));
        }

        private int CalculateForCurrentProgression(int gold)
        {
            return CalculatePenaltyAmount(gold, goldPenaltyPercent, ResolveCap(IsLoanUnlocked(), goldPenaltyCap, goldPenaltyCapAfterLoanUnlock));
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
            pendingPenalty = CalculateForCurrentProgression(currentGold); // fixed once per death
            DeathPenaltyPanel.Ensure().Show(pendingPenalty, ConfirmReturnHome);
        }

        private void ConfirmReturnHome()
        {
            if (!deathFlowActive)
            {
                return;
            }

            ApplyGoldPenalty();

            // Healed first: going home loads Main, and only what the hero has before that comes along.
            // Afterwards it healed the body left behind, and a fresh hero woke at full, 100/100.
            RestorePartialHp();
            EnsureMainSceneAndWarpHome();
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

            // V9 R8: charge the amount shown at death exactly once (no recompute, no second charge).
            int penalty = pendingPenalty;
            pendingPenalty = 0;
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
                PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();
                bodyLeftBehind = activeStats;
                FantasyMerchant.Map.SceneCurtain.Drop(() => SceneManager.LoadScene(mainSceneName));

                // LoadScene only completes at the end of the frame, so Main's House and the house
                // interior do not exist yet — resolving the respawn point now would search the scene
                // the player just died in. SceneDeferredInvoke cannot carry this across the load: its
                // host object lives in the scene being unloaded, so the callback never ran at all.
                DeathRespawnHouseBedRetryHost.Schedule(mainSceneName);
                return;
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

            // Wake up in bed inside the house (owner decision, 2026-11-29). Falls through to the old
            // exterior lookup when the house interior is not available.
            GameObject houseOnMain = GameObject.Find("House");
            Vector3 returnPosition = houseOnMain != null
                ? houseOnMain.transform.position
                : stats.transform.position;
            if (DeathRespawnHouseBedBridge.TryWakeOnOwnBed(returnPosition))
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

                // CanMove only stops walking. The controller swings too, on the same left click that
                // presses Return Home, so a dead hero hit whatever stood beside him and paid for it.
                frozenControllerWasEnabled = frozenController.enabled;
                frozenController.enabled = false;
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
                frozenController.enabled = frozenControllerWasEnabled;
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
