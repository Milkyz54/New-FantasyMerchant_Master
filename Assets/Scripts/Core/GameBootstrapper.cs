using System;
using FantasyMerchant.City;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Receives <c>SendMessage("Awake")</c> from legacy tooling. Unity does not deliver that message to
    /// <see cref="GameBootstrapper"/>'s lifecycle <c>Awake</c> the same way; this sibling behaviour exposes a
    /// public <c>Awake</c> entry point that forwards into <see cref="GameBootstrapper.RunBootstrapIfNeeded"/>.
    /// Edit Mode tests should call <see cref="GameBootstrapper.RunBootstrapIfNeeded"/> with
    /// <c>allowEditModeWithoutSendMessageStack: true</c> instead of <c>SendMessage</c> (Unity 6 editor assertion).
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-1000)]
    public sealed class BootstrapSendMessageAwakeShim : MonoBehaviour
    {
        public void Awake()
        {
            GameBootstrapper host = GetComponent<GameBootstrapper>();
            if (host != null)
            {
                host.RunBootstrapIfNeeded();
            }
        }
    }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(BootstrapSendMessageAwakeShim))]
    public class GameBootstrapper : MonoBehaviour
    {
        public static GameBootstrapper Instance { get; private set; }
        [SerializeField] private CsvDataLibrary csvLib;
        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private InventorySystem inventory;
        [SerializeField] private TimeSystem time;
        [SerializeField] private DailyCycleSystem dailyCycle;
        [SerializeField] private SeasonSystem seasonSystem;
        [SerializeField] private WeatherSystem weatherSystem;
        [SerializeField] private MapZoneManager zoneManager;
        [SerializeField] private TilemapLoader tilemapLoader;
        [SerializeField] private FarmSystem farmSystem;
        [SerializeField] private FatigueSystem fatigue;
        [SerializeField] private HeroRosterSystem heroRoster;
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private HeroSpecializationBalanceTable heroSpecializationBalance;
        [SerializeField] private HeroGradeExchangeSystem heroGradeExchange;
        [SerializeField] private BossHeartManager bossHeart;
        [SerializeField] private BossRaidManager bossRaid;
        [SerializeField] private DungeonSystem dungeonSystem;
        [SerializeField] private CityBuildingSystem city;
        [SerializeField] private CityFinanceSystem cityFinance;
        [SerializeField] private PassiveIncomeSystem passiveIncome;
        [SerializeField] private MarketSystem market;
        [SerializeField] private PriceVolatilitySystem priceVolatility;
        [SerializeField] private ItemSinkSystem itemSink;
        [SerializeField] private SaveSystem saveSystem;
        [SerializeField] private DelinquencySystem delinquencySystem;
        [SerializeField] private GamePhaseManager gamePhaseManager;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private HeroManagementPanel heroManagementPanel;
        [SerializeField] private LoanSharkApeNpc loanSharkApeNpc;
        [SerializeField] private bool enableLoanSharkInStep9 = true;
        [SerializeField] private bool autoAdvanceTime = true;
        [SerializeField, Min(1f)] private float secondsPerHour = 50f;

        private float hourTickTimer;
        private bool bootstrapBodyRan;

        /// <summary>
        /// Starting gold when <see cref="LedgerSystem"/> initializes from bootstrap (play mode).
        /// V9 §10.4 — 5,000, down from 15,000 (owner approved 2026-12-04). At 15,000 the player could
        /// buy a city on day one, so the Ape's whole loan chain - borrowing, overdue days, the
        /// building he smashes, the 40% repair - was built and tested but could never come up in a
        /// real session, because nobody ever needed to borrow.
        /// Only applied on a fresh save (see the HasSaveFile guard below); existing saves keep their gold.
        /// </summary>
        internal const int DefaultPlayStartingGold = 5000;

        private void Awake()
        {
            RunBootstrapIfNeeded();
        }

        internal void RunBootstrapIfNeeded(bool allowEditModeWithoutSendMessageStack = false)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying && !StackTraceIndicatesSendMessage() && !allowEditModeWithoutSendMessageStack)
            {
                return;
            }
