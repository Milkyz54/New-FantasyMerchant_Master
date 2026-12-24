using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-3 (free-form tilling): lets the hero prepare a plant plot ANYWHERE by equipping a Hoe and
    /// pressing [E] on open ground. It registers a single low-priority interaction candidate that follows
    /// the hero, so every real interactable (gather nodes / NPCs / warps) still wins and tilling only fires
    /// where nothing else is in range. A successful till spawns a Tilled <see cref="WorldFarmTile"/> at the
    /// hero's grid cell, yields clay, and wears the Hoe. New system — reuses the existing interaction /
    /// hint / hero-bag / durability systems without modifying them.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldFarmTillController : MonoBehaviour
    {
        // Below every real interactable so this is only chosen as a fallback on open ground.
        private const int TillCandidatePriority = -50;
        private const float ObstacleCheckRadius = WorldFarmTileRules.CellSize * 0.35f;

        private readonly HashSet<Vector2Int> tilledCells = new HashSet<Vector2Int>();
        private Transform hero;
        private bool registered;

        private void Update()
        {
            if (hero == null)
            {
                hero = ResolveHero();
            }

            if (hero == null)
            {
                Unregister();
                return;
            }

            if (!registered && InteractionManager.Instance != null)
            {
                InteractionManager.Instance.RegisterCandidate(
                    this, hero, CanTillHere, TillHere, TillCandidatePriority, "E", "Till");
                registered = true;
            }
        }

        private void OnDisable()
        {
            Unregister();
        }

        private void Unregister()
        {
            if (!registered)
            {
                return;
            }

            InteractionManager.Instance?.UnregisterCandidate(this);
            registered = false;
        }

        // Only offer the "Till" hint/action while a Hoe is the active tool and the current cell is still
        // bare — keeps the floating hint quiet otherwise.
        private bool CanTillHere()
        {
            if (hero == null)
            {
                return false;
            }

            if (!FarmToolSystem.IsEquippedTool(WorldFarmTileRules.HoeToolId))
            {
                return false;
            }

            return !tilledCells.Contains(CellOf(hero.position));
        }

        private void TillHere()
        {
            if (hero == null)
            {
                return;
            }

            if (!FarmToolSystem.CanDispatchLmbWorldAction())
            {
                return;
            }

            switch (FarmToolSystem.ResolveEquippedGatherOutcome(WorldFarmTileRules.HoeToolId))
            {
                case FarmGatherOutcome.NoTool:
                    ErrorToastBridge.Show("Equip a Hoe first (right-click it in bag)");
                    return;
                case FarmGatherOutcome.WrongTool:
                    ErrorToastBridge.Show("Need a Hoe equipped to till soil");
                    return;
                case FarmGatherOutcome.ToolBroken:
                    ErrorToastBridge.Show("Hoe is broken — repair it");
                    return;
            }

            Vector2Int cell = CellOf(hero.position);
            if (tilledCells.Contains(cell))
            {
                ErrorToastBridge.Show("Already tilled here");
                return;
            }

            Vector3 cellCenter = WorldFarmTileRules.CentreOf(cell);
            if (IsBlocked(cellCenter))
            {
                ErrorToastBridge.Show("Can't till here");
                return;
            }

            string hoeId = FarmToolSystem.ResolveEquippedToolId();
            foreach (Vector2Int offset in HoeAreaRules.CellsPerSwing(hoeId))
            {
                Vector2Int next = cell + offset;
                Vector3 nextCenter = WorldFarmTileRules.CentreOf(next);
                if (!tilledCells.Contains(next) && !IsBlocked(nextCenter))
                {
                    SpawnTile(nextCenter);
                    tilledCells.Add(next);
                }
            }

            int clay = FarmGatherRareDropRules.ResolveQuantity(hoeId, WorldFarmTileRules.TillClayYield, 0f);
            FarmPlotHeroBagBridge.AddHarvest(WorldFarmTileRules.ClayItemId, clay);
            FarmToolDurabilityWearBridge.ApplyWear(hoeId, WorldFarmTileRules.HoeDurabilityCost);
            HeroWork.With(hoeId, cellCenter);

            string clayName = ItemDatabase.GetItemDisplayName(WorldFarmTileRules.ClayItemId);
            ErrorToastBridge.Show($"Tilled soil (+{clay} {clayName}) — equip a seed to plant");
            FantasyMerchant.UI.CoachMarkAdvanceBridge.NotifyWorldFarmTileTilled();
        }

        private void SpawnTile(Vector3 worldPos)
        {
            GameObject go = new GameObject("WorldFarmTile");
            go.transform.SetParent(transform, false);
            go.transform.position = worldPos;
            WorldFarmTile tile = go.AddComponent<WorldFarmTile>();
            tile.Configure(Vector3.one * WorldFarmTileRules.CellSize, WorldFarmTileState.Tilled);
        }

        /// <summary>§WorldFarmTile save — clear runtime till tracking before restore.</summary>
        internal void ClearTilledCellsForRestore()
        {
            tilledCells.Clear();
        }

        /// <summary>The bed here was filled in: the cell can be dug again.</summary>
        internal void Forget(Vector2Int cell) => tilledCells.Remove(cell);

        /// <summary>§WorldFarmTile save — prevent re-till on restored cells.</summary>
        internal void RegisterRestoredTilledCell(Vector2Int cell)
        {
            tilledCells.Add(cell);
        }

        // Bare ground only: solid colliders (houses / buildings) block a cell, but triggers (warps, hint
        // sensors, the player) do not.
        private bool IsBlocked(Vector3 worldPos)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, ObstacleCheckRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D h = hits[i];
                if (h == null || h.isTrigger)
                {
                    continue;
                }

                if (h.CompareTag("Player") || h.transform.CompareTag("Player") || SceneryGather.IsStump(h))
                {
                    continue;
                }

                return true;
            }

            return false;
        }

        private static Vector2Int CellOf(Vector3 pos) => WorldFarmTileRules.CellOf(pos);

        private static Transform ResolveHero()
        {
            PlayerStats stats = PlayerStats.Instance ??
                UnityEngine.Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats != null)
            {
                return stats.transform;
            }

            GameObject tagged = GameObject.FindGameObjectWithTag("Player");
            return tagged != null ? tagged.transform : null;
        }
    }
}
