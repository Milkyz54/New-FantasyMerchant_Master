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

            // V9 §15.2: SY007 pays stamina regen too, and this was the only place that ever paid it.
            // Inside the same cap - only a rare synergy escapes one, and SY007 is not rare.
            int synergyFlat = BuildingSynergyStaminaRegenBridge.GetHourlyFlatBonus();
            flat = Mathf.Min(flat + synergyFlat, buffRoot.caps.staminaRegenFlat);
            if (flat > 0)
            {
                PlayerStats.Instance?.RestoreStamina(flat);

                // Without this the pair is unfalsifiable in a real session: the stamina bar moves either
                // way and nothing says whether the synergy was counted, capped away, or never read.
                // It prints at synergy 0 too, on purpose - a playtest that shows no line at all cannot
                // tell "the synergy paid nothing" apart from "this hourly step never ran", and the
                // first round-8 session hit exactly that ambiguity.
                Debug.Log(
                    $"[SynergyStamina] +{flat} stamina this hour (buildings + synergy {synergyFlat}, "
                    + $"cap {buffRoot.caps.staminaRegenFlat})");
            }
        }

        private void ApplyBuffsToPlayer()
        {
            BuildingCityBuffApplyBridge.ApplyFromPlacements();
        }
    }
}
