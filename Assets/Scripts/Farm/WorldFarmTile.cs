using System;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-3: a single world farm tile. The hero equips a Hoe and presses [E] on bare ground to till it
    /// into soil (yields clay). Later phases add plant (equip seed) / water (equip can) / harvest on the
    /// same tile. Reuses the existing interaction + hint + hero-bag + durability systems without
    /// modifying them. New system — independent of the legacy FarmTile / FarmPanel / FP001 path.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed partial class WorldFarmTile : MonoBehaviour, IInteractable
    {
        private static readonly Color UntilledColor = new Color(0.52f, 0.58f, 0.34f, 1f);
        private static readonly Color TilledColor = new Color(0.42f, 0.28f, 0.16f, 1f);
        private static readonly Color SeededColor = new Color(0.95f, 0.55f, 0.2f, 1f);
        private static readonly Color GrowingColor = new Color(0.2f, 0.85f, 0.25f, 1f);
        private static readonly Color ReadyColor = new Color(1f, 0.9f, 0.15f, 1f);

        [SerializeField] private WorldFarmTileState state = WorldFarmTileState.Untilled;
        [SerializeField] private int interactionPriority = 10;

        private bool playerNearby, offeredFill;
        private string plantedSeedItemId = string.Empty;
        private string plantedCropId = string.Empty;
        private string harvestItemId = string.Empty;
        private int harvestYieldCount = 1;
        private int requiredGrowthDays = 1;
        private int elapsedGrowthDays;
        private float plotGrowthProgress;
        private bool wateredForGrowthToday;
        private int consecutiveDryDays;
        private bool isWilted;
        private int lastGrowthDayIndex;
        private DailyCycleSystem dailyCycle;

        public WorldFarmTileState State => state;
        public string PlantedSeedItemId => plantedSeedItemId;
        public string PlantedCropId => plantedCropId;
        public string HarvestItemId => harvestItemId;
        public int HarvestYieldCount => harvestYieldCount;
        public int RequiredGrowthDays => requiredGrowthDays;

        public void Configure(Vector3 localScale, WorldFarmTileState initialState = WorldFarmTileState.Untilled)
        {
            state = initialState;
            EnsureCollider();
            SpriteRenderer sr = EnsureSpriteRenderer();
            if (sr != null)
            {
                sr.sprite = GetWhiteSprite();
                sr.sortingOrder = 40;
            }

            transform.localScale = localScale;
            ApplyStateVisual();
        }

        private void Awake()
        {
            EnsureCollider();
            EnsureSpriteRenderer();
            ApplyStateVisual();
        }

        private void OnEnable()
        {
            BuiltGround.Dug(this);
            RebindDailyCycle();
        }

        private void OnDisable()
        {
            BuiltGround.Filled(this);
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }

            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void Update()
        {
            RebindDailyCycle();
            if (playerNearby && WithShovel() != offeredFill) Register();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = true;
            Register();
            UIManager.Instance?.ShowPrompt(ApproachPrompt());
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

        public void Interact()
        {
            // Stamina is checked before the action and spent only once it succeeded, so a refused
            // plant (no seed equipped, wrong season) stays free. This path charged nothing at all
            // until now, while FarmPanel's unused path always did.
            if (WithShovel())
            {
                FillIn();
                return;
            }

            if (state == WorldFarmTileState.Tilled)
            {
                if (ActiveFarmStaminaBridge.CanAfford(ActiveFarmStaminaRules.Plant)
                    && ActivePlantingSystem.TryPlantOnTile(this))
                {
                    ActiveFarmStaminaBridge.SpendAfterSuccess(ActiveFarmStaminaRules.Plant);
                    HeroWork.Sow(gameObject);
                }

                return;
            }

            if (TryTreatFungusOnInteract())     // season plan §9.3 — Fungicide in the bag cures a sick crop
            {
                return;
            }

            if (ActiveWateringRules.CanWater(state))
            {
                if (ActiveFarmStaminaBridge.CanAfford(ActiveFarmStaminaRules.Water)
                    && ActiveWateringSystem.TryWaterOnTile(this))
                {
                    ActiveFarmStaminaBridge.SpendAfterSuccess(ActiveFarmStaminaRules.Water);
                }

                return;
            }

            if (state == WorldFarmTileState.Ready)
            {
                string fruit = harvestItemId;
                if (ActiveFarmStaminaBridge.CanAfford(ActiveFarmStaminaRules.Harvest)
                    && ActiveHarvestSystem.TryHarvestOnTile(this))
                {
                    ActiveFarmStaminaBridge.SpendAfterSuccess(ActiveFarmStaminaRules.Harvest);
                    HeroWork.Harvest(gameObject, fruit);
                }

                return;
            }

            ErrorToastBridge.Show(ApproachPrompt());
        }

        // An empty bed is levelled again with the shovel; the ground is open ground from then on.
        private bool WithShovel() => state == WorldFarmTileState.Tilled && FarmToolSystem.IsEquippedTool(WorldFarmTileRules.ShovelToolId);

        private void FillIn()
        {
            if (FarmToolSystem.ResolveEquippedGatherOutcome(WorldFarmTileRules.ShovelToolId) == FarmGatherOutcome.ToolBroken)
            {
                ErrorToastBridge.Show("Shovel is broken — repair it");
                return;
            }

            string shovel = FarmToolSystem.ResolveEquippedToolId();
            FarmToolDurabilityWearBridge.ApplyWear(shovel, WorldFarmTileRules.ShovelDurabilityCost);
            HeroWork.With(shovel, transform.position);
            GetComponentInParent<WorldFarmTillController>()?.Forget(WorldFarmTileRules.CellOf(transform.position));
            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
            UIManager.Instance?.ShowPrompt(string.Empty);
            ErrorToastBridge.Show("Soil filled in");
            Destroy(gameObject);
        }

        /// <summary>Called by <see cref="ActivePlantingSystem"/> after seed is consumed from the hero bag.</summary>
        public void ApplyPlanted(string seedItemId, CropDefinition crop)
        {
            if (string.IsNullOrWhiteSpace(seedItemId) || string.IsNullOrEmpty(crop.CropId))
            {
                return;
            }

            ClearFungusState();
            plantedSeedItemId = seedItemId.Trim();
            plantedCropId = crop.CropId;
            harvestItemId = string.IsNullOrWhiteSpace(crop.HarvestItemId) ? crop.CropId : crop.HarvestItemId;
            harvestYieldCount = Mathf.Max(1, crop.YieldCount);
            ApplyGrowthData(WorldFarmTileGrowthData.ResetForNewCrop(crop.GrowDays, crop.CropId));
        }

        /// <summary>Called by <see cref="WateringCanAction"/> after charge is consumed.</summary>
        public void ApplyWatered()
        {
            WorldFarmTileGrowthData data = GetGrowthData();
            WorldFarmTileGrowthBridge.ApplyManualWater(ref data);
            ApplyGrowthData(data);
        }

        /// <summary>Called by <see cref="ActiveHarvestSystem"/> after harvest is added to the hero bag.</summary>
        public void ApplyHarvested()
        {
            ClearFungusState();
            plantedSeedItemId = string.Empty;
            plantedCropId = string.Empty;
            harvestItemId = string.Empty;
            harvestYieldCount = 1;
            requiredGrowthDays = 1;
            elapsedGrowthDays = 0;
            plotGrowthProgress = 0f;
            wateredForGrowthToday = false;
            consecutiveDryDays = 0;
            isWilted = false;
            lastGrowthDayIndex = 0;
            SetState(WorldFarmTileState.Tilled);
        }

        /// <summary>§WorldFarmTile save — capture runtime tile for <see cref="GameSaveFile.worldFarmTiles"/>.</summary>
        public WorldFarmTileSnapshot BuildSnapshot()
        {
            Vector3 pos = transform.position;
            return new WorldFarmTileSnapshot
            {
                worldX = pos.x,
                worldY = pos.y,
                state = state.ToString(),
                plantedSeedItemId = plantedSeedItemId ?? string.Empty,
                plantedCropId = plantedCropId ?? string.Empty,
                harvestItemId = harvestItemId ?? string.Empty,
                harvestYieldCount = harvestYieldCount,
                requiredGrowthDays = requiredGrowthDays,
                elapsedGrowthDays = elapsedGrowthDays,
                plotGrowthProgress = plotGrowthProgress,
                wateredForGrowthToday = wateredForGrowthToday,
                consecutiveDryDays = consecutiveDryDays,
                isWilted = isWilted,
                lastGrowthDayIndex = lastGrowthDayIndex,
                fungusSeverity = FungusSeverityForSave(),
                fungusDaysSinceInfection = fungusDaysSinceInfection
            };
        }

        /// <summary>§WorldFarmTile save — restore tile after load (spawned by <see cref="WorldFarmTileSaveBridge"/>).</summary>
        public void RestoreFromSnapshot(WorldFarmTileSnapshot snap)
        {
            if (snap == null)
            {
                return;
            }

            // Saves from before the plots became smaller hold whole-unit places; each moves to the nearest cell, no two to the same one.
            transform.position = WorldFarmTileRules.CentreOf(WorldFarmTileRules.CellOf(new Vector3(snap.worldX, snap.worldY, 0f)));
            transform.localScale = Vector3.one * WorldFarmTileRules.CellSize;

            if (!Enum.TryParse(snap.state, out WorldFarmTileState loadedState))
            {
                loadedState = WorldFarmTileState.Tilled;
            }

            plantedSeedItemId = snap.plantedSeedItemId ?? string.Empty;
            plantedCropId = snap.plantedCropId ?? string.Empty;
            harvestItemId = snap.harvestItemId ?? string.Empty;
            harvestYieldCount = Mathf.Max(1, snap.harvestYieldCount);
            RestoreFungusFromSnapshot(snap);

            if (!string.IsNullOrWhiteSpace(plantedCropId))
            {
                CropCatalog.EnsureLoaded();
            }

            EnsureCollider();
            SpriteRenderer sr = EnsureSpriteRenderer();
            if (sr != null)
            {
                sr.sprite = GetWhiteSprite();
                sr.sortingOrder = 40;
            }

            ApplyGrowthData(new WorldFarmTileGrowthData
            {
                state = loadedState,
                cropId = plantedCropId,
                requiredGrowthDays = Mathf.Max(1, snap.requiredGrowthDays),
                elapsedGrowthDays = snap.elapsedGrowthDays,
                plotGrowthProgress = snap.plotGrowthProgress,
                wateredForGrowthToday = snap.wateredForGrowthToday,
                consecutiveDryDays = snap.consecutiveDryDays,
                isWilted = snap.isWilted,
                lastGrowthDayIndex = snap.lastGrowthDayIndex
            });
        }

        private void HandleDayAdvanced(int dayIndex)
        {
            WorldFarmTileGrowthData data = GetGrowthData();
            WorldFarmTileGrowthBridge.AdvanceDay(ref data, dayIndex, dailyCycle);
            ApplyGrowthData(data);
            HandleDayAdvancedFungus(dayIndex);  // season plan §9 — the morning after HeavyRain, once for every tile
        }

        private WorldFarmTileGrowthData GetGrowthData()
        {
            return new WorldFarmTileGrowthData
            {
                state = state,
                cropId = plantedCropId,
                requiredGrowthDays = requiredGrowthDays,
                elapsedGrowthDays = elapsedGrowthDays,
                plotGrowthProgress = plotGrowthProgress,
                wateredForGrowthToday = wateredForGrowthToday,
                consecutiveDryDays = consecutiveDryDays,
                isWilted = isWilted,
                lastGrowthDayIndex = lastGrowthDayIndex
            };
        }

        private void ApplyGrowthData(WorldFarmTileGrowthData data)
        {
            state = data.state;
            plantedCropId = data.cropId ?? string.Empty;
            requiredGrowthDays = data.requiredGrowthDays;
            elapsedGrowthDays = data.elapsedGrowthDays;
            plotGrowthProgress = data.plotGrowthProgress;
            wateredForGrowthToday = data.wateredForGrowthToday;
            consecutiveDryDays = data.consecutiveDryDays;
            isWilted = data.isWilted;
            lastGrowthDayIndex = data.lastGrowthDayIndex;
            ApplyStateVisual();
            Register();
        }

        private void RebindDailyCycle()
        {
            DailyCycleSystem next = DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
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

        private void SetState(WorldFarmTileState next)
        {
            state = next;
            ApplyStateVisual();
            Register();
        }

        private void ApplyStateVisual()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                return;
            }

            sr.color = state switch
            {
                WorldFarmTileState.Untilled => UntilledColor,
                WorldFarmTileState.Tilled => TilledColor,
                WorldFarmTileState.Seeded => SeededColor,
                WorldFarmTileState.Growing => isWilted ? SeededColor : GrowingColor,
                WorldFarmTileState.Ready => ReadyColor,
                _ => TilledColor
            };
            ApplyFungusVisual();
        }

        private void Register()
        {
            if (!playerNearby)
            {
                return;
            }

            offeredFill = WithShovel();
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                interactionPriority,
                "E",
                ActionVerb());
        }

        private bool CanInteract() => playerNearby;

        private string ActionVerb()
        {
            if (state == WorldFarmTileState.Untilled)
            {
                return "Till";
            }

            if (state == WorldFarmTileState.Tilled)
            {
                if (WithShovel()) return "Fill in";
                return "Plant";
            }

            string fungusVerb = FungusVerbOrNull();
            if (fungusVerb != null)
            {
                return fungusVerb;
            }

            if (ActiveWateringRules.CanWater(state))
            {
                return "Water";
            }

            if (state == WorldFarmTileState.Ready)
            {
                return "Harvest";
            }

            return "Farm";
        }

        private string ApproachPrompt()
        {
            string fungusPrompt = FungusPromptOrNull();
            if (fungusPrompt != null)
            {
                return fungusPrompt;
            }

            if (state == WorldFarmTileState.Untilled)
            {
                return "Press E to till (needs Hoe equipped)";
            }

            if (state == WorldFarmTileState.Tilled)
            {
                return "Tilled soil — equip a seed to plant, or a Shovel to fill it in";
            }

            if (state == WorldFarmTileState.Seeded)
            {
                return "Seeded — equip Watering Can (RMB in bag) then press E to water";
            }

            if (state == WorldFarmTileState.Growing)
            {
                if (isWilted)
                {
                    return "Wilted — equip Watering Can, press E to water";
                }

                int displayDay = Mathf.Clamp(elapsedGrowthDays + 1, 1, Mathf.Max(1, requiredGrowthDays));
                return $"Growing day {displayDay}/{requiredGrowthDays} — equip Watering Can, press E";
            }

            if (state == WorldFarmTileState.Ready)
            {
                return "Ready to harvest — press E to collect";
            }

            return "Farm plot";
        }

        private SpriteRenderer EnsureSpriteRenderer()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            return sr != null ? sr : gameObject.AddComponent<SpriteRenderer>();
        }

        private void EnsureCollider()
        {
            if (GetComponent<Collider2D>() == null)
            {
                BoxCollider2D col = gameObject.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                col.size = new Vector2(1.05f, 1.05f);
            }

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }

            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
        }

        private static bool IsPlayer(Collider2D other) =>
            other != null && (other.CompareTag("Player") || other.transform.CompareTag("Player"));

        private static Sprite s_white;

        private static Sprite GetWhiteSprite()
        {
            if (s_white != null)
            {
                return s_white;
            }

            Texture2D t = Texture2D.whiteTexture;
            s_white = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 4f);
            return s_white;
        }
    }
}
