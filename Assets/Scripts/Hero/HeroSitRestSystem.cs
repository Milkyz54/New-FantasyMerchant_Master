using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Press Z to sit-rest: +stamina on interval · interrupt on damage (HS4).</summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-50)]
    public sealed class HeroSitRestSystem : MonoBehaviour
    {
        public static HeroSitRestSystem Instance { get; private set; }
        public static event System.Action<bool> OnSitStateChanged;

        [SerializeField] private KeyCode sitKey = KeyCode.Z;

        private bool isSitting;
        private float tickAccumulator;
        private float trackedHp;
        private PlayerController boundController;

        public bool IsSitting => isSitting;

        public static void ClearInstanceForTests()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnEnable()
        {
            PlayerStats.OnHpChanged += HandleHpChanged;
        }

        private void OnDisable()
        {
            PlayerStats.OnHpChanged -= HandleHpChanged;
            StopSitRest();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (!FantasyMerchant.UI.ShortcutKeys.Down(sitKey))
            {
                if (isSitting)
                {
                    TickSitRest(Time.deltaTime);
                }

                return;
            }

            if (isSitting)
            {
                StopSitRest();
                return;
            }

            if (!HeroSitRestRules.CanStartSitRest())
            {
                ShowBlockedPrompt();
                return;
            }

            PlayerStats stats = PlayerStats.Instance;
            if (stats == null)
            {
                return;
            }

            StartSitRest(stats);
        }

        private static void ShowBlockedPrompt()
        {
            if (HeroSwapContextRules.IsInDungeonScene())
            {
                UIManager.Instance?.ShowPrompt("Cannot rest in the dungeon. (Z = sit on Main)");
                return;
            }

            if (HeroSwapContextRules.IsInCombat())
            {
                UIManager.Instance?.ShowPrompt("Cannot rest while enemies are nearby.");
            }
        }

        private void StartSitRest(PlayerStats stats)
        {
            isSitting = true;
            tickAccumulator = 0f;
            trackedHp = stats.CurrentHp;
            BindMovementLock(stats);
            OnSitStateChanged?.Invoke(true);
            UIManager.Instance?.ShowPrompt("Sitting — +STA every 5s (press Z to stand)");
        }

        private void StopSitRest()
        {
            if (!isSitting)
            {
                return;
            }

            isSitting = false;
            tickAccumulator = 0f;
            ReleaseMovementLock();
            OnSitStateChanged?.Invoke(false);
        }

        private void TickSitRest(float deltaSeconds)
        {
            PlayerStats stats = PlayerStats.Instance;
            if (stats == null)
            {
                StopSitRest();
                return;
            }

            if (!HeroSitRestRules.CanStartSitRest())
            {
                StopSitRest();
                return;
            }

            if (HeroSitRestRules.TryAdvanceTickTimer(deltaSeconds, ref tickAccumulator, out bool applyTick) && applyTick)
            {
                stats.RestoreStamina(HeroSitRestRules.GetStaminaPerTick());
            }
        }

        private void HandleHpChanged(float hp, float maxHp)
        {
            if (!isSitting)
            {
                trackedHp = hp;
                return;
            }

            if (HeroSitRestRules.ShouldInterruptFromHpChange(trackedHp, hp))
            {
                StopSitRest();
            }

            trackedHp = hp;
        }

        private void BindMovementLock(PlayerStats stats)
        {
            if (stats == null)
            {
                return;
            }

            boundController = stats.GetComponent<PlayerController>();
            if (boundController != null)
            {
                boundController.CanMove = false;
            }
        }

        private void ReleaseMovementLock()
        {
            if (boundController != null)
            {
                boundController.CanMove = true;
                boundController = null;
            }
        }

        /// <summary>EditMode tests.</summary>
        public void ForceStartSitForTests(PlayerStats stats)
        {
            if (stats == null)
            {
                return;
            }

            Instance = this;
            StartSitRest(stats);
        }

        public void ForceTickForTests(float deltaSeconds)
        {
            if (!isSitting)
            {
                return;
            }

            TickSitRest(deltaSeconds);
        }

        public void ForceInterruptForTests()
        {
            StopSitRest();
        }
    }
}
