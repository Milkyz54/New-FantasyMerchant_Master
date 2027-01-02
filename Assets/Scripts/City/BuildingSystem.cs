using System;
using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    [DisallowMultipleComponent]
    public class BuildingSystem : MonoBehaviour
    {
        public static BuildingSystem Instance { get; private set; }

        [SerializeField] private TimeSystem timeSystem;

        private ILedgerSystem ledger;
        private IInventorySystem inventory;
        private readonly List<PlacedBuilding> placed = new List<PlacedBuilding>();
        private readonly Dictionary<string, int> countByBuildingId =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, GameObject> placementVisualByGuid =
            new Dictionary<string, GameObject>(StringComparer.Ordinal);
        private FarmPlotSnapshot[] transientFarmPlotSnapshots;

        /// <summary>Shared 1×1 white tex — AF001 uses PPU=1 so one sprite unit = 1 world unit before <see cref="Transform.localScale"/>.</summary>
        private static Texture2D _af001OneByOneWhite;

        private static Texture2D GetAf001OneByOneWhiteTexture()
        {
            if (_af001OneByOneWhite == null)
            {
                _af001OneByOneWhite = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                _af001OneByOneWhite.SetPixel(0, 0, Color.white);
                _af001OneByOneWhite.Apply(false, false);
            }

            return _af001OneByOneWhite;
        }

        public event Action PlacementsChanged;

        [Serializable]
        public class PlacedBuilding
        {
            public string instanceGuid;
            public string buildingId;
            public float worldX;
            public float worldY;
            public float worldZ;
            public string placementSceneName;
            /// <summary>V9 §21.3 — damaged by Ape sabotage; no income/opex until repaired.</summary>
            public bool isDamaged;
            /// <summary>V9 §21.4 — gold invested (purchase + upgrades); 0 = unknown (legacy), resolved on use.</summary>
            public int cumulativeInvestGold;
            /// <summary>The day it was placed, for a building that lasts a number of days (RD001 "30d").</summary>
            public int placedDay;
            /// <summary>How far a workshop is with its goods, in days (BuildingProduction).</summary>
            public float workDays;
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
            BuildingDataCatalog.EnsureLoaded();
            ledger = LedgerSystem.Instance;
            inventory = InventorySystem.Instance;
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleMainSceneLoaded;
            SceneManager.sceneUnloaded += HandleSceneUnloaded;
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
            SceneManager.sceneLoaded -= HandleMainSceneLoaded;
            SceneManager.sceneUnloaded -= HandleSceneUnloaded;
            if (timeSystem != null)
            {
                timeSystem.OnHourChanged -= HandleHourChanged;
            }
        }

        private void HandleMainSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!IsBuildingPlacementScene(scene.name))
            {
                return;
            }

            ResyncPlacementVisualsFromRuntimeState();
            if (transientFarmPlotSnapshots != null && transientFarmPlotSnapshots.Length > 0)
            {
                RestoreFarmPlotsFromSnapshots(transientFarmPlotSnapshots);
            }
        }

        private static bool IsBuildingPlacementScene(string sceneName)
        {
            return string.Equals(sceneName, "Main", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(sceneName, CityNavContext.CityIndoorSceneName, StringComparison.OrdinalIgnoreCase);
        }

        private void HandleSceneUnloaded(Scene scene)
        {
            if (!string.Equals(scene.name, "Main", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Preserve in-memory FP001 crop states across Main <-> Barn scene switches.
            FarmPlotSnapshot[] captured = CaptureFarmPlotsForSave();
            // Do not overwrite a valid cache with an empty late-unload capture.
            if (captured != null && captured.Length > 0)
            {
                transientFarmPlotSnapshots = captured;
            }
        }

        /// <summary>Force-capture FP001 runtime states before explicit scene transitions (e.g. entering Barn).</summary>
        public void CacheTransientFarmPlotsNow()
        {
            transientFarmPlotSnapshots = CaptureFarmPlotsForSave();
        }

        /// <summary>
        /// Recreates world markers for every runtime placement (e.g. after loading Main again — visuals are scene-bound).
        /// </summary>
        public void ResyncPlacementVisualsFromRuntimeState()
        {
            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            ClearAllPlacementVisuals();
            for (int i = 0; i < placed.Count; i++)
            {
                PlacedBuilding p = placed[i];
                if (p == null || string.IsNullOrWhiteSpace(p.buildingId))
                {
                    continue;
                }

                if (!BuildingDataCatalog.TryGetBuilding(p.buildingId, out BuildingEntryJson def) || def == null)
                {
                    continue;
                }

                if (!BuildingPlacementVisualScope.BelongsToActiveScene(p.placementSceneName))
                {
                    continue;
                }

                SpawnPlacementWorldMarker(p, def);
            }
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
            if (UnityEngine.Object.FindFirstObjectByType<BuildingSystem>() != null)
            {
                return;
            }

            new GameObject(nameof(BuildingSystem)).AddComponent<BuildingSystem>();
        }

        public IReadOnlyList<PlacedBuilding> GetPlacedBuildings()
        {
            return placed;
        }

        /// <summary>V9 §21.3 — true when the placed instance is damaged.</summary>
        public bool IsPlacedDamaged(string instanceGuid)
        {
            PlacedBuilding p = FindPlaced(instanceGuid);
            return p != null && p.isDamaged;
        }

        /// <summary>V9 §21.3 — sets the damaged flag. Returns true only when the flag actually changed.</summary>
        public bool SetPlacedDamaged(string instanceGuid, bool damaged)
        {
            PlacedBuilding p = FindPlaced(instanceGuid);
            if (p == null || p.isDamaged == damaged)
            {
                return false;
            }

            p.isDamaged = damaged;
            PlacementsChanged?.Invoke();
            return true;
        }

        /// <summary>V9 §21.3 — number of damaged placed instances of <paramref name="buildingId"/> (income consumers subtract this).</summary>
        public int CountDamagedForBuildingId(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return 0;
            }

            string key = buildingId.Trim();
            int count = 0;
            for (int i = 0; i < placed.Count; i++)
            {
                PlacedBuilding p = placed[i];
                if (p != null && p.isDamaged && string.Equals(p.buildingId, key, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Guids of placed instances that are currently damaged.</summary>
        public List<string> GetDamagedPlacedGuids()
        {
            var guids = new List<string>();
            for (int i = 0; i < placed.Count; i++)
            {
                PlacedBuilding p = placed[i];
                if (p != null && p.isDamaged && !string.IsNullOrWhiteSpace(p.instanceGuid))
                {
                    guids.Add(p.instanceGuid);
                }
            }

            return guids;
        }

        /// <summary>V9 §21.4 — repair cost = 40% of cumulative investment (TARGET, playtest before locking). Integer percent avoids float rounding.</summary>
        public const int RepairInvestPercent = 40;

        /// <summary>
        /// V9 §21.4 — purchase price + upgrade gold up to the current tier (no hearts).
        /// Legacy placements (0) fall back to the BuildingDB npcBuyPrice of the current id.
        /// </summary>
        public static int ResolveCumulativeInvestGold(PlacedBuilding p)
        {
            if (p == null)
            {
                return 0;
            }

            if (p.cumulativeInvestGold > 0)
            {
                return p.cumulativeInvestGold;
            }

            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(p.buildingId, out BuildingEntryJson def) && def != null
                ? Mathf.Max(0, def.npcBuyPrice)
                : 0;
        }

        /// <summary>V9 §21.4 — repairCost = floor(0.40 × (build price + upgrade gold to current tier)); hearts excluded.</summary>
        public static int ComputeRepairCost(int cumulativeInvestGold)
        {
            long invest = Mathf.Max(0, cumulativeInvestGold);
            return (int)(invest * RepairInvestPercent / 100L);
        }

        /// <summary>V9 §21.4 — gold to repair one damaged placed building; false when not damaged / unknown.</summary>
        public bool TryGetPlacedRepairCost(string instanceGuid, out int goldCost)
        {
            goldCost = 0;
            PlacedBuilding p = FindPlaced(instanceGuid);
            if (p == null || !p.isDamaged)
            {
                return false;
            }

            goldCost = ComputeRepairCost(ResolveCumulativeInvestGold(p));
            return true;
        }

        /// <summary>
        /// V9 §21.4 — repairs one damaged building (individually, no interest), paying through Ledger "BuildingRepair".
        /// A second call on the same building is a no-op (not damaged), so repair is never charged twice.
        /// </summary>
        public bool TryRepairPlaced(string instanceGuid)
        {
            ResolveServices();
            if (!TryGetPlacedRepairCost(instanceGuid, out int cost) || ledger == null)
            {
                return false;
            }

            if (cost > 0 && !ledger.TryRecordExpense("BuildingRepair", cost))
            {
                return false;
            }

            return SetPlacedDamaged(instanceGuid, false);
        }

        private PlacedBuilding FindPlaced(string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return null;
            }

            string guid = instanceGuid.Trim();
            for (int i = 0; i < placed.Count; i++)
            {
                if (placed[i] != null && string.Equals(placed[i].instanceGuid, guid, StringComparison.Ordinal))
                {
                    return placed[i];
                }
            }

            return null;
        }

        public int GetCountForBuildingId(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return 0;
            }

            return countByBuildingId.TryGetValue(buildingId.Trim(), out int c) ? c : 0;
        }

        public bool TryBuyFromNpc(string buildingId, PlayerStats playerStats = null)
        {
            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            bool hasDef = BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def);
            if (!hasDef || ledger == null || inventory == null)
            {
                Debug.Log($"[NpcShop] TryBuyFromNpc(\"{buildingId}\"): return false — TryGetBuilding={hasDef}, ledger={(ledger != null)}, inventory={(inventory != null)}.");
                return false;
            }

            if (playerStats == null)
            {
                playerStats = PlayerStats.Instance;
            }

            int merchantLevel = NpcShopBuildingMerchantLevelBridge.ResolveForBuildingShopGate();
            int heroLevel = FantasyMerchant.Hero.HeroBuildingUnlockBridge.ResolveActiveHeroLevel();
            if (!FantasyMerchant.Hero.HeroBuildingUnlockBridge.MeetsDualGate(def, merchantLevel, heroLevel))
            {
                Debug.Log(
                    $"[NpcShop] TryBuyFromNpc(\"{buildingId}\"): return false — Dual Gate (merchant {merchantLevel}/{def.unlockLevel}, hero {heroLevel}/{def.heroUnlockLevel}).");
                return false;
            }

            if (CityScoreManager.Instance != null && CityScoreManager.Instance.BlocksNewBuildingPurchases())
            {
                Debug.Log($"[NpcShop] TryBuyFromNpc(\"{buildingId}\"): return false — BlocksNewBuildingPurchases() is true.");
                return false;
            }

            int price = Mathf.Max(0, def.npcBuyPrice);
            string heroId = FantasyMerchant.Inventory.HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            if (!FantasyMerchant.Inventory.HeroInventoryBagSpaceRules.CanFit(heroId, def.id, 1))
            {
                Debug.Log($"[NpcShop] TryBuyFromNpc(\"{buildingId}\"): return false — hero bag full for '{def.id}'.");
                return false;
            }

            if (!ledger.TryRecordExpense("NpcBuildingBuy", price))
            {
                Debug.Log($"[NpcShop] TryBuyFromNpc(\"{buildingId}\"): return false — TryRecordExpense(\"NpcBuildingBuy\", {price}) failed (gold or ledger rejected).");
                return false;
            }

            if (!FantasyMerchant.Inventory.HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(def.id, 1))
            {
                Debug.Log($"[NpcShop] TryBuyFromNpc(\"{buildingId}\"): return false — hero bag grant failed for '{def.id}'.");
                return false;
            }
            FantasyMerchant.Economy.MerchantExpBuildingBuyBridge.OnBuildingPurchased(def.id);
            Debug.Log($"[NpcShop] TryBuyFromNpc(\"{buildingId}\"): return true — paid {price}G, hero bag +1 '{def.id}'.");
            return true;
        }

        public bool TryPlaceFromInventory(string buildingId)
        {
            return TryPlaceFromInventory(buildingId, null);
        }

        /// <summary>
        /// Removes one building item from inventory and registers a placed instance (buffs, OPEX, pens).
        /// When <paramref name="worldSpawnPosition"/> is set, stores world coordinates on <see cref="PlacedBuilding"/> and spawns a world marker (save/load).
        /// </summary>
        public bool TryPlaceFromInventory(string buildingId, Vector3? worldSpawnPosition)
        {
            if (FantasyMerchant.Utilities.UtilityBlueprintPlacementGateBridge.IsUtilityBuildingId(buildingId))
            {
                return FantasyMerchant.Utilities.UtilityBlueprintPlacementGateBridge.TryPlaceUtilityBuilding(
                    buildingId,
                    worldSpawnPosition);
            }

            if (Application.isPlaying && !BuildingPlacementSceneRules.IsPlacementAllowedInActiveScene(buildingId))
            {
                return false;
            }

            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            if (!BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def) || inventory == null)
            {
                return false;
            }

            if (!inventory.RemoveItem(def.id, 1))
            {
                return false;
            }

            var pb = new PlacedBuilding
            {
                instanceGuid = Guid.NewGuid().ToString("N"),
                buildingId = def.id,
                placementSceneName = BuildingPlacementVisualScope.CaptureActiveSceneName(),
                cumulativeInvestGold = Mathf.Max(0, def.npcBuyPrice),
                placedDay = ResearchBuildingRules.Today()
            };
            if (worldSpawnPosition.HasValue)
            {
                Vector3 w = worldSpawnPosition.Value;
                w.z = 0f;
                pb.worldX = w.x;
                pb.worldY = w.y;
                pb.worldZ = w.z;
            }

            placed.Add(pb);
            AddCount(def.id, 1);
            if (string.Equals(def.id, AnimalFarmSystem.LivestockPenBuildingId, StringComparison.OrdinalIgnoreCase))
            {
                AnimalFarmSystem farm = AnimalFarmSystem.Instance;
                if (farm == null)
                {
                    farm = UnityEngine.Object.FindFirstObjectByType<AnimalFarmSystem>();
                }

                farm?.TryRegisterPen(pb.instanceGuid, def.id);
            }

            CityPhaseProgress.Check();
            PlacementsChanged?.Invoke();
            if (worldSpawnPosition.HasValue)
            {
                SpawnPlacementWorldMarker(pb, def);
            }

            return true;
        }

        /// <summary>Spawns or replaces the world-space sprite marker for one placement (restore, resync, new place).</summary>
        private void SpawnPlacementWorldMarker(PlacedBuilding pb, BuildingEntryJson def)
        {
            if (pb == null || def == null || string.IsNullOrWhiteSpace(pb.instanceGuid))
            {
                return;
            }

            if (Application.isPlaying && !BuildingPlacementVisualScope.BelongsToActiveScene(pb.placementSceneName))
            {
                return;
            }

            string guid = pb.instanceGuid.Trim();
            RemovePlacementVisual(guid);

            string suffix = guid.Length >= 8 ? guid.Substring(0, 8) : guid;
            bool isLivestockPen = string.Equals(
                def.id,
                AnimalFarmSystem.LivestockPenBuildingId,
                StringComparison.OrdinalIgnoreCase);
            bool isFarmPlot = string.Equals(
                def.id,
                FarmPlotWorldInteract.FarmPlotBuildingId,
                StringComparison.OrdinalIgnoreCase);
            GameObject go = new GameObject($"Placed_{def.id}_{suffix}");
            Vector3 pos = new Vector3(pb.worldX, pb.worldY, pb.worldZ);
            go.transform.position = pos;
            float scale;
            if (isLivestockPen)
            {
                scale = 3.5f;
            }
            else if (isFarmPlot)
            {
                scale = 2f;
            }
            else
            {
                float sizeHint = Mathf.Max(1f, def.gridW + def.gridH) * 0.12f;
                scale = Mathf.Clamp(sizeHint, 0.35f, 2.5f);
            }

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            if (CommercialPadPlacedBuildingVisualBridge.TryConfigurePlacedMarker(
                    sr,
                    def,
                    pos,
                    pb.placementSceneName))
            {
                CommercialPadPlacedBuildingClickSpawnBridge.EnsureSpawnedMarkerClickable(go, def, guid);
                placementVisualByGuid[guid] = go;
                FantasyMerchant.World.WorldMovementPlacedFootprintSolidBridge.Apply(go, def); // V9 §20.4 footprint solid
                BuildingPlacementSceneRules.AttachMarkerToActivePlacementScene(go);
                FantasyMerchant.World.WorldArtDresser.AtOnce(go);
                return;
            }

            go.transform.localScale = new Vector3(scale, scale, 1f);

            if (isLivestockPen || isFarmPlot)
            {
                Texture2D t1 = GetAf001OneByOneWhiteTexture();
                sr.sprite = Sprite.Create(
                    t1,
                    new Rect(0f, 0f, t1.width, t1.height),
                    new Vector2(0.5f, 0.5f),
                    1f);
            }
            else
            {
                Texture2D t = Texture2D.whiteTexture;
                sr.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 64f);
            }

            sr.color = isFarmPlot
                ? new Color(0.35f, 0.55f, 0.3f, 0.95f)
                : new Color(0.42f, 0.76f, 0.88f, 0.92f);
            sr.sortingOrder = 42;
            placementVisualByGuid[guid] = go;
            FantasyMerchant.World.WorldMovementPlacedFootprintSolidBridge.Apply(go, def); // V9 §20.4 footprint solid
            BuildingPlacementSceneRules.AttachMarkerToActivePlacementScene(go);

#if UNITY_EDITOR
            if (isLivestockPen)
            {
                Bounds b = sr.bounds;
                const float expected = 3.5f;
                if (Mathf.Abs(b.size.x - expected) > 0.2f || Mathf.Abs(b.size.y - expected) > 0.2f)
                {
                    Debug.LogWarning(
                        $"[BuildingSystem] AF001 marker bounds.size={b.size} (expected ~({expected}, {expected})) on {go.name}.",
                        go);
                }
            }
#endif
            if (isLivestockPen)
            {
                AttachLivestockBarnEntranceTrigger(go, pb);
                LivestockPenWorldSlotsController slots =
                    go.GetComponent<LivestockPenWorldSlotsController>() ??
                    go.AddComponent<LivestockPenWorldSlotsController>();
                slots.Configure(guid);
            }
            else if (isFarmPlot)
            {
                AttachFarmPlotTrigger(go);
                FarmPlotWorldInteract plot =
                    go.GetComponent<FarmPlotWorldInteract>() ??
                    go.AddComponent<FarmPlotWorldInteract>();
                plot.Configure(guid);
                FarmPlotVisual visual = go.GetComponent<FarmPlotVisual>();
                if (visual == null)
                {
                    go.AddComponent<FarmPlotVisual>();
                }
            }

            FantasyMerchant.World.WorldArtDresser.AtOnce(go);
        }

        private static void AttachFarmPlotTrigger(GameObject plotRoot)
        {
            if (plotRoot == null)
            {
                return;
            }

            BoxCollider2D box = plotRoot.GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = plotRoot.AddComponent<BoxCollider2D>();
            }

            box.isTrigger = true;
            box.offset = Vector2.zero;
            box.size = new Vector2(1.1f, 1.1f);
        }

        private static void AttachLivestockBarnEntranceTrigger(GameObject penVisualRoot, PlacedBuilding pb)
        {
            if (penVisualRoot == null || pb == null || string.IsNullOrWhiteSpace(pb.instanceGuid))
            {
                return;
            }

            SpriteRenderer sr = penVisualRoot.GetComponent<SpriteRenderer>();
            BoxCollider2D box = penVisualRoot.GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = penVisualRoot.AddComponent<BoxCollider2D>();
            }

            box.isTrigger = true;

            if (sr != null && sr.sprite != null)
            {
                Bounds b = sr.bounds;
                Transform t = penVisualRoot.transform;
                Vector3 lossy = t.lossyScale;
                float sx = Mathf.Max(1e-4f, Mathf.Abs(lossy.x));
                float sy = Mathf.Max(1e-4f, Mathf.Abs(lossy.y));
                box.size = new Vector2(b.size.x / sx, b.size.y / sy);
                Vector3 localCenter = t.InverseTransformPoint(b.center);
                box.offset = new Vector2(localCenter.x, localCenter.y);
            }
            else
            {
                box.offset = Vector2.zero;
                box.size = new Vector2(1.65f, 1.2f);
            }

            LivestockBarnEntrance ent = penVisualRoot.GetComponent<LivestockBarnEntrance>();
            if (ent != null)
            {
                Destroy(ent);
            }

            LivestockBarnEntrancePortalBridge.EnsurePortal(penVisualRoot.transform, pb.instanceGuid, box.size);
        }

        private void RemovePlacementVisual(string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return;
            }

            string key = instanceGuid.Trim();
            if (placementVisualByGuid.TryGetValue(key, out GameObject go) && go != null)
            {
                PlacedBuildingMarkerDestroyBridge.DestroyMarker(go);
            }

            placementVisualByGuid.Remove(key);
        }

        private void ClearAllPlacementVisuals()
        {
            foreach (KeyValuePair<string, GameObject> pair in placementVisualByGuid)
            {
                if (pair.Value != null)
                {
                    if (Application.isPlaying)
                    {
                        Destroy(pair.Value);
                    }
                    else
                    {
                        DestroyImmediate(pair.Value);
                    }
                }
            }

            placementVisualByGuid.Clear();
        }

        public bool TrySellBackPlaced(string instanceGuid)
        {
            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            if (string.IsNullOrWhiteSpace(instanceGuid) || ledger == null || IsPlacedDamaged(instanceGuid))
            {
                return false;
            }

            for (int i = 0; i < placed.Count; i++)
            {
                if (placed[i] != null && string.Equals(placed[i].instanceGuid, instanceGuid, StringComparison.Ordinal))
                {
                    string bid = placed[i].buildingId;
                    if (!BuildingDataCatalog.TryGetBuilding(bid, out BuildingEntryJson def))
                    {
                        return false;
                    }

                    AnimalFarmSystem farm = AnimalFarmSystem.Instance;
                    if (farm == null)
                    {
                        farm = UnityEngine.Object.FindFirstObjectByType<AnimalFarmSystem>();
                    }

                    farm?.RemovePenRefundContents(instanceGuid);
                    RemovePlacementVisual(instanceGuid);

                    int refund = Mathf.Max(0, def.sellBackPrice);
                    placed.RemoveAt(i);
                    AddCount(bid, -1);
                    ledger.RecordIncome("BuildingSellBack", refund);
                    PlacementsChanged?.Invoke();
                    return true;
                }
            }

            return false;
        }

        /// <summary>Removes a placed instance and returns one item to inventory (no sell-back gold).</summary>
        public bool TryReturnPlacedToInventory(string instanceGuid)
        {
            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            if (string.IsNullOrWhiteSpace(instanceGuid) || inventory == null)
            {
                return false;
            }

            for (int i = 0; i < placed.Count; i++)
            {
                if (placed[i] == null || !string.Equals(placed[i].instanceGuid, instanceGuid, StringComparison.Ordinal))
                {
                    continue;
                }

                string bid = placed[i].buildingId;
                if (IsPlacedDamaged(instanceGuid) || PlacedBuildingDemolishBridge.Timed(bid)
                    || !BuildingPlacedReturnToHeroBagBridge.CanFitInActiveHeroBag(bid))
                {
                    return false;
                }

                AnimalFarmSystem farm = AnimalFarmSystem.Instance;
                if (farm == null)
                {
                    farm = UnityEngine.Object.FindFirstObjectByType<AnimalFarmSystem>();
                }

                farm?.RemovePenRefundContents(instanceGuid);
                if (!BuildingPlacedReturnToHeroBagBridge.TryGrantReturnedBuilding(bid))
                {
                    return false;
                }

                RemovePlacementVisual(instanceGuid);
                placed.RemoveAt(i);
                AddCount(bid, -1);
                PlacementsChanged?.Invoke();
                return true;
            }

            return false;
        }

        public bool TrySellFromInventory(string buildingId, int quantity)
        {
            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            if (inventory == null || ledger == null || quantity <= 0 ||
                !BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def))
            {
                return false;
            }

            if (inventory.GetCount(def.id) < quantity)
            {
                return false;
            }

            if (!inventory.RemoveItem(def.id, quantity))
            {
                return false;
            }

            int per = Mathf.Max(0, def.sellBackPrice);
            ledger.RecordIncome("BuildingSellBackInventory", per * quantity);
            return true;
        }

        /// <summary>
        /// V9 §3.3 #5 / I1 — opex is charged once per day by <see cref="DailySettlementCoordinator"/> via
        /// <see cref="ChargeDailyOpex"/>; the hourly charge below is kept but disabled (no payments at 06:00 etc.).
        /// </summary>
        public static readonly bool OpexSettledDaily = true;

        /// <summary>
        /// V9 I1 step 3 / K1 — charge one day of opex for every placed, non-damaged building.
        /// Daily amount = BuildingDB <c>opexPerDay</c> (C10; no ×24 of the legacy hourly <c>opexGold</c>).
        /// Returns the gold actually charged.
        /// </summary>
        public int ChargeDailyOpex(int dayIndex)
        {
            return ChargeDailyOpex(dayIndex, out _);
        }

        /// <summary>
        /// V9 K2 — same as <see cref="ChargeDailyOpex(int)"/>; <paramref name="unpaidGold"/> is the opex of buildings whose
        /// charge was refused for lack of gold (each building is all-or-nothing, E01). The caller records it as debt.
        /// </summary>
        public int ChargeDailyOpex(int dayIndex, out int unpaidGold)
        {
            unpaidGold = 0;
            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            if (ledger == null || placed.Count == 0)
            {
                return 0;
            }

            int charged = 0;
            for (int i = 0; i < placed.Count; i++)
            {
                PlacedBuilding p = placed[i];
                if (p == null || p.isDamaged || string.IsNullOrWhiteSpace(p.buildingId)
                    || !BuildingDataCatalog.TryGetBuilding(p.buildingId, out BuildingEntryJson def) || def == null)
                {
                    continue;
                }

                int daily = Mathf.Max(0, def.opexPerDay);
                if (daily <= 0)
                {
                    continue;
                }

                if (ledger.TryRecordExpense("BuildingOpex_" + def.id, daily))
                {
                    charged += daily;
                }
                else
                {
                    unpaidGold += daily;
                }
            }

            return charged;
        }

        private void HandleHourChanged(int _)
        {
            if (OpexSettledDaily)
            {
                return;
            }

            if (BuildingOpexLoadGuard.ShouldSuppressHourlyOpex)
            {
                return;
            }

            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            if (ledger == null || placed.Count == 0)
            {
                return;
            }

            for (int i = 0; i < placed.Count; i++)
            {
                PlacedBuilding p = placed[i];
                if (p == null || string.IsNullOrWhiteSpace(p.buildingId))
                {
                    continue;
                }

                // V9 §21.3 — damaged buildings are not charged opex until repaired.
                if (p.isDamaged)
                {
                    continue;
                }

                if (!BuildingDataCatalog.TryGetBuilding(p.buildingId, out BuildingEntryJson def))
                {
                    continue;
                }

                int interval = Mathf.Max(1, def.opexIntervalHours);
                int hourly = Mathf.CeilToInt(def.opexGold / (float)interval);
                if (hourly > 0)
                {
                    ledger.TryRecordExpense("BuildingOpex_" + def.id, hourly);
                }
            }
        }

        private void ResolveServices()
        {
            ledger = LedgerSystem.Instance;
            if (ledger == null)
            {
                ledger = UnityEngine.Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            }

            inventory = InventorySystem.Instance;
            if (inventory == null)
            {
                inventory = UnityEngine.Object.FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
            }
        }

        private void AddCount(string buildingId, int delta)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return;
            }

            string key = buildingId.Trim();
            countByBuildingId.TryGetValue(key, out int cur);
            int next = Mathf.Max(0, cur + delta);
            if (next == 0)
            {
                countByBuildingId.Remove(key);
            }
            else
            {
                countByBuildingId[key] = next;
            }
        }

        public bool TryUpgradePlaced(string instanceGuid, PlayerStats playerStats = null)
        {
            BuildingDataCatalog.EnsureLoaded();
            BuildingUpgradeRootJson up = BuildingDataCatalog.Upgrades;
            if (up?.rows == null || ledger == null || inventory == null)
            {
                return false;
            }

            for (int i = 0; i < placed.Count; i++)
            {
                PlacedBuilding p = placed[i];
                if (p == null || !string.Equals(p.instanceGuid, instanceGuid, StringComparison.Ordinal))
                {
                    continue;
                }

                for (int r = 0; r < up.rows.Length; r++)
                {
                    BuildingUpgradeRowJson row = up.rows[r];
                    if (row == null || !string.Equals(row.fromId, p.buildingId, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (playerStats == null)
                    {
                        playerStats = PlayerStats.Instance;
                    }

                    if (playerStats != null && playerStats.Level < row.requiredPlayerLevel)
                    {
                        return false;
                    }

                    int cost = Mathf.Max(0, row.goldCost);
                    if (!ledger.TryRecordExpense("BuildingUpgrade", cost))
                    {
                        return false;
                    }

                    p.cumulativeInvestGold = ResolveCumulativeInvestGold(p) + cost;
                    p.buildingId = row.toId;
                    AddCount(row.fromId, -1);
                    AddCount(row.toId, 1);
                    if (BuildingDataCatalog.TryGetBuilding(row.toId, out BuildingEntryJson grown))
                    {
                        SpawnPlacementWorldMarker(p, grown);                    // the bigger building stands there at once, not only after the next visit
                    }

                    PlacementsChanged?.Invoke();
                    return true;
                }
            }

            return false;
        }

        public PlacedBuildingSnapshot[] CapturePlacementsForSave()
        {
            var list = new List<PlacedBuildingSnapshot>(placed.Count);
            for (int i = 0; i < placed.Count; i++)
            {
                PlacedBuilding p = placed[i];
                if (p == null ||
                    string.IsNullOrWhiteSpace(p.instanceGuid) ||
                    string.IsNullOrWhiteSpace(p.buildingId))
                {
                    continue;
                }

                list.Add(new PlacedBuildingSnapshot
                {
                    instanceGuid = p.instanceGuid.Trim(),
                    buildingId = p.buildingId.Trim(),
                    worldX = p.worldX,
                    worldY = p.worldY,
                    worldZ = p.worldZ,
                    placementSceneName = p.placementSceneName,
                    isDamaged = p.isDamaged,
                    cumulativeInvestGold = Mathf.Max(0, p.cumulativeInvestGold),
                    placedDay = p.placedDay,
                    workDays = p.workDays
                });
            }

            return list.ToArray();
        }

        public FarmPlotSnapshot[] CaptureFarmPlotsForSave()
        {
            var list = new List<FarmPlotSnapshot>();
            var capturedGuids = new HashSet<string>(StringComparer.Ordinal);
            var farmPlotPlacements = new List<FarmPlotPlacementRef>();
            for (int i = 0; i < placed.Count; i++)
            {
                PlacedBuilding p = placed[i];
                if (p == null ||
                    string.IsNullOrWhiteSpace(p.instanceGuid) ||
                    !string.Equals(p.buildingId, FarmPlotWorldInteract.FarmPlotBuildingId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string guid = p.instanceGuid.Trim();
                farmPlotPlacements.Add(new FarmPlotPlacementRef
                {
                    instanceGuid = guid,
                    worldX = p.worldX,
                    worldY = p.worldY
                });

                if (!placementVisualByGuid.TryGetValue(guid, out GameObject go) || go == null)
                {
                    continue;
                }

                FarmPlotWorldInteract plot = go.GetComponent<FarmPlotWorldInteract>();
                if (plot == null)
                {
                    continue;
                }

                list.Add(plot.BuildSnapshot(p.worldX, p.worldY));
                capturedGuids.Add(guid);
            }

            FarmPlotPersistenceBridge.AppendMissingPlotSnapshots(list, capturedGuids, farmPlotPlacements);
            return list.ToArray();
        }

        /// <summary>Replace runtime placements from save. Pass null to leave current state unchanged.</summary>
        public void RestorePlacementsFromSave(PlacedBuildingSnapshot[] snapshots)
        {
            RestorePlacementsFromSave(snapshots, null);
        }

        /// <summary>Replace placements and apply optional farm plot state (FP001).</summary>
        public void RestorePlacementsFromSave(PlacedBuildingSnapshot[] snapshots, FarmPlotSnapshot[] farmPlots)
        {
            if (snapshots == null)
            {
                return;
            }

            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            placed.Clear();
            countByBuildingId.Clear();
            ClearAllPlacementVisuals();

            if (snapshots.Length == 0)
            {
                PlacementsChanged?.Invoke();
                return;
            }

            for (int i = 0; i < snapshots.Length; i++)
            {
                PlacedBuildingSnapshot s = snapshots[i];
                if (s == null ||
                    string.IsNullOrWhiteSpace(s.instanceGuid) ||
                    string.IsNullOrWhiteSpace(s.buildingId))
                {
                    continue;
                }

                if (!BuildingDataCatalog.TryGetBuilding(s.buildingId, out BuildingEntryJson def) || def == null)
                {
                    continue;
                }

                string guid = s.instanceGuid.Trim();
                string bid = def.id.Trim();
                var pb = new PlacedBuilding
                {
                    instanceGuid = guid,
                    buildingId = bid,
                    worldX = s.worldX,
                    worldY = s.worldY,
                    worldZ = s.worldZ,
                    placementSceneName = s.placementSceneName,
                    isDamaged = s.isDamaged,
                    cumulativeInvestGold = Mathf.Max(0, s.cumulativeInvestGold),
                    placedDay = s.placedDay,
                    workDays = Mathf.Max(0f, s.workDays)
                };
                placed.Add(pb);
                AddCount(bid, 1);
                if (string.Equals(bid, AnimalFarmSystem.LivestockPenBuildingId, StringComparison.OrdinalIgnoreCase))
                {
                    AnimalFarmSystem farm = AnimalFarmSystem.Instance;
                    if (farm == null)
                    {
                        farm = UnityEngine.Object.FindFirstObjectByType<AnimalFarmSystem>();
                    }

                    farm?.TryRegisterPen(guid, bid);
                }

                SpawnPlacementWorldMarker(pb, def);
            }

            RestoreFarmPlotsFromSnapshots(farmPlots);

            PlacementsChanged?.Invoke();
        }

        /// <summary>Applies saved FP001 plot state to existing placement markers (buildings must already be loaded).</summary>
        public void RestoreFarmPlotsFromSave(FarmPlotSnapshot[] farmPlots)
        {
            if (farmPlots == null || farmPlots.Length == 0)
            {
                return;
            }

            BuildingDataCatalog.EnsureLoaded();
            ResolveServices();
            RestoreFarmPlotsFromSnapshots(farmPlots);
        }

        private void RestoreFarmPlotsFromSnapshots(FarmPlotSnapshot[] farmPlots)
        {
            if (farmPlots == null || farmPlots.Length == 0)
            {
                return;
            }

            for (int i = 0; i < farmPlots.Length; i++)
            {
                FarmPlotSnapshot fs = farmPlots[i];
                if (fs == null || string.IsNullOrWhiteSpace(fs.instanceGuid))
                {
                    continue;
                }

                string guid = fs.instanceGuid.Trim();
                if (!placementVisualByGuid.TryGetValue(guid, out GameObject go) || go == null)
                {
                    continue;
                }

                FarmPlotWorldInteract plot = go.GetComponent<FarmPlotWorldInteract>();
                plot?.RestoreFromSnapshot(fs);

                Transform t = go.transform;
                t.position = new Vector3(fs.worldX, fs.worldY, t.position.z);
                for (int p = 0; p < placed.Count; p++)
                {
                    if (placed[p] != null && string.Equals(placed[p].instanceGuid, guid, StringComparison.Ordinal))
                    {
                        placed[p].worldX = fs.worldX;
                        placed[p].worldY = fs.worldY;
                        break;
                    }
                }
            }
        }
    }
}
