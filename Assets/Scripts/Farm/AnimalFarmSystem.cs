using System;
using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public enum AnimalFarmSlotPhase
    {
        Empty = 0,
        IdleNeedsFeed = 1,
        Producing = 2,
        ReadyToCollect = 3
    }

    [Serializable]
    public class AnimalFarmSlotState
    {
        public string animalDefId;
        public AnimalFarmSlotPhase phase = AnimalFarmSlotPhase.Empty;
        public int productionDaysAccumulated;
        public int lastFedDayIndex = -1;
        public int affection;
        /// <summary>§C-4 — consecutive mornings without feed (resets on feed).</summary>
        public int consecutiveUnfedDays;
    }

    [Serializable]
    public class AnimalPenState
    {
        public string instanceGuid;
        public string buildingId;
        public List<AnimalFarmSlotState> slots = new List<AnimalFarmSlotState>();
    }

    [DisallowMultipleComponent]
    public class AnimalFarmSystem : MonoBehaviour
    {
        public const string LivestockPenBuildingId = "AF001";

        public static AnimalFarmSystem Instance { get; private set; }

        /// <summary>Invoked at end of <see cref="HandleDayAdvanced"/> (after slot phases / summary lines update).</summary>
        public event Action<int> OnAfterAnimalFarmDayTick;

        private readonly Dictionary<string, AnimalPenState> pens =
            new Dictionary<string, AnimalPenState>(StringComparer.Ordinal);

        // Asked for again when it is gone: ??= would keep a destroyed one for ever.
        private InventorySystem inventory;
        private DailyCycleSystem dailyCycle;

        private readonly List<string> dailyAnimalSummaryLines = new List<string>();
        // Shared across runtime instance swaps (e.g., scene transitions) so daily summary doesn't lose collected-product lines.
        private static readonly List<string> SharedDailyAnimalCollectionLines = new List<string>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            inventory = InventorySystem.Instance;
        }

        private void OnEnable()
        {
            AnimalFarmSystem[] dupes = FindObjectsByType<AnimalFarmSystem>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (dupes != null && dupes.Length > 1)
            {
                Debug.LogWarning("[AnimalFarm] Multiple AnimalFarmSystem instances; using first enabled.");
            }

            dailyCycle = DailyCycleSystem.Instance ?? FindFirstObjectByType<DailyCycleSystem>();
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }
        }

        private void OnDisable()
        {
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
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
            if (FindFirstObjectByType<AnimalFarmSystem>() != null)
            {
                return;
            }

            new GameObject(nameof(AnimalFarmSystem)).AddComponent<AnimalFarmSystem>();
        }

        private void HandleDayAdvanced(int totalDaysElapsed)
        {
            dailyAnimalSummaryLines.Clear();
            foreach (KeyValuePair<string, AnimalPenState> pair in pens)
            {
                AnimalPenState pen = pair.Value;
                if (pen?.slots == null)
                {
                    continue;
                }

                for (int i = 0; i < pen.slots.Count; i++)
                {
                    AnimalFarmSlotState s = pen.slots[i];
                    if (s == null || string.IsNullOrWhiteSpace(s.animalDefId))
                    {
                        continue;
                    }

                    AnimalFarmSlotPhase phaseBefore = s.phase;

                    if (s.phase == AnimalFarmSlotPhase.Producing)
                    {
                        if (s.lastFedDayIndex < totalDaysElapsed - 1)
                        {
                            s.phase = AnimalFarmSlotPhase.IdleNeedsFeed;
                            s.productionDaysAccumulated = 0;
                        }
                        else if (s.lastFedDayIndex == totalDaysElapsed - 1 &&
                            ItemDatabase.TryGetAnimalDefinition(s.animalDefId, out AnimalFarmDefJson def) &&
                            def != null)
                        {
                            int need = ItemDatabase.GetAnimalProductionGameDays(def);
                            if (s.productionDaysAccumulated >= need)
                            {
                                s.phase = AnimalFarmSlotPhase.ReadyToCollect;
                            }
                        }
                    }

                }
            }

            AppendDailyAnimalSummaryLinesAfterMorningTick();
            OnAfterAnimalFarmDayTick?.Invoke(totalDaysElapsed);
        }

        private void AppendDailyAnimalSummaryLinesAfterMorningTick()
        {
            ItemDatabase.EnsureLoaded();
            foreach (KeyValuePair<string, AnimalPenState> pair in pens)
            {
                AnimalPenState pen = pair.Value;
                if (pen?.slots == null)
                {
                    continue;
                }

                for (int i = 0; i < pen.slots.Count; i++)
                {
                    AnimalFarmSlotState s = pen.slots[i];
                    if (s == null || string.IsNullOrWhiteSpace(s.animalDefId))
                    {
                        continue;
                    }

                    string animalName = ItemDatabase.GetAnimalDisplayNameById(s.animalDefId);
                    if (s.phase == AnimalFarmSlotPhase.ReadyToCollect &&
                        ItemDatabase.TryGetAnimalDefinition(s.animalDefId, out AnimalFarmDefJson def) &&
                        def != null &&
                        !string.IsNullOrWhiteSpace(def.productItemId))
                    {
                        string productName = ItemDatabase.GetItemDisplayName(def.productItemId);
                        dailyAnimalSummaryLines.Add($"{animalName} produced {productName} x1");
                    }
                    else if (s.phase == AnimalFarmSlotPhase.IdleNeedsFeed)
                    {
                        dailyAnimalSummaryLines.Add($"{animalName} needs feed");
                    }
                }
            }
        }

        /// <summary>Consumes lines built during the last day-advance tick (for daily summary UI).</summary>
        public string[] GetAndClearDailyAnimalSummaryLines()
        {
            if (dailyAnimalSummaryLines.Count == 0 && SharedDailyAnimalCollectionLines.Count == 0)
            {
                return Array.Empty<string>();
            }

            var combined = new List<string>(dailyAnimalSummaryLines.Count + SharedDailyAnimalCollectionLines.Count);
            combined.AddRange(dailyAnimalSummaryLines);
            combined.AddRange(SharedDailyAnimalCollectionLines);
            string[] copy = combined.ToArray();
            dailyAnimalSummaryLines.Clear();
            SharedDailyAnimalCollectionLines.Clear();
            return copy;
        }

        public int GetCurrentGameDayIndex()
        {
            DailyCycleSystem current = DailyCycleSystem.Instance ?? FindFirstObjectByType<DailyCycleSystem>();
            if (current != null && current != dailyCycle)
            {
                if (dailyCycle != null)
                {
                    dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
                }

                dailyCycle = current;
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }

            return dailyCycle != null ? dailyCycle.TotalDaysElapsed : 0;
        }

        public bool TryRegisterPen(string instanceGuid, string buildingId)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid) || string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            BuildingDataCatalog.EnsureLoaded();
            if (!BuildingDataCatalog.TryGetBuilding(buildingId.Trim(), out BuildingEntryJson def) || def == null)
            {
                return false;
            }

            int cap = LivestockPenCapacityRules.ResolveSlotCapacity(def.id, def.capacity);
            if (pens.ContainsKey(instanceGuid))
            {
                return true;
            }

            var pen = new AnimalPenState
            {
                instanceGuid = instanceGuid.Trim(),
                buildingId = def.id.Trim()
            };
            for (int i = 0; i < cap; i++)
            {
                pen.slots.Add(new AnimalFarmSlotState());
            }

            pens[pen.instanceGuid] = pen;
            return true;
        }

        public IReadOnlyDictionary<string, AnimalPenState> GetPensReadOnly()
        {
            return pens;
        }

        public bool TryGetPen(string instanceGuid, out AnimalPenState pen)
        {
            pen = null;
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return false;
            }

            return pens.TryGetValue(instanceGuid.Trim(), out pen);
        }

        /// <summary>Remove pen data and return animals (and queued products from ready slots) to inventory.</summary>
        public bool RemovePenRefundContents(string instanceGuid)
        {
            if (!inventory) inventory = InventorySystem.Instance;
            if (inventory == null || string.IsNullOrWhiteSpace(instanceGuid))
            {
                return false;
            }

            instanceGuid = instanceGuid.Trim();
            if (!pens.TryGetValue(instanceGuid, out AnimalPenState pen))
            {
                return true;
            }

            ItemDatabase.EnsureLoaded();
            for (int i = 0; i < pen.slots.Count; i++)
            {
                AnimalFarmSlotState s = pen.slots[i];
                if (s == null || string.IsNullOrWhiteSpace(s.animalDefId))
                {
                    continue;
                }

                if (!ItemDatabase.TryGetAnimalDefinition(s.animalDefId, out AnimalFarmDefJson def) || def == null)
                {
                    continue;
                }

                if (s.phase == AnimalFarmSlotPhase.ReadyToCollect &&
                    !string.IsNullOrWhiteSpace(def.productItemId))
                {
                    AnimalAffectionProductionBridge.GrantCollectedProduct(
                        inventory,
                        def.productItemId,
                        s.affection);
                    AnimalAffectionProductionBridge.GrantByproduct(inventory, def);
                }

                inventory.AddItem(def.id, 1);
            }

            pens.Remove(instanceGuid);
            return true;
        }

        public bool TryAssignAnimalToSlot(string instanceGuid, int slotIndex, string animalItemId)
        {
            ItemDatabase.EnsureLoaded();
            if (!inventory) inventory = InventorySystem.Instance;
            if (inventory == null ||
                string.IsNullOrWhiteSpace(instanceGuid) ||
                !pens.TryGetValue(instanceGuid.Trim(), out AnimalPenState pen) ||
                slotIndex < 0 || slotIndex >= pen.slots.Count)
            {
                return false;
            }

            if (!LivestockPenCapacityRules.CanAssignToSlot(pen, slotIndex))
            {
                return false;
            }

            AnimalFarmSlotState s = pen.slots[slotIndex];

            if (!ItemDatabase.TryGetAnimalDefinition(animalItemId, out AnimalFarmDefJson def) || def == null)
            {
                return false;
            }

            if (!inventory.RemoveItem(def.id, 1))
            {
                return false;
            }

            s.animalDefId = def.id;
            UI.TrophyBook.Animal(def.id);
            s.phase = AnimalFarmSlotPhase.IdleNeedsFeed;
            s.productionDaysAccumulated = 0;
            s.lastFedDayIndex = -1;
            s.affection = 0;
            s.consecutiveUnfedDays = 0;
            return true;
        }

        public bool TryRemoveAnimalFromSlot(string instanceGuid, int slotIndex)
        {
            if (!inventory) inventory = InventorySystem.Instance;
            if (inventory == null ||
                string.IsNullOrWhiteSpace(instanceGuid) ||
                !pens.TryGetValue(instanceGuid.Trim(), out AnimalPenState pen) ||
                slotIndex < 0 || slotIndex >= pen.slots.Count)
            {
                return false;
            }

            AnimalFarmSlotState s = pen.slots[slotIndex];
            if (s == null || string.IsNullOrWhiteSpace(s.animalDefId) || s.phase == AnimalFarmSlotPhase.Empty)
            {
                return false;
            }

            if (s.phase == AnimalFarmSlotPhase.ReadyToCollect)
            {
                return false;
            }

            if (!AnimalFarmRemoveToHeroBagBridge.TryReturnRemovedAnimal(s.animalDefId)) return false;
            s.animalDefId = string.Empty;
            s.phase = AnimalFarmSlotPhase.Empty;
            s.productionDaysAccumulated = 0;
            s.lastFedDayIndex = -1;
            s.affection = 0;
            s.consecutiveUnfedDays = 0;
            return true;
        }

        public bool TryFeedSlot(string instanceGuid, int slotIndex)
        {
            ItemDatabase.EnsureLoaded();
            if (!inventory) inventory = InventorySystem.Instance;
            if (inventory == null ||
                string.IsNullOrWhiteSpace(instanceGuid) ||
                !pens.TryGetValue(instanceGuid.Trim(), out AnimalPenState pen) ||
                slotIndex < 0 || slotIndex >= pen.slots.Count)
            {
                Debug.Log("[AnimalFarm] TryFeedSlot FALSE: inventory null, bad pen guid, or slot index out of range.");
                return false;
            }

            AnimalFarmSlotState s = pen.slots[slotIndex];
            if (s == null ||
                string.IsNullOrWhiteSpace(s.animalDefId) ||
                s.phase == AnimalFarmSlotPhase.Empty ||
                s.phase == AnimalFarmSlotPhase.ReadyToCollect)
            {
                Debug.Log($"[AnimalFarm] TryFeedSlot FALSE: bad slot state (null={s == null}, animalId={(s != null ? s.animalDefId : null)}, phase={(s != null ? s.phase.ToString() : "n/a")}).");
                return false;
            }

            if (!ItemDatabase.TryGetAnimalDefinition(s.animalDefId, out AnimalFarmDefJson def) || def == null)
            {
                Debug.Log($"[AnimalFarm] TryFeedSlot FALSE: no AnimalFarmDef for animalDefId=\"{s.animalDefId}\".");
                return false;
            }

            int day = GetCurrentGameDayIndex();
            if (s.lastFedDayIndex == day)
            {
                Debug.Log($"[AnimalFarm] TryFeedSlot FALSE: already fed today (lastFedDayIndex={s.lastFedDayIndex} == currentDay={day}).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(def.feedItemId) || !inventory.RemoveItem(def.feedItemId, 1))
            {
                int have = string.IsNullOrWhiteSpace(def.feedItemId) ? 0 : inventory.GetCount(def.feedItemId);
                Debug.Log($"[AnimalFarm] TryFeedSlot FALSE: missing feed item (feedItemId=\"{def.feedItemId}\", inBag={have}).");
                return false;
            }

            int need = ItemDatabase.GetAnimalProductionGameDays(def);
            if (s.phase == AnimalFarmSlotPhase.IdleNeedsFeed)
            {
                s.productionDaysAccumulated = 1;
                s.lastFedDayIndex = day;
                s.phase = AnimalFarmSlotPhase.Producing;
                AnimalAffectionSystem.NotifyFed(s);
                Debug.Log($"[AnimalFarm] TryFeedSlot TRUE: IdleNeedsFeed → Producing (fed day {day}, progress={s.productionDaysAccumulated}/{need}; ready after enough calendar days + OnDayAdvanced).");
                return true;
            }

            if (s.phase == AnimalFarmSlotPhase.Producing)
            {
                if (s.lastFedDayIndex != day - 1)
                {
                    inventory.AddItem(def.feedItemId, 1);
                    Debug.Log($"[AnimalFarm] TryFeedSlot FALSE: Producing but missed yesterday feed (lastFed={s.lastFedDayIndex}, needConsecutiveFrom={day - 1}); refunded feed.");
                    return false;
                }

                s.productionDaysAccumulated++;
                s.lastFedDayIndex = day;
                s.phase = AnimalFarmSlotPhase.Producing;
                AnimalAffectionSystem.NotifyFed(s);
                Debug.Log($"[AnimalFarm] TryFeedSlot TRUE: Producing fed again day {day}, progress={s.productionDaysAccumulated}/{need} (harvest unlocks on a later day via OnDayAdvanced).");
                return true;
            }

            inventory.AddItem(def.feedItemId, 1);
            Debug.Log($"[AnimalFarm] TryFeedSlot FALSE: unexpected phase={s.phase} after feed prep; refunded feed.");
            return false;
        }

        /// <summary>Pet / bond action from Barn UI; increments <see cref="AnimalFarmSlotState.affection"/>.</summary>
        public bool TryPetSlot(string instanceGuid, int slotIndex)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid) ||
                !pens.TryGetValue(instanceGuid.Trim(), out AnimalPenState pen) ||
                slotIndex < 0 || slotIndex >= pen.slots.Count)
            {
                return false;
            }

            return AnimalAffectionSystem.TryPetSlot(instanceGuid, slotIndex);
        }

        public bool TryCollectSlot(string instanceGuid, int slotIndex)
        {
            return TryCollectSlot(instanceGuid, slotIndex, out _);
        }

        public bool TryCollectSlot(string instanceGuid, int slotIndex, out int collectedQuantity)
        {
            collectedQuantity = 0;
            ItemDatabase.EnsureLoaded();
            if (!inventory) inventory = InventorySystem.Instance;
            if (inventory == null ||
                string.IsNullOrWhiteSpace(instanceGuid) ||
                !pens.TryGetValue(instanceGuid.Trim(), out AnimalPenState pen) ||
                slotIndex < 0 || slotIndex >= pen.slots.Count)
            {
                return false;
            }

            AnimalFarmSlotState s = pen.slots[slotIndex];
            if (s == null ||
                s.phase != AnimalFarmSlotPhase.ReadyToCollect ||
                string.IsNullOrWhiteSpace(s.animalDefId))
            {
                return false;
            }

            if (!ItemDatabase.TryGetAnimalDefinition(s.animalDefId, out AnimalFarmDefJson def) ||
                string.IsNullOrWhiteSpace(def.productItemId))
            {
                return false;
            }

            // Keep the ready slot intact if the active hero cannot take the product.
            if (!FantasyMerchant.Inventory.WorldItemPickupHeroBagBridge.CanCollectToActiveHeroBag(def.productItemId, 1))
                return false;
            int collectedQty = AnimalAffectionProductionBridge.ResolveCollectQuantityWithRuntimeRolls(s.affection);
            if (collectedQty <= 0) return false;
            s.phase = AnimalFarmSlotPhase.IdleNeedsFeed;
            if (!FarmPlotHeroBagBridge.AddHarvest(def.productItemId, collectedQty))
            {
                s.phase = AnimalFarmSlotPhase.ReadyToCollect;
                return false;
            }
            collectedQuantity = collectedQty;
            string collectedLine = AnimalAffectionProductionBridge.FormatCollectedSummaryLine(
                def.productItemId,
                collectedQty);
            SharedDailyAnimalCollectionLines.Add(collectedLine);
            string byproductLine = AnimalAffectionProductionBridge.GrantByproductWithProduct(inventory, def);
            if (byproductLine != null)
            {
                SharedDailyAnimalCollectionLines.Add(byproductLine);
            }

            s.phase = AnimalFarmSlotPhase.IdleNeedsFeed;
            s.productionDaysAccumulated = 0;
            s.lastFedDayIndex = -1;
            return true;
        }

        public AnimalFarmPenSnapshot[] BuildSaveSnapshots()
        {
            var list = new List<AnimalFarmPenSnapshot>();
            foreach (KeyValuePair<string, AnimalPenState> pair in pens)
            {
                AnimalPenState pen = pair.Value;
                if (pen == null || string.IsNullOrWhiteSpace(pen.instanceGuid))
                {
                    continue;
                }

                if (!IsPlacedPenStillValid(pen.instanceGuid, pen.buildingId))
                {
                    continue;
                }

                var snap = new AnimalFarmPenSnapshot
                {
                    instanceGuid = pen.instanceGuid,
                    buildingId = pen.buildingId ?? string.Empty,
                    slots = new AnimalFarmSlotSnapshot[pen.slots.Count]
                };
                for (int i = 0; i < pen.slots.Count; i++)
                {
                    AnimalFarmSlotState s = pen.slots[i];
                    snap.slots[i] = new AnimalFarmSlotSnapshot
                    {
                        animalDefId = s != null ? s.animalDefId ?? string.Empty : string.Empty,
                        phase = s != null ? (int)s.phase : 0,
                        productionDaysAccumulated = s != null ? s.productionDaysAccumulated : 0,
                        lastFedDayIndex = s != null ? s.lastFedDayIndex : -1,
                        affection = s != null ? AnimalAffectionRules.ClampAffection(s.affection) : 0,
                        consecutiveUnfedDays = s != null ? Mathf.Max(0, s.consecutiveUnfedDays) : 0
                    };
                }

                list.Add(snap);
            }

            return list.ToArray();
        }

        /// <summary>Replace all pen runtime state from save. Pass null to clear only.</summary>
        public void ApplySaveSnapshots(AnimalFarmPenSnapshot[] data)
        {
            if (data == null || data.Length == 0)
            {
                return;
            }

            pens.Clear();
            BuildingDataCatalog.EnsureLoaded();
            for (int p = 0; p < data.Length; p++)
            {
                AnimalFarmPenSnapshot snap = data[p];
                if (snap == null || string.IsNullOrWhiteSpace(snap.instanceGuid))
                {
                    continue;
                }

                if (!IsPlacedPenStillValid(snap.instanceGuid, snap.buildingId))
                {
                    continue;
                }

                if (!BuildingDataCatalog.TryGetBuilding(snap.buildingId, out BuildingEntryJson def) || def == null)
                {
                    continue;
                }

                int cap = LivestockPenCapacityRules.ResolveSlotCapacity(def.id, def.capacity);
                var pen = new AnimalPenState
                {
                    instanceGuid = snap.instanceGuid.Trim(),
                    buildingId = def.id.Trim()
                };
                for (int i = 0; i < cap; i++)
                {
                    pen.slots.Add(new AnimalFarmSlotState());
                }

                if (snap.slots != null)
                {
                    int n = Mathf.Min(snap.slots.Length, pen.slots.Count);
                    for (int i = 0; i < n; i++)
                    {
                        AnimalFarmSlotSnapshot ss = snap.slots[i];
                        AnimalFarmSlotState dst = pen.slots[i];
                        if (ss == null || dst == null)
                        {
                            continue;
                        }

                        dst.animalDefId = ss.animalDefId ?? string.Empty;
                        dst.phase = (AnimalFarmSlotPhase)Mathf.Clamp(ss.phase, 0, 3);
                        dst.productionDaysAccumulated = Mathf.Max(0, ss.productionDaysAccumulated);
                        dst.lastFedDayIndex = ss.lastFedDayIndex;
                        dst.affection = AnimalAffectionRules.ClampAffection(Mathf.Max(0, ss.affection));
                        dst.consecutiveUnfedDays = Mathf.Max(0, ss.consecutiveUnfedDays);
                        if (string.IsNullOrWhiteSpace(dst.animalDefId))
                        {
                            dst.phase = AnimalFarmSlotPhase.Empty;
                            dst.productionDaysAccumulated = 0;
                            dst.lastFedDayIndex = -1;
                            dst.affection = 0;
                            dst.consecutiveUnfedDays = 0;
                        }
                    }
                }

                pens[pen.instanceGuid] = pen;
            }
        }

        private static BuildingSystem ResolveBuildingSystemForPenValidation()
        {
            return BuildingSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
        }

        private static bool IsPlacedPenStillValid(string instanceGuid, string buildingId)
        {
            BuildingSystem bs = ResolveBuildingSystemForPenValidation();
            if (bs == null)
            {
                return false;
            }

            IReadOnlyList<BuildingSystem.PlacedBuilding> placed = bs.GetPlacedBuildings();
            for (int i = 0; i < placed.Count; i++)
            {
                BuildingSystem.PlacedBuilding pb = placed[i];
                if (pb == null)
                {
                    continue;
                }

                if (string.Equals(pb.instanceGuid, instanceGuid, StringComparison.Ordinal) &&
                    string.Equals(pb.buildingId, buildingId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
