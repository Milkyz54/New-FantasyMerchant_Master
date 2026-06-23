using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// §D-1 — place / remove 1×1 farm decorations on Main-world grid.
    /// Panel (§D-2) and save (§D-6) call into this system; shovel remove (§B-3) uses <see cref="TryRemoveAt"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FarmDecorationSystem : MonoBehaviour
    {
        public static FarmDecorationSystem Instance { get; private set; }

        /// <summary>EditMode tests — active scene is rarely Main.unity.</summary>
        public static bool AllowPlacementInAnySceneForTests { get; set; }

        public event Action PlacementsChanged;

        private readonly List<FarmDecorationPlacedEntry> placed = new List<FarmDecorationPlacedEntry>();
        private readonly HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();
        private readonly Dictionary<string, GameObject> visualsByGuid =
            new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

        private string pendingItemId = string.Empty;
        private int pendingRotationDegrees;
        private Transform activeVisualRoot;

        public bool HasPendingPlacementItem => !string.IsNullOrWhiteSpace(pendingItemId);

        public string PendingPlacementItemId => pendingItemId ?? string.Empty;

        public int PendingRotationDegrees => pendingRotationDegrees;

        public IReadOnlyList<FarmDecorationPlacedEntry> GetPlacedEntries() => placed;

        public static void EnsureHost()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmDecorationSystem));
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(host);
            }

            host.AddComponent<FarmDecorationSystem>();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetTestFlags()
        {
            AllowPlacementInAnySceneForTests = false;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void SetPendingPlacementItem(string itemId)
        {
            pendingItemId = FarmDecorationPlacementRules.IsFarmDecorationItemId(itemId)
                ? itemId.Trim()
                : string.Empty;
        }

        public void ClearPendingPlacement()
        {
            pendingItemId = string.Empty;
            pendingRotationDegrees = 0;
        }

        public void RotatePendingDegrees(int degreesDelta)
        {
            if (!HasPendingPlacementItem)
            {
                return;
            }

            pendingRotationDegrees = ((pendingRotationDegrees + degreesDelta) % 360 + 360) % 360;
        }

        public bool TryPlacePendingAt(Vector2 worldPosition) =>
            !string.IsNullOrWhiteSpace(pendingItemId)
            && TryPlaceDecoration(pendingItemId, worldPosition, clearPendingOnSuccess: true);

        public bool TryPlaceDecoration(string itemId, Vector2 worldPosition, bool clearPendingOnSuccess = false)
        {
            ItemDatabase.EnsureLoaded();
            string trimmed = itemId?.Trim() ?? string.Empty;
            Vector2Int cell = FarmDecorationGridRules.WorldToCell(worldPosition);
            Scene active = SceneManager.GetActiveScene();
            bool sceneAllowed = FarmDecorationPlacementRules.IsAllowedPlacementScene(active.name)
                || AllowPlacementInAnySceneForTests;
            if (!FarmDecorationPlacementRules.CanPlaceAt(trimmed, cell, occupiedCells, sceneAllowed))
            {
                return false;
            }

            if (!FarmDecorationHeroBagBridge.TryConsumeOne(trimmed))
            {
                return false;
            }

            string guid = Guid.NewGuid().ToString("N");
            FarmDecorationPlacedEntry entry = new FarmDecorationPlacedEntry
            {
                instanceGuid = guid,
                itemId = trimmed,
                cellX = cell.x,
                cellY = cell.y,
                rotation = pendingRotationDegrees
            };

            placed.Add(entry);
            occupiedCells.Add(cell);
            SpawnVisual(entry);

            if (clearPendingOnSuccess)
            {
                pendingItemId = string.Empty;
                pendingRotationDegrees = 0;
            }

            PlacementsChanged?.Invoke();
            return true;
        }

        public bool TryRemoveAt(Vector2 worldPosition)
        {
            Vector2Int cell = FarmDecorationGridRules.WorldToCell(worldPosition);
            return TryRemoveAtCell(cell);
        }

        public bool TryRemoveAtCell(Vector2Int cell)
        {
            for (int i = 0; i < placed.Count; i++)
            {
                FarmDecorationPlacedEntry entry = placed[i];
                if (entry == null || entry.cellX != cell.x || entry.cellY != cell.y)
                {
                    continue;
                }

                if (!FarmDecorationHeroBagBridge.TryReturnOne(entry.itemId))
                {
                    return false;
                }

                RemoveEntryAtIndex(i);
                PlacementsChanged?.Invoke();
                return true;
            }

            return false;
        }

        public bool TryGetEntryAtCell(Vector2Int cell, out FarmDecorationPlacedEntry entry)
        {
            for (int i = 0; i < placed.Count; i++)
            {
                FarmDecorationPlacedEntry candidate = placed[i];
                if (candidate != null && candidate.cellX == cell.x && candidate.cellY == cell.y)
                {
                    entry = candidate;
                    return true;
                }
            }

            entry = null;
            return false;
        }

        /// <summary>Rebuild scene visuals after load (§D-6 will also call this).</summary>
        public void RefreshSceneVisuals(Scene scene)
        {
            ClearAllVisuals();
            activeVisualRoot = null;

            if (!scene.IsValid()
                || !FarmDecorationPlacementRules.IsAllowedPlacementScene(scene.name))
            {
                return;
            }

            GameObject rootHost = new GameObject("FarmDecorationSceneHost");
            SceneManager.MoveGameObjectToScene(rootHost, scene);
            activeVisualRoot = FarmDecorationVisualBridge.EnsureVisualRoot(rootHost.transform);

            for (int i = 0; i < placed.Count; i++)
            {
                SpawnVisual(placed[i]);
            }
        }

        /// <summary>EditMode tests — rebuild in-memory placements without visuals.</summary>
        public void ReplacePlacedEntriesForTests(IReadOnlyList<FarmDecorationPlacedEntry> entries)
        {
            placed.Clear();
            occupiedCells.Clear();
            ClearAllVisuals();

            if (entries == null)
            {
                return;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                FarmDecorationPlacedEntry entry = entries[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.itemId))
                {
                    continue;
                }

                Vector2Int cell = new Vector2Int(entry.cellX, entry.cellY);
                if (occupiedCells.Contains(cell))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(entry.instanceGuid))
                {
                    entry.instanceGuid = Guid.NewGuid().ToString("N");
                }

                placed.Add(entry);
                occupiedCells.Add(cell);
            }
        }

        private void RemoveEntryAtIndex(int index)
        {
            FarmDecorationPlacedEntry entry = placed[index];
            placed.RemoveAt(index);
            occupiedCells.Remove(new Vector2Int(entry.cellX, entry.cellY));

            if (!string.IsNullOrWhiteSpace(entry.instanceGuid)
                && visualsByGuid.TryGetValue(entry.instanceGuid, out GameObject visual))
            {
                FarmDecorationVisualBridge.DestroyVisual(visual);
                visualsByGuid.Remove(entry.instanceGuid);
            }
        }

        private void SpawnVisual(FarmDecorationPlacedEntry entry)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.instanceGuid))
            {
                return;
            }

            if (activeVisualRoot == null)
            {
                Scene active = SceneManager.GetActiveScene();
                if (!FarmDecorationPlacementRules.IsAllowedPlacementScene(active.name))
                {
                    return;
                }

                GameObject rootHost = new GameObject("FarmDecorationSceneHost");
                SceneManager.MoveGameObjectToScene(rootHost, active);
                activeVisualRoot = FarmDecorationVisualBridge.EnsureVisualRoot(rootHost.transform);
            }

            if (visualsByGuid.TryGetValue(entry.instanceGuid, out GameObject existing) && existing != null)
            {
                FarmDecorationVisualBridge.DestroyVisual(existing);
            }

            GameObject visual = FarmDecorationVisualBridge.CreatePlacementVisual(activeVisualRoot, entry);
            if (visual != null)
            {
                visualsByGuid[entry.instanceGuid] = visual;
            }
        }

        private void ClearAllVisuals()
        {
            foreach (KeyValuePair<string, GameObject> pair in visualsByGuid)
            {
                FarmDecorationVisualBridge.DestroyVisual(pair.Value);
            }

            visualsByGuid.Clear();
        }
    }
}