#endif

            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            if (bootstrapBodyRan)
            {
                return;
            }

            bootstrapBodyRan = true;

            Instance = this;
            // DontDestroyOnLoad is play-mode only; Edit Mode tests may run bootstrap via RunBootstrapIfNeeded(true).
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }

            EnsureReferences();
            SyncBootstrapFinanceReferences();

            csvLib?.Initialize();
            gamePhaseManager?.TryAdvance(GamePhase.Phase1);
            if (ledger != null)
            {
                if (saveSystem == null || !saveSystem.HasSaveFile())
                {
                    ledger.SetStartingGold(DefaultPlayStartingGold);
                }
            }

            ledger?.Initialize();
            inventory?.Initialize();
            time?.Initialize();
            dailyCycle?.Initialize();
            uiManager?.ShowGlobalStatus("Systems initialized");
            seasonSystem?.Initialize(currentDay: 1);
            weatherSystem?.Initialize(currentDay: 1);
            zoneManager?.Initialize();
            tilemapLoader?.Initialize();
            farmSystem?.Initialize();
            fatigue?.Initialize();
            heroSpecializationBalance?.Initialize();
            heroRoster?.Initialize();
            heroGradeExchange?.Initialize(heroRoster, inventory);
            WireHeroManagementPanel();
            bossHeart?.Initialize(ledger, inventory);
            bossRaid?.Initialize(ledger, city, time);
            dungeonSystem?.Initialize();
            city?.Initialize(ledger, inventory, itemSink);
            delinquencySystem?.Initialize(city);
            cityFinance?.Initialize(ledger, city, dailyCycle);
            if (loanSharkApeNpc != null)
            {
                loanSharkApeNpc.Initialize(cityFinance, FindPlayerTransform());
            }
            passiveIncome?.Initialize(ledger);
            WireDailyIncomeTrigger();
            priceVolatility?.Initialize();
            market?.Initialize(ledger, inventory);
            itemSink?.Initialize(ledger, inventory);
            playerStats ??= ResolvePlayerStatsFromScene();
            saveSystem?.Initialize(ledger, heroRoster, playerStats);

            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
            EnsureRuntimeSceneSetup(SceneManager.GetActiveScene().name);
            ApplyProgressionLocks();
        }

        private void Start()
        {
            // Load after sceneLoaded + BuildingSystem.HandleMainSceneLoaded; otherwise Resync runs on empty placements and wipes restored markers.
            if (saveSystem != null && saveSystem.HasSaveFile())
            {
                saveSystem.LoadGame();
            }
        }

        private void Update()
        {
            if (!autoAdvanceTime || time == null || secondsPerHour <= 0f)
            {
                return;
            }

            // Owner 2026-12-25: the hours stand still while a menu or Ape's letter is open, and while a scene plays.
            if (MenuPause.GameStandsStill)
            {
                return;
            }

            hourTickTimer += Time.unscaledDeltaTime;
            while (hourTickTimer >= secondsPerHour)
            {
                hourTickTimer -= secondsPerHour;
                AdvanceTimeAndDayCycle();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
                Instance = null;
            }
        }

#if UNITY_EDITOR
        private static bool StackTraceIndicatesSendMessage()
        {
            var trace = new System.Diagnostics.StackTrace(fNeedFileInfo: false);
            for (int i = 0; i < trace.FrameCount; i++)
            {
                System.Reflection.MethodBase method = trace.GetFrame(i)?.GetMethod();
                if (method == null)
                {
                    continue;
                }

                if (method.DeclaringType == typeof(GameObject) &&
                    method.Name.IndexOf("SendMessage", StringComparison.Ordinal) >= 0)
                {
                    return true;
                }
            }

            return false;
        }
