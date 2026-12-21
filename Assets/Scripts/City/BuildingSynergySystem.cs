using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P4-B — detects active building synergy pairs from placements.</summary>
    [DisallowMultipleComponent]
    public sealed class BuildingSynergySystem : MonoBehaviour
    {
        public static BuildingSynergySystem Instance { get; private set; }

        public event Action<BuildingSynergyActiveEntry, BuildingSynergyDeactivateReason> SynergyDeactivated;
        public event Action<BuildingSynergyActiveEntry> SynergyActivated;

        private readonly List<BuildingSynergyPlacementSnapshot> scratchPlacements =
            new List<BuildingSynergyPlacementSnapshot>();
        private readonly List<BuildingSynergyActiveEntry> activeEntries =
            new List<BuildingSynergyActiveEntry>();
        private readonly Dictionary<string, BuildingSynergyActiveEntry> activeByKey =
            new Dictionary<string, BuildingSynergyActiveEntry>(StringComparer.Ordinal);

        public IReadOnlyList<BuildingSynergyActiveEntry> ActiveEntries => activeEntries;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (FindFirstObjectByType<BuildingSynergySystem>() != null)
            {
                return;
            }

            new GameObject(nameof(BuildingSynergySystem)).AddComponent<BuildingSynergySystem>();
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
            BuildingSynergyPlacementBridge.TrySubscribe();
            RescanFromBuildingSystem();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
                BuildingSynergyRuntimeStore.Reset();
            }
        }

        public static void ClearInstanceForTests()
        {
            Instance = null;
        }

        /// <summary>EditMode tests (Awake may not run).</summary>
        public void RegisterInstanceForEditModeTests()
        {
            Instance = this;
        }

        public void RescanFromBuildingSystem()
        {
            BuildingSynergyBrokenPlacementRegistry.Reset();
            BuildingSystem bs = BuildingSystem.Instance;
            if (bs == null)
            {
                Rescan(Array.Empty<BuildingSynergyPlacementSnapshot>());
                return;
            }

            scratchPlacements.Clear();
            IReadOnlyList<BuildingSystem.PlacedBuilding> placed = bs.GetPlacedBuildings();
            for (int i = 0; i < placed.Count; i++)
            {
                BuildingSystem.PlacedBuilding p = placed[i];
                if (p == null || string.IsNullOrWhiteSpace(p.instanceGuid) || string.IsNullOrWhiteSpace(p.buildingId))
                {
                    continue;
                }

                if (p.isDamaged) BuildingSynergyBrokenPlacementRegistry.MarkBroken(p.instanceGuid);
                scratchPlacements.Add(new BuildingSynergyPlacementSnapshot(
                    p.instanceGuid, p.buildingId, p.worldX, p.worldY, p.placementSceneName));
            }

            Rescan(scratchPlacements);
            BuildingCityBuffApplyBridge.ApplyFromPlacements();
        }

        public void Rescan(IReadOnlyList<BuildingSynergyPlacementSnapshot> placements)
        {
            var next = new List<BuildingSynergyActiveEntry>();
            BuildingSynergyScanRules.FindActiveEntries(
                placements,
                BuildingSynergyBrokenPlacementRegistry.BrokenInstanceGuids,
                next);

            var nextByKey = new Dictionary<string, BuildingSynergyActiveEntry>(StringComparer.Ordinal);
            for (int i = 0; i < next.Count; i++)
            {
                BuildingSynergyActiveEntry entry = next[i];
                string key = BuildActiveKey(entry);
                if (!string.IsNullOrEmpty(key))
                {
                    nextByKey[key] = entry;
                }
            }

            foreach (KeyValuePair<string, BuildingSynergyActiveEntry> kvp in activeByKey)
            {
                if (nextByKey.ContainsKey(kvp.Key))
                {
                    continue;
                }

                BuildingSynergyDeactivateReason reason = ResolveDeactivateReason(kvp.Value, placements);
                SynergyDeactivated?.Invoke(kvp.Value, reason);
            }

            foreach (KeyValuePair<string, BuildingSynergyActiveEntry> kvp in nextByKey)
            {
                if (!activeByKey.ContainsKey(kvp.Key))
                {
                    SynergyActivated?.Invoke(kvp.Value);
                }
            }

            activeEntries.Clear();
            activeEntries.AddRange(next);
            activeByKey.Clear();
            foreach (KeyValuePair<string, BuildingSynergyActiveEntry> kvp in nextByKey)
            {
                activeByKey[kvp.Key] = kvp.Value;
            }

            BuildingSynergyRuntimeStore.UpdateEffects(activeEntries);
            BuildingSynergyRuntimeStore.SetFromActive(
                activeEntries.Count,
                BuildingSynergyBonusAggregateRules.ComputeCritPercentBonus(activeEntries),
                BuildingSynergyBonusAggregateRules.SumBonusValue(activeEntries, "PairedBuildingIncome"),
                BuildingSynergyBonusAggregateRules.SumBonusValue(activeEntries, "ResidentSpending"));
        }

        private static BuildingSynergyDeactivateReason ResolveDeactivateReason(
            BuildingSynergyActiveEntry removed,
            IReadOnlyList<BuildingSynergyPlacementSnapshot> placements)
        {
            if (removed == null)
            {
                return BuildingSynergyDeactivateReason.Rescan;
            }

            if (IsBroken(removed.InstanceGuidA) || IsBroken(removed.InstanceGuidB))
            {
                return BuildingSynergyDeactivateReason.BuildingBroken;
            }

            bool hasA = ContainsGuid(placements, removed.InstanceGuidA);
            bool hasB = ContainsGuid(placements, removed.InstanceGuidB);
            if (!hasA || !hasB)
            {
                return BuildingSynergyDeactivateReason.BuildingSold;
            }

            // A closer replacement can displace a pair that is still within range.
            BuildingSynergyPlacementSnapshot a = default, b = default;
            foreach (var item in placements)
            {
                if (item.InstanceGuid == removed.InstanceGuidA) a = item;
                if (item.InstanceGuid == removed.InstanceGuidB) b = item;
            }
            return BuildingSynergyRangeRules.IsWithinSynergyRange(a, b)
                ? BuildingSynergyDeactivateReason.Rescan
                : BuildingSynergyDeactivateReason.OutOfRange;
        }

        private static bool IsBroken(string guid)
        {
            if (string.IsNullOrWhiteSpace(guid))
            {
                return false;
            }

            foreach (string broken in BuildingSynergyBrokenPlacementRegistry.BrokenInstanceGuids)
            {
                if (string.Equals(broken, guid.Trim(), StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ContainsGuid(IReadOnlyList<BuildingSynergyPlacementSnapshot> placements, string guid)
        {
            if (placements == null || string.IsNullOrWhiteSpace(guid))
            {
                return false;
            }

            for (int i = 0; i < placements.Count; i++)
            {
                if (string.Equals(placements[i].InstanceGuid, guid.Trim(), StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static string BuildActiveKey(BuildingSynergyActiveEntry entry)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.SynergyId))
            {
                return string.Empty;
            }

            string a = entry.InstanceGuidA ?? string.Empty;
            string b = entry.InstanceGuidB ?? string.Empty;
            if (string.CompareOrdinal(a, b) > 0)
            {
                string swap = a;
                a = b;
                b = swap;
            }

            return entry.SynergyId + "|" + a + "|" + b;
        }
    }
}
