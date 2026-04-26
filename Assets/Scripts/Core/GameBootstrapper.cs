using FantasyMerchant.City;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Core
{
    public class GameBootstrapper : MonoBehaviour
    {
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
        [SerializeField, Range(1, 10)] private int progressionStep = 4;
        [SerializeField] private bool autoAdvanceTime = true;
        [SerializeField, Min(1f)] private float secondsPerHour = 30f;

        private float hourTickTimer;

        private void Awake()
        {
            EnsureReferences();

            csvLib?.Initialize();
            ledger?.Initialize();
            inventory?.Initialize();
            time?.Initialize();
            dailyCycle?.Initialize();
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
            city?.Initialize(ledger, inventory);
            cityFinance?.Initialize(ledger, city, dailyCycle);
            passiveIncome?.Initialize(ledger);
            priceVolatility?.Initialize();
            market?.Initialize(ledger, inventory);
            itemSink?.Initialize(ledger, inventory);
            saveSystem?.Initialize();
            ApplyProgressionLocks();
        }

        private void Update()
        {
            if (!autoAdvanceTime || time == null || secondsPerHour <= 0f)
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
            heroSpecializationBalance = EnsureComponent(heroSpecializationBalance, nameof(HeroSpecializationBalanceTable));
            heroGradeExchange = EnsureComponent(heroGradeExchange, nameof(HeroGradeExchangeSystem));
            bossHeart = EnsureComponent(bossHeart, nameof(BossHeartManager));
            bossRaid = EnsureComponent(bossRaid, nameof(BossRaidManager));
            dungeonSystem = EnsureComponent(dungeonSystem, nameof(DungeonSystem));
            city = EnsureComponent(city, nameof(CityBuildingSystem));
            cityFinance = EnsureComponent(cityFinance, nameof(CityFinanceSystem));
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

            T existing = FindAnyObjectByType<T>();
            if (existing != null)
            {
                return existing;
            }

            GameObject go = new GameObject(objectName);
            return go.AddComponent<T>();
        }

        private void WireHeroManagementPanel()
        {
            HeroManagementPanel panel = FindAnyObjectByType<HeroManagementPanel>();
            if (panel == null)
            {
                return;
            }

            panel.BindSystems(heroRoster, heroGradeExchange);
            panel.SetDefaultSelection(heroRoster != null ? heroRoster.ActiveDungeonHeroId : string.Empty, "HEART_T1");
        }

        private void ApplyProgressionLocks()
        {
            bool isStep9OrLater = progressionStep >= 9;
            bool isStep8OrLater = progressionStep >= 8;

            market?.SetVolatilityEnabled(isStep9OrLater);
            cityFinance?.SetLoansEnabled(isStep9OrLater);

            LoanSharkApeNpc loanNpc = FindAnyObjectByType<LoanSharkApeNpc>();
            if (loanNpc != null)
            {
                loanNpc.SetInteractionEnabled(isStep9OrLater);
                loanNpc.gameObject.SetActive(isStep9OrLater);
            }

            SetUiGroupActive<RaidAlertUI>(isStep8OrLater);
            SetUiGroupActive<EconomyDashboard>(isStep9OrLater);
            SetUiPanelActive("LoanPanel", isStep9OrLater);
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

            UIManager manager = UIManager.Instance ?? FindAnyObjectByType<UIManager>();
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
    }
}