#endif

        /// <summary>
        /// If <see cref="EnsureComponent{T}"/> spawned a duplicate <see cref="LedgerSystem"/> / <see cref="InventorySystem"/>,
        /// it may self-destruct in Awake; the serialized field then fakes null. Use the surviving scene singletons.
        /// </summary>
        private void SyncBootstrapFinanceReferences()
        {
            if (ledger == null)
            {
                ledger = LedgerSystem.Instance;
            }

            if (inventory == null)
            {
                inventory = InventorySystem.Instance;
            }
        }

        private void EnsureReferences()
        {
            csvLib = EnsureComponent(csvLib, nameof(CsvDataLibrary));
            ledger = EnsureComponent(ledger, nameof(LedgerSystem));
            inventory = EnsureComponent(inventory, nameof(InventorySystem));
            time = EnsureComponent(time, nameof(TimeSystem));
            dailyCycle = EnsureComponent(dailyCycle, nameof(DailyCycleSystem));
            seasonSystem = EnsureComponent(seasonSystem, nameof(SeasonSystem));
            weatherSystem = EnsureComponent(weatherSystem, nameof(WeatherSystem));
            zoneManager = EnsureComponent(zoneManager, nameof(MapZoneManager));
            tilemapLoader = EnsureComponent(tilemapLoader, nameof(TilemapLoader));
            farmSystem = EnsureComponent(farmSystem, nameof(FarmSystem));
            fatigue = EnsureComponent(fatigue, nameof(FatigueSystem));
            heroRoster = EnsureComponent(heroRoster, nameof(HeroRosterSystem));
            playerStats = EnsureComponent(playerStats, nameof(PlayerStats));
            heroSpecializationBalance = EnsureComponent(heroSpecializationBalance, nameof(HeroSpecializationBalanceTable));
            heroGradeExchange = EnsureComponent(heroGradeExchange, nameof(HeroGradeExchangeSystem));
            bossHeart = EnsureComponent(bossHeart, nameof(BossHeartManager));
            bossRaid = EnsureComponent(bossRaid, nameof(BossRaidManager));
            dungeonSystem = EnsureComponent(dungeonSystem, nameof(DungeonSystem));
            city = EnsureComponent(city, nameof(CityBuildingSystem));
            cityFinance = EnsureComponent(cityFinance, nameof(CityFinanceSystem));
            delinquencySystem = EnsureComponent(delinquencySystem, nameof(DelinquencySystem));
            passiveIncome = EnsureComponent(passiveIncome, nameof(PassiveIncomeSystem));
            market = EnsureComponent(market, nameof(MarketSystem));
            priceVolatility = EnsureComponent(priceVolatility, nameof(PriceVolatilitySystem));
            itemSink = EnsureComponent(itemSink, nameof(ItemSinkSystem));
            saveSystem = EnsureComponent(saveSystem, nameof(SaveSystem));
        }

        private T EnsureComponent<T>(T current, string objectName) where T : Component
        {
            if (current != null)
            {
                return current;
            }

            GameObject go = new GameObject(objectName);
            return go.AddComponent<T>();
        }

        private void WireHeroManagementPanel()
        {
            HeroManagementPanel panel = heroManagementPanel;
            if (panel == null)
            {
                return;
            }

            panel.BindSystems(heroRoster, heroGradeExchange);
            panel.SetDefaultSelection(heroRoster != null ? heroRoster.ActiveDungeonHeroId : string.Empty, "HEART_T1");
        }

        private void ApplyProgressionLocks()
        {
            bool isPhase3 = GamePhaseManager.Current >= GamePhase.Phase3;
            bool isPhase2OrLater = GamePhaseManager.Current >= GamePhase.Phase2;

            market?.SetVolatilityEnabled(isPhase3);
            cityFinance?.SetLoansEnabled(isPhase3 && enableLoanSharkInStep9);

            LoanSharkApeNpc loanNpc = loanSharkApeNpc;
            if (loanNpc != null)
            {
                bool loanEnabled = isPhase3 && enableLoanSharkInStep9;
                loanNpc.SetInteractionEnabled(loanEnabled);
                loanNpc.gameObject.SetActive(loanEnabled);
            }

            SetUiGroupActive<RaidAlertUI>(isPhase3);
            SetUiGroupActive<EconomyDashboard>(isPhase3);
            SetUiPanelActive("LoanPanel", isPhase3);
            SetUiGroupActive<HeroManagementPanel>(isPhase2OrLater);
            SetUiGroupActive<BuildingInfoPanel>(isPhase2OrLater);
        }

        private static void SetUiGroupActive<T>(bool active) where T : Component
        {
            T[] instances = FindObjectsByType<T>(FindObjectsSortMode.None);
            for (int i = 0; i < instances.Length; i++)
            {
                T instance = instances[i];
                if (instance != null)
                {
                    instance.gameObject.SetActive(active);
                }
            }
        }

        private static void SetUiPanelActive(string panelName, bool active)
        {
            if (string.IsNullOrWhiteSpace(panelName))
            {
                return;
            }

            UIManager manager = UIManager.Instance;
            if (manager == null)
            {
                return;
            }

            if (active)
            {
                manager.ShowPanel(panelName);
            }
            else
            {
                manager.HidePanel(panelName);
            }
        }

        private void WireDailyIncomeTrigger()
        {
            if (dailyCycle == null || passiveIncome == null)
            {
                return;
            }

            dailyCycle.OnDayAdvanced -= HandleDayAdvancedIncomeTick;
            dailyCycle.OnDayAdvanced += HandleDayAdvancedIncomeTick;
            DailySettlementCoordinator.Register(this);
        }

        private void HandleDayAdvancedIncomeTick(int dayIndex)
        {
            DailySettlementCoordinator.Settle(dayIndex, passiveIncome, BuildingSystem.Instance, cityFinance);
        }

        private void AdvanceTimeAndDayCycle()
        {
            if (time == null)
            {
                return;
            }

            int previousHour = time.CurrentHour;
            time.AdvanceHour();
            if (dailyCycle != null && time.CurrentHour < previousHour)
            {
                dailyCycle.AdvanceDay();
            }
        }

        private Transform FindPlayerTransform()
        {
            PlayerController[] players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
            return players.Length > 0 ? players[0].transform : null;
        }

        private PlayerStats ResolvePlayerStatsFromScene()
        {
            PlayerStats[] players = FindObjectsByType<PlayerStats>(FindObjectsSortMode.None);
            return players.Length > 0 ? players[0] : null;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureRuntimeSceneSetup(scene.name);
        }

        private void EnsureRuntimeSceneSetup(string sceneName)
        {
            PlayerStats stats = EnsurePlayerRuntime();
            EnsureCameraRuntime(stats != null ? stats.transform : null);
            if (string.Equals(sceneName, "Main", System.StringComparison.OrdinalIgnoreCase))
            {
                EnsureMainZonesAndGround();
            }
        }

        private PlayerStats EnsurePlayerRuntime()
        {
            PlayerStats[] existing = FindObjectsByType<PlayerStats>(FindObjectsSortMode.None);
            if (existing.Length > 0)
            {
                playerStats = existing[0];
                return playerStats;
            }

            GameObject playerGo = new GameObject("Player");
            playerGo.tag = "Player";
            var rb = playerGo.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            playerGo.AddComponent<CapsuleCollider2D>();
            playerGo.AddComponent<PlayerAnimator>();
            playerGo.AddComponent<PlayerController>();
            playerStats = playerGo.AddComponent<PlayerStats>();
            return playerStats;
        }

        private void EnsureCameraRuntime(Transform target)
        {
            Transform followTarget = target != null ? target : FindPlayerTransform();
            if (followTarget == null && playerStats != null)
            {
                followTarget = playerStats.transform;
            }

            Camera main = Camera.main;
            if (main == null)
            {
                Camera[] cameras = FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                if (cameras != null && cameras.Length > 0)
                {
                    main = cameras[0];
                }
            }

            if (main == null)
            {
                GameObject cameraGo = new GameObject("Main Camera");
                cameraGo.tag = "MainCamera";
                main = cameraGo.AddComponent<Camera>();
                main.orthographic = true;
                main.orthographicSize = 5f;
            }

            CameraFollow2D follow = main.GetComponent<CameraFollow2D>();
            if (follow == null)
            {
                follow = main.gameObject.AddComponent<CameraFollow2D>();
            }

            if (followTarget != null)
            {
                follow.Initialize(followTarget);
            }
        }

        private void EnsureMainZonesAndGround()
        {
            if (GameObject.Find("Ground") == null)
            {
                GameObject ground = new GameObject("Ground");
                var renderer = ground.AddComponent<SpriteRenderer>();
                renderer.color = new Color(0.2f, 0.35f, 0.2f, 1f);
                ground.transform.localScale = new Vector3(320f, 200f, 1f);
            }

            EnsureZone("FarmZone", new Vector3(-3f, 0f, 0f), new Vector2(3f, 3f), ZoneType.Farm);
            EnsureZone("CityZone", new Vector3(3f, 0f, 0f), new Vector2(3f, 3f), ZoneType.City);
            GameObject gateZone = EnsureZone("DungeonGateZone", new Vector3(0f, 2.5f, 0f), new Vector2(2f, 1.5f), ZoneType.DungeonEntrance);
            DungeonGate gate = gateZone.GetComponent<DungeonGate>();
            if (gate == null)
            {
                gate = gateZone.AddComponent<DungeonGate>();
            }

            gate.Configure(zoneManager, "Dungeon", GamePhase.Phase1);
        }

        private GameObject EnsureZone(string zoneName, Vector3 position, Vector2 size, ZoneType type)
        {
            GameObject zone = GameObject.Find(zoneName) ?? new GameObject(zoneName);
            zone.transform.position = position;
            BoxCollider2D collider = zone.GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = zone.AddComponent<BoxCollider2D>();
            }

            collider.isTrigger = true;
            collider.size = size;
            ZoneTrigger zoneTrigger = zone.GetComponent<ZoneTrigger>();
            if (zoneTrigger == null)
            {
                zoneTrigger = zone.AddComponent<ZoneTrigger>();
            }

            zoneTrigger.Configure(type, zoneManager);
            return zone;
        }
    }
}
