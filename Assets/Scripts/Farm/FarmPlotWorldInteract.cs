using System;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    [DisallowMultipleComponent]
    public partial class FarmPlotWorldInteract : MonoBehaviour
    {
        public const string FarmPlotBuildingId = "FP001";
        private const string WateringCanItemId = "WateringCan";

        public enum PlotState
        {
            Empty,
            Seeded,
            Growing,
            Ready
        }

        [SerializeField] private string placementGuid = string.Empty;
        [SerializeField] private int interactionPriority = 7;

        private PlotState state = PlotState.Empty;

        public PlotState CurrentState => state;
        public string PlantedSeedItemId => selectedSeedItemId;
        /// <summary>How far the plant has come, 0 to 1.</summary>
        public float GrownShare => requiredGrowthDays <= 0 ? 0f : Mathf.Clamp01(elapsedGrowthDays / (float)requiredGrowthDays);
        private string selectedSeedItemId = string.Empty;
        private string harvestItemId = string.Empty;
        private int requiredGrowthDays = 1;
        private int elapsedGrowthDays;
        private bool playerNearby;
        private FarmPlotVisual plotVisual;
        private DailyCycleSystem dailyCycle;

        public void Configure(string guid)
        {
            placementGuid = string.IsNullOrWhiteSpace(guid) ? string.Empty : guid.Trim();
        }

        public FarmPlotSnapshot BuildSnapshot(float worldX, float worldY)
        {
            return new FarmPlotSnapshot
            {
                instanceGuid = placementGuid,
                state = state.ToString(),
                cropId = string.IsNullOrWhiteSpace(selectedSeedItemId) ? string.Empty : selectedSeedItemId.Trim(),
                daysGrown = elapsedGrowthDays,
                totalGrowDays = Mathf.Max(1, requiredGrowthDays),
                worldX = worldX,
                worldY = worldY,
                fungusSeverity = fungusSeverity.ToString(),
                fungusDaysSinceInfection = fungusDaysSinceInfection,
                growthProgress = plotGrowthProgress,
                consecutiveDryDays = consecutiveDryDays,
                isWilted = isWilted,
                wateredForGrowthToday = wateredForGrowthToday,
                lastGrowthDayIndex = lastGrowthDayIndex
            };
        }

        public void RestoreFromSnapshot(FarmPlotSnapshot snap)
        {
            if (snap == null || string.IsNullOrWhiteSpace(snap.instanceGuid))
            {
                return;
            }

            Configure(snap.instanceGuid);
            CropCatalog.EnsureLoaded();

            if (!TryParsePlotState(snap.state, out PlotState loadedState))
            {
                loadedState = PlotState.Empty;
            }

            string crop = string.IsNullOrWhiteSpace(snap.cropId) ? string.Empty : snap.cropId.Trim();

            state = PlotState.Empty;
            selectedSeedItemId = string.Empty;
            harvestItemId = string.Empty;
            requiredGrowthDays = 1;
            elapsedGrowthDays = 0;
            ClearFungusState();
            if (TryParseFungusSeverity(snap.fungusSeverity, out FungusSeverity loadedSeverity))
            {
                fungusSeverity = loadedSeverity;
                fungusDaysSinceInfection = Mathf.Max(0, snap.fungusDaysSinceInfection);
            }

            if (loadedState == PlotState.Empty || string.IsNullOrWhiteSpace(crop))
            {
                RefreshVisual();
                TrackRuntimeSnapshot();
                return;
            }

            selectedSeedItemId = crop;
            if (CropCatalog.TryGetBySeedItemId(crop, out CropDefinition cropDef))
            {
                harvestItemId = string.IsNullOrWhiteSpace(cropDef.HarvestItemId) ? cropDef.CropId : cropDef.HarvestItemId;
                requiredGrowthDays = Mathf.Max(1, cropDef.GrowDays);
            }

            if (snap.totalGrowDays > 0)
            {
                requiredGrowthDays = Mathf.Max(1, snap.totalGrowDays);
            }

            int grown = Mathf.Max(0, snap.daysGrown);
            consecutiveDryDays = Mathf.Max(0, snap.consecutiveDryDays);
            isWilted = snap.isWilted;
            wateredForGrowthToday = snap.wateredForGrowthToday;
            lastGrowthDayIndex = Mathf.Max(0, snap.lastGrowthDayIndex);
            plotGrowthProgress = snap.growthProgress > 0f ? snap.growthProgress : grown;
            state = loadedState;

            switch (state)
            {
                case PlotState.Seeded:
                    elapsedGrowthDays = 0;
                    break;
                case PlotState.Growing:
                    elapsedGrowthDays = Mathf.Min(requiredGrowthDays, grown);
                    if (elapsedGrowthDays >= requiredGrowthDays)
                    {
                        state = PlotState.Ready;
                        elapsedGrowthDays = requiredGrowthDays;
                    }

                    break;
                case PlotState.Ready:
                    elapsedGrowthDays = requiredGrowthDays;
                    break;
            }

            RefreshVisual();
            RegisterWithFarmSystem();
            TrackRuntimeSnapshot();
        }

        private void TrackRuntimeSnapshot()
        {
            if (string.IsNullOrWhiteSpace(placementGuid))
            {
                return;
            }

            Vector3 pos = transform.position;
            FarmPlotPersistenceBridge.RegisterPlotSnapshot(BuildSnapshot(pos.x, pos.y));
        }

        private void RegisterWithFarmSystem()
        {
            FarmSystem farm = FindFirstObjectByType<FarmSystem>(FindObjectsInactive.Include);
            farm?.RegisterWorldPlotIfNeeded(this);
        }

        private static bool TryParsePlotState(string raw, out PlotState st)
        {
            st = PlotState.Empty;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

            raw = raw.Trim();
            foreach (PlotState candidate in Enum.GetValues(typeof(PlotState)))
            {
                if (string.Equals(candidate.ToString(), raw, StringComparison.OrdinalIgnoreCase))
                {
                    st = candidate;
                    return true;
                }
            }

            return false;
        }

        private void Awake()
        {
            plotVisual = GetComponent<FarmPlotVisual>();
            if (plotVisual == null)
            {
                plotVisual = gameObject.AddComponent<FarmPlotVisual>();
            }

            RefreshVisual();
        }

        private void OnEnable()
        {
            RebindDailyCycle();
            RegisterWithFarmSystem();
        }

        private void Start()
        {
            TryRegisterIfPlayerAlreadyInsideTrigger();
            RegisterWithFarmSystem();
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        private void Update()
        {
            if (dailyCycle == null || dailyCycle != DailyCycleSystem.Instance)
            {
                RebindDailyCycle();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                interactionPriority);
            ShowPromptForCurrentState();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
            UIManager.Instance?.ShowPrompt(string.Empty);
        }

        private bool CanInteract()
        {
            return playerNearby;
        }

        private void Interact()
        {
            if (HeroInventorySystem.Instance == null)
            {
                UIManager.Instance?.ShowPrompt("Hero bag unavailable");
                return;
            }

            switch (state)
            {
                case PlotState.Empty:
                    TryPlantFromHeroBag();
                    break;
                case PlotState.Seeded:
                case PlotState.Growing:
                    if (HasActiveFungus)
                    {
                        TryApplyFungicide();
                    }

                    TryWater();
                    break;
                case PlotState.Ready:
                    HarvestToHeroBag();
                    break;
            }
        }

        private void TryPlantFromHeroBag()
        {
            if (!FarmPlotHeroBagBridge.TryPickSeedForPlant(out string chosenSeed, out CropDefinition chosen))
            {
                UIManager.Instance?.ShowPrompt("No seed in bag");
                return;
            }

            DailyCycleEnvironmentSnapshot.GetForDailyCycle(dailyCycle, out SeasonType season, out WeatherType weather);
            string cropDisplayName = ItemDatabase.GetItemDisplayName(chosenSeed);
            if (SeasonalCropPlantingRules.TryGetDenialMessage(
                    chosen.CropId,
                    chosen.SeasonSpec,
                    season,
                    weather,
                    cropDisplayName,
                    out string plantDenial))
            {
                UIManager.Instance?.ShowPrompt(plantDenial);
                return;
            }

            if (!FarmPlotHeroBagBridge.TryRemoveSeed(chosenSeed))
            {
                UIManager.Instance?.ShowPrompt("No seed in bag");
                return;
            }

            selectedSeedItemId = chosenSeed;
            harvestItemId = string.IsNullOrWhiteSpace(chosen.HarvestItemId) ? chosen.CropId : chosen.HarvestItemId;
            requiredGrowthDays = Mathf.Max(1, chosen.GrowDays);
            elapsedGrowthDays = 0;
            state = PlotState.Seeded;
            UI.TrophyBook.Plant();
            ResetSeasonalWateringOnPlant();
            ResetFungusOnPlant();
            RefreshVisual();
            TrackRuntimeSnapshot();

            string seedName = ItemDatabase.GetItemDisplayName(chosenSeed);
            UIManager.Instance?.ShowPrompt($"Seeded: {seedName}. Press E to water.");
            HeroWork.Sow(gameObject);
            FarmingSkillExpBridge.NotifyPlanted(chosen.CropId, requiredGrowthDays);
            FantasyMerchant.UI.CoachMarkAdvanceBridge.NotifyFarmPlotPlanted();
        }

        private void TryWater()
        {
            TryWaterSeasonal();
        }

        private void HandleDayAdvanced(int dayIndex)
        {
            HandleDayAdvancedFungusGlobal(dayIndex);
            HandleDayAdvancedSeasonal(dayIndex);
        }

        private void HarvestToHeroBag()
        {
            string itemId = string.IsNullOrWhiteSpace(harvestItemId)
                ? selectedSeedItemId
                : harvestItemId;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                itemId = "Crop";
            }

            string cropIdForExp = selectedSeedItemId;
            if (CropCatalog.TryGetBySeedItemId(selectedSeedItemId, out CropDefinition cropDef))
            {
                cropIdForExp = cropDef.CropId;
            }

            int growDaysForExp = requiredGrowthDays;
            int yieldCount = SeasonalFungusRules.ScaleYield(
                ResolveYieldCount(selectedSeedItemId),
                fungusSeverity);
            if (!FarmPlotHeroBagBridge.AddHarvest(itemId, yieldCount))
            {
                return;
            }

            HeroWork.Harvest(gameObject, itemId);
            FarmingSkillExpBridge.NotifyHarvested(cropIdForExp, growDaysForExp);
            LedgerSystem ledger = LedgerSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            ledger?.RecordTodayItemCollected(yieldCount);

            state = PlotState.Empty;
            selectedSeedItemId = string.Empty;
            harvestItemId = string.Empty;
            requiredGrowthDays = 1;
            elapsedGrowthDays = 0;
            ResetSeasonalWateringOnPlant();
            ResetFungusOnPlant();
            RefreshVisual();
            TrackRuntimeSnapshot();
        }

        private int ResolveYieldCount(string seedItemId)
        {
            if (!string.IsNullOrWhiteSpace(seedItemId) &&
                CropCatalog.TryGetBySeedItemId(seedItemId, out CropDefinition def))
            {
                return Mathf.Max(1, def.YieldCount);
            }

            return 1;
        }

        private void RefreshVisual()
        {
            if (plotVisual == null)
            {
                return;
            }

            float growthPercent = requiredGrowthDays <= 0
                ? 0f
                : Mathf.Clamp01(elapsedGrowthDays / (float)requiredGrowthDays);
            if (state == PlotState.Seeded)
            {
                growthPercent = 0f;
            }
            else if (state == PlotState.Ready)
            {
                growthPercent = 1f;
            }

            plotVisual.ApplyVisual(state, growthPercent, fungusSeverity);
        }

        private void ShowPromptForCurrentState()
        {
            switch (state)
            {
                case PlotState.Empty:
                    UIManager.Instance?.ShowPrompt("Press E to plant");
                    break;
                case PlotState.Seeded:
                    UIManager.Instance?.ShowPrompt(
                        $"Watered — Growing Day {GetDisplayGrowthDay()}/{requiredGrowthDays}{FarmUtilityWaterGrowthPromptRules.FormatGrowthPromptSuffix()}");
                    break;
                case PlotState.Growing:
                    if (HasActiveFungus)
                    {
                        UIManager.Instance?.ShowPrompt(
                            $"Fungus ({fungusSeverity}) — E: water / fungicide");
                    }
                    else
                    {
                        UIManager.Instance?.ShowPrompt(
                            $"Growing Day {GetDisplayGrowthDay()}/{requiredGrowthDays}{FarmUtilityWaterGrowthPromptRules.FormatGrowthPromptSuffix()} — Press E to water");
                    }

                    break;
                case PlotState.Ready:
                    UIManager.Instance?.ShowPrompt("Ready to harvest! Press E to collect");
                    break;
            }
        }

        private int GetDisplayGrowthDay()
        {
            if (requiredGrowthDays <= 0)
            {
                return 1;
            }

            int day = Mathf.Clamp(elapsedGrowthDays + 1, 1, requiredGrowthDays);
            return day;
        }

        private void RebindDailyCycle()
        {
            DailyCycleSystem next = DailyCycleSystem.Instance ?? FindFirstObjectByType<DailyCycleSystem>();
            if (next == dailyCycle)
            {
                return;
            }

            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }

            dailyCycle = next;
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }
        }

        private static bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag("Player") || other.transform.CompareTag("Player"));
        }

        private void TryRegisterIfPlayerAlreadyInsideTrigger()
        {
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            if (box == null || !box.enabled)
            {
                return;
            }

            Transform player = ResolvePlayerTransform();
            if (player == null)
            {
                return;
            }

            Vector2 center = (Vector2)transform.TransformPoint(box.offset);
            Vector2 worldSize = Vector2.Scale(box.size, new Vector2(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y)));
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, worldSize, transform.eulerAngles.z);
            bool playerInside = false;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null || hit.transform == null)
                {
                    continue;
                }

                if (ReferenceEquals(hit.transform, player) || hit.transform.IsChildOf(player))
                {
                    playerInside = true;
                    break;
                }
            }

            if (!playerInside)
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                interactionPriority);
            ShowPromptForCurrentState();
        }

        private static Transform ResolvePlayerTransform()
        {
            GameObject player = GameObject.FindWithTag("Player");
            return player != null ? player.transform : null;
        }
    }
}
