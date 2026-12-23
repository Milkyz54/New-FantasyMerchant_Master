using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>B-1: facade for watering on free-form <see cref="WorldFarmTile"/> (WC01 1×1 · WC02 1×3).</summary>
    public static class WateringCanAction
    {
        public static bool TryWater(WorldFarmTile primaryTile)
        {
            if (primaryTile == null)
            {
                return false;
            }

            if (!ActiveWateringRules.CanWater(primaryTile.State))
            {
                ShowPrimaryStateError(primaryTile.State);
                return false;
            }

            string equippedToolId = FarmToolSystem.ResolveEquippedToolId();
            if (!ActiveWateringRules.IsWateringCanEquipped(equippedToolId))
            {
                ErrorToastBridge.Show("Equip a Watering Can first (right-click it in bag)");
                return false;
            }

            if (!FarmToolDurabilityRules.IsUsable(equippedToolId))
            {
                ErrorToastBridge.Show("Watering can is broken — repair it");
                return false;
            }

            List<WorldFarmTile> targets = ResolveWaterTargets(primaryTile, equippedToolId);
            if (targets.Count == 0)
            {
                ErrorToastBridge.Show("Nothing to water here");
                return false;
            }

            DailyCycleSystem cycle = Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            DailyCycleEnvironmentSnapshot.GetForDailyCycle(cycle, out SeasonType season, out WeatherType weather);
            if (!WateringCanSeasonalConsume.TryConsumeForEquippedTool(
                    season, weather, equippedToolId, out int remaining))
            {
                ErrorToastBridge.Show("Watering can is empty — refill at the well");
                return false;
            }

            for (int i = 0; i < targets.Count; i++)
            {
                targets[i].ApplyWatered();
            }

            float wet = HeroWork.Water(equippedToolId, primaryTile.gameObject);
            foreach (WorldFarmTile target in targets) World.WorldCrop.Wait(target.gameObject, wet);
            FarmToolDurabilityWearBridge.ApplyWear(equippedToolId, WateringCanToolRules.WaterDurabilityCost);
            ShowWateredToast(targets.Count, remaining);
            return true;
        }

        private static List<WorldFarmTile> ResolveWaterTargets(WorldFarmTile primaryTile, string equippedToolId)
        {
            if (!WateringCanAreaRules.UsesAreaWatering(equippedToolId))
            {
                return new List<WorldFarmTile> { primaryTile };
            }

            Dictionary<Vector2Int, WorldFarmTile> cellMap = WorldFarmTileCellLookupBridge.BuildCellMap();
            Vector2Int center = WateringCanAreaRules.CellOf(primaryTile.transform.position);
            List<Vector2Int> cells = WateringCanAreaRules.ResolveLineCells(
                center,
                cell => cellMap.TryGetValue(cell, out WorldFarmTile tile)
                    && ActiveWateringRules.CanWater(tile.State));

            var targets = new List<WorldFarmTile>(cells.Count);
            for (int i = 0; i < cells.Count; i++)
            {
                if (cellMap.TryGetValue(cells[i], out WorldFarmTile tile))
                {
                    targets.Add(tile);
                }
            }

            return targets;
        }

        private static void ShowPrimaryStateError(WorldFarmTileState state)
        {
            if (state == WorldFarmTileState.Ready)
            {
                ErrorToastBridge.Show("Ready to harvest — press E to collect");
            }
            else if (state == WorldFarmTileState.Tilled)
            {
                ErrorToastBridge.Show("Plant a seed first");
            }
            else
            {
                ErrorToastBridge.Show("Nothing to water here");
            }
        }

        private static void ShowWateredToast(int wateredCount, int remainingCharge)
        {
            int max = WateringCanChargeRuntime.MaxCharge;
            if (wateredCount > 1)
            {
                ErrorToastBridge.Show(
                    $"Watered {wateredCount} tiles! ({remainingCharge}/{max} charge left)");
                return;
            }

            ErrorToastBridge.Show($"Watered! ({remainingCharge}/{max} charge left)");
        }
    }
}
