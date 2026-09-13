using System;
using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.City
{
    [DisallowMultipleComponent]
    public class CityBuffManager : MonoBehaviour
    {
        public static CityBuffManager Instance { get; private set; }

        [SerializeField] private TimeSystem timeSystem;

        private float recomputeTimer;
        private bool subscribedPlacements;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildingDataCatalog.EnsureLoaded();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (UnityEngine.Object.FindFirstObjectByType<CityBuffManager>() != null)
            {
                return;
            }

            new GameObject(nameof(CityBuffManager)).AddComponent<CityBuffManager>();
        }

        private void OnEnable()
        {
            if (timeSystem == null)
            {
                timeSystem = UnityEngine.Object.FindFirstObjectByType<TimeSystem>();
            }

            if (timeSystem != null)
            {
                timeSystem.OnHourChanged -= HandleHourChanged;
                timeSystem.OnHourChanged += HandleHourChanged;
            }

        }

        private void OnDisable()
        {
            if (timeSystem != null)
            {
                timeSystem.OnHourChanged -= HandleHourChanged;
            }

            if (BuildingSystem.Instance != null)
            {
                BuildingSystem.Instance.PlacementsChanged -= HandlePlacementsChanged;
            }

            subscribedPlacements = false;
        }

        private void Update()
        {
            if (!subscribedPlacements && BuildingSystem.Instance != null)
            {
                BuildingSystem.Instance.PlacementsChanged -= HandlePlacementsChanged;
                BuildingSystem.Instance.PlacementsChanged += HandlePlacementsChanged;
                subscribedPlacements = true;
            }

            recomputeTimer += Time.unscaledDeltaTime;
            if (recomputeTimer >= 0.5f)
            {
                recomputeTimer = 0f;
                ApplyBuffsToPlayer();
            }
        }

        private void HandleHourChanged(int hour)
        {
            ApplyStaminaRegenHourly();
        }

        private void HandlePlacementsChanged()
        {
            ApplyBuffsToPlayer();
        }

        private void ApplyStaminaRegenHourly()
        {
            BuildingSystem bs = BuildingSystem.Instance;
            BuildingCityBuffRootJson buffRoot = BuildingDataCatalog.CityBuff;
            if (bs == null || buffRoot?.caps == null || buffRoot.perBuilding == null)
            {
                return;
            }

            int flat = 0;
            for (int i = 0; i < buffRoot.perBuilding.Length; i++)
            {
                AmusementBuffRowJson row = buffRoot.perBuilding[i];
                if (row == null || row.staminaRegenFlatPerCopy <= 0)
                {
                    continue;
                }

                int c = bs.GetCountForBuildingId(row.buildingId);
                flat += row.staminaRegenFlatPerCopy * c;
            }

            flat = Mathf.Min(flat, buffRoot.caps.staminaRegenFlat);
            if (flat > 0)
            {
                PlayerStats.Instance?.RestoreStamina(flat);
            }
        }

        private void ApplyBuffsToPlayer()
        {
            BuildingSystem bs = BuildingSystem.Instance;
            BuildingCityBuffRootJson buffRoot = BuildingDataCatalog.CityBuff;
            PlayerStats ps = PlayerStats.Instance;
            if (bs == null || buffRoot?.caps == null || buffRoot.perBuilding == null || ps == null)
            {
                return;
            }

            int happiness = 0;
            int atk = 0;
            int def = 0;
            int crit = 0;
            int themeAll = 0;

            for (int i = 0; i < buffRoot.perBuilding.Length; i++)
            {
                AmusementBuffRowJson row = buffRoot.perBuilding[i];
                if (row == null || string.IsNullOrWhiteSpace(row.buildingId))
                {
                    continue;
                }

                int c = bs.GetCountForBuildingId(row.buildingId);
                if (c <= 0)
                {
                    continue;
                }

                happiness += row.happinessPerCopy * c;
                atk += row.atkPercentPerCopy * c;
                def += row.defPercentPerCopy * c;
                crit += row.critPercentPerCopy * c;

                if (row.allStatsPercentIfAny > 0 && c > 0)
                {
                    int capCopies = Mathf.Max(1, row.maxCopiesForAllStatsBonus);
                    if (c >= 1 && capCopies >= 1)
                    {
                        themeAll = Mathf.Max(themeAll, row.allStatsPercentIfAny);
                    }
                }
            }

            happiness = Mathf.Min(happiness, buffRoot.caps.happinessFlat);
            atk = Mathf.Min(atk, buffRoot.caps.atkPercent);
            def = Mathf.Min(def, buffRoot.caps.defPercent);
            crit = Mathf.Min(crit, buffRoot.caps.critPercent);
            themeAll = Mathf.Min(themeAll, buffRoot.caps.allStatsPercent);

            ps.SetCityAmusementBuffs(atk, def, crit, themeAll);
        }
    }
}
