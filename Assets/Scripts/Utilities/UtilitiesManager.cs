using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    [DisallowMultipleComponent]
    public sealed class UtilitiesManager : MonoBehaviour
    {
        public static UtilitiesManager Instance { get; private set; }

        [SerializeField] private UtilityServiceConfig config;

        private ElectricityService electricity;
        private SanitationService sanitation;
        private DailyCycleSystem dailyCycle;
        private bool initialized;

        public ElectricityService Electricity => electricity;
        public SanitationService Sanitation => sanitation;

        public static void NotifyServiceChanged(UtilityService _)
        {
            if (Instance != null)
            {
                UtilityMaintenanceSyncBridge.SyncFromRegistry(Instance);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(UtilitiesManager));
            host.AddComponent<UtilitiesManager>();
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
            InitializeServices();
        }

        private void OnDestroy()
        {
            UnbindDayCycle();
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnEnable()
        {
            BindDayCycle();
        }

        public void InitializeServices()
        {
            if (initialized)
            {
                return;
            }

            UtilityServiceConfig resolved = config != null ? config : UtilityServiceConfig.LoadFromResources();
            electricity = new ElectricityService(resolved.GetDefinition(UtilityServiceId.Electricity));
            sanitation = new SanitationService(resolved.GetDefinition(UtilityServiceId.Sanitation));
            initialized = true;
            BindDayCycle();
        }

        public UtilityService GetUaService(UtilityServiceId id)
        {
            return id switch
            {
                UtilityServiceId.Electricity => electricity,
                UtilityServiceId.Sanitation => sanitation,
                _ => null
            };
        }

        public UtilityService GetServiceByBuildingCode(string buildingCode)
        {
            if (string.Equals(buildingCode, "UT001", System.StringComparison.OrdinalIgnoreCase))
            {
                return electricity;
            }

            if (string.Equals(buildingCode, "UT002", System.StringComparison.OrdinalIgnoreCase))
            {
                return sanitation;
            }

            return null;
        }

        public bool TryBuildUtilityStructure(string buildingCode, Vector3? _)
        {
            if (!UtilityBlueprintRegistry.IsUnlocked(buildingCode))
            {
                return false;
            }

            UtilityService service = GetServiceByBuildingCode(buildingCode);
            if (service == null)
            {
                return false;
            }

            if (service.Tier < 1)
            {
                service.SetTierForTesting(1);
            }

            UtilityBlueprintRegistry.MarkBuilt(buildingCode);
            return true;
        }

        /// <summary>§U-A services only (Electricity + Sanitation) — penalties stack as sum, not multiply.</summary>
        public int GetUaHappinessContributionSum()
        {
            int total = 0;
            if (electricity != null)
            {
                total += electricity.GetHappinessContribution();
            }

            if (sanitation != null)
            {
                total += sanitation.GetHappinessContribution();
            }

            return total;
        }

        public void OnDayAdvanced(int dayIndex)
        {
            UtilityMaintenanceSyncBridge.SyncFromRegistry(this);
            UtilityHappinessDayAdvanceBridge.ApplyToCityScores(this);
            UtilitiesDayAdvanceBridge.ChargeDailyUtilityCosts(this);
        }

        public int GetAllUtilitiesHappinessSum()
        {
            return UtilityUbHappinessAggregateBridge.GetFourServiceHappinessSum(this);
        }

        private void BindDayCycle()
        {
            if (!initialized)
            {
                return;
            }

            dailyCycle ??= DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (dailyCycle == null)
            {
                return;
            }

            dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            dailyCycle.OnDayAdvanced += HandleDayAdvanced;
        }

        private void UnbindDayCycle()
        {
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        private void HandleDayAdvanced(int dayIndex)
        {
            OnDayAdvanced(dayIndex);
        }

        public static UtilitiesManager GetOrCreateForTests()
        {
            if (Instance != null)
            {
                return Instance;
            }

            GameObject host = new GameObject(nameof(UtilitiesManager));
            UtilitiesManager manager = host.AddComponent<UtilitiesManager>();
            manager.EnsureInstanceForEditModeTests();
            manager.InitializeServices();
            return manager;
        }

        /// <summary>EditMode: <see cref="Awake"/> may run after assertions — register Instance explicitly.</summary>
        private void EnsureInstanceForEditModeTests()
        {
            if (Instance != null && Instance != this)
            {
                return;
            }

            Instance = this;
        }
    }
}
