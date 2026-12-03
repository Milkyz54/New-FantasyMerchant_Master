using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public class FarmSystem : MonoBehaviour
    {
        [SerializeField] private StaminaCostTable staminaTable;
        [SerializeField] private FatigueSystem fatigue;
        [SerializeField] private InventorySystem inventory;
        [SerializeField] private DailyCycleSystem dailyCycle;
        [SerializeField] private HeroRosterSystem heroRoster;
        [SerializeField] private List<FarmTile> trackedTiles = new List<FarmTile>();
        private readonly List<FarmPlotWorldInteract> trackedWorldPlots = new List<FarmPlotWorldInteract>();

        public void Initialize()
        {
            ResolveReferencesIfNeeded();
            staminaTable?.Initialize();
            SubscribeToDailyCycle();
            FarmDecorationRuntimeBootstrap.EnsureInitialized();
        }

        private void OnEnable()
        {
            ResolveReferencesIfNeeded();
            SubscribeToDailyCycle();
        }

        private void OnDisable()
        {
            UnsubscribeFromDailyCycle();
        }

        private void SubscribeToDailyCycle()
        {
            ResolveReferencesIfNeeded();
            DailyCycleSystem[] allCycles = UnityEngine.Object.FindObjectsByType<DailyCycleSystem>(
                UnityEngine.FindObjectsInactive.Include,
                UnityEngine.FindObjectsSortMode.None);
            if (allCycles.Length > 1)
            {
                Debug.LogWarning("[Farm] Multiple DailyCycleSystem instances (" + allCycles.Length + "). Sleep/advance may use a different instance than FarmSystem; crop days may not tick.");
            }

            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }
            else
            {
                Debug.LogWarning("[FarmSystem] DailyCycleSystem is not assigned; crops will not advance automatically.");
            }
        }

        private void UnsubscribeFromDailyCycle()
        {
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        private void ResolveReferencesIfNeeded()
        {
            if (staminaTable == null)
            {
                staminaTable = UnityEngine.Object.FindFirstObjectByType<StaminaCostTable>();
            }

            if (fatigue == null)
            {
                fatigue = UnityEngine.Object.FindFirstObjectByType<FatigueSystem>();
            }

            if (dailyCycle == null)
            {
                dailyCycle = UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>();
            }

            if (inventory == null)
            {
                inventory = InventorySystem.Instance;
                if (inventory == null)
                {
                    inventory = UnityEngine.Object.FindFirstObjectByType<InventorySystem>();
                }
            }

            if (fatigue != null && fatigue.CurrentStamina <= 0f)
            {
                fatigue.Initialize();
            }
        }

        private void OnDestroy()
        {
            UnsubscribeFromDailyCycle();
        }

        public bool PlantCrop(FarmTile tile, CropData crop)
        {
            ResolveReferencesIfNeeded();
            if (tile == null || crop == null)
            {
                Debug.LogWarning("[FarmSystem] Plant blocked: tile or crop is null.");
                return false;
            }

            float cost = GetActionCost("Plant");
            if (!TrySpendStamina(cost, "Plant"))
            {
                Debug.LogWarning($"[FarmSystem] Plant blocked: not enough stamina. Required={cost}");
                return false;
            }

            tile.Plant(crop);
            MagicFruitDailyPlantLimit.RecordPlanted(crop.CropId); // V9 §26.4 #2
            TryTrackTile(tile);
            Debug.Log($"[FarmSystem] Planted {crop.CropId} on {tile.gameObject.name}.");
            return true;
        }

        public bool WaterCrop(FarmTile tile)
        {
            ResolveReferencesIfNeeded();
            if (tile == null)
            {
                return false;
            }

            float cost = GetActionCost("Water");
            if (!TrySpendStamina(cost, "Water"))
            {
                return false;
            }

            bool watered = tile.Water();
            if (watered)
            {
                TryTrackTile(tile);
            }

            return watered;
        }

        public bool Harvest(FarmTile tile)
        {
            ResolveReferencesIfNeeded();
            if (tile == null || inventory == null || !tile.IsReady || tile.Crop == null)
            {
                return false;
            }

            if (string.Equals(tile.Crop.CropId, "MagicFruit", StringComparison.OrdinalIgnoreCase))
            {
                if (inventory.GetCount("GoldenScissors") < 1)
                {
                    Debug.LogWarning("[FarmSystem] MagicFruit harvest requires GoldenScissors in inventory.");
                    return false;
                }
            }

            float cost = GetActionCost("Harvest");
            if (!TrySpendStamina(cost, "Harvest"))
            {
                return false;
            }

            string harvestItemId = tile.Crop.HarvestItemId;
            int count = tile.Harvest();
            inventory.AddItem(harvestItemId, count);
            ItemPickupNotifyBridge.NotifyMerchantCollected(harvestItemId, count);
            LedgerSystem.Instance?.RecordTodayItemCollected(count);
            return true;
        }

        private void HandleDayAdvanced(int dayIndex)
        {
            Debug.Log("[Farm] OnDayAdvanced received - checking crops (dayIndex=" + dayIndex + ")");
            ResolveReferencesIfNeeded();
            if (trackedTiles.Count == 0 && trackedWorldPlots.Count == 0)
            {
                Debug.Log("[Farm] No tracked farm tiles (Plant/Water never registered tiles, or save cleared list). Day tick will not update crops.");
            }

            float growthMultiplier = FarmUtilityWaterGrowthMultiplier.Apply(
                FarmDayNightGrowthMultiplier.Apply(
                    dailyCycle != null ? dailyCycle.GetGrowthMultiplier() : 1f));
            DailyCycleEnvironmentSnapshot.GetForDailyCycle(dailyCycle, out SeasonType season, out WeatherType weather);
            for (int i = 0; i < trackedTiles.Count; i++)
            {
                FarmTile tile = trackedTiles[i];
                if (tile == null)
                {
                    continue;
                }

                Debug.Log("[Farm] Tile state (before day tick): " + tile.State + " days: " + tile.DaysGrown + " wateredToday: " + tile.IsWateredToday + " on " + tile.gameObject.name);
                tile.AdvanceDaySeasonal(growthMultiplier, season, weather);
                Debug.Log("[Farm] Tile state (after day tick): " + tile.State + " days: " + tile.DaysGrown + " on " + tile.gameObject.name);
            }
        }

        private void TryTrackTile(FarmTile tile)
        {
            if (tile != null && !trackedTiles.Contains(tile))
            {
                trackedTiles.Add(tile);
            }
        }

        /// <summary>World farm plots use <see cref="FarmPlotWorldInteract"/>, not <see cref="FarmTile"/>; register so day-tick diagnostics match actual plots.</summary>
        public void RegisterWorldPlotIfNeeded(FarmPlotWorldInteract plot)
        {
            if (plot == null || trackedWorldPlots.Contains(plot))
            {
                return;
            }

            trackedWorldPlots.Add(plot);
        }

        private float ApplyHeroResourceCost(float baseCost)
        {
            float multiplier = heroRoster != null ? heroRoster.GetActiveHeroResourceCostMultiplier() : 1f;
            return baseCost * multiplier;
        }

        private float GetActionCost(string action)
        {
            if (staminaTable == null)
            {
                return ApplyWeatherCost(ApplyHeroResourceCost(1f));
            }

            float configured = staminaTable.GetCost(action);
            float fallback = configured > 0f ? configured : 1f;
            return ApplyWeatherCost(ApplyHeroResourceCost(fallback));
        }

        /// <summary>V9 C07 §20.6 — working a plot in a storm costs more stamina. Outdoor only, and
        /// 1.0 whenever no WeatherSystem is present, so farm tests keep their original costs.
        /// Attacking is not scaled this way: §22 fixes that at 1 per connected hit.</summary>
        private static float ApplyWeatherCost(float cost)
        {
            return cost * WeatherOutdoorEffectBridge.GetStaminaMultiplier();
        }

        private bool TrySpendStamina(float cost, string action)
        {
            float amount = Mathf.Max(0f, cost);
            if (amount <= 0f)
            {
                return true;
            }

            PlayerStats stats = PlayerStats.Instance ??
                UnityEngine.Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats != null)
            {
                if (!stats.HasStamina(amount))
                {
                    if (stats.CurrentStamina <= 0f)
                    {
                        ErrorToastBridge.ShowStaminaDepleted();
                    }

                    return false;
                }

                stats.SpendStamina(amount);
                return true;
            }

            if (fatigue == null)
            {
                Debug.LogWarning($"[FarmSystem] {action} running without FatigueSystem; skipping stamina spend.");
                return true;
            }

            if (fatigue.TrySpendStamina(amount))
            {
                return true;
            }

            if (fatigue.CurrentStamina <= 0f)
            {
                ErrorToastBridge.ShowStaminaDepleted();
            }

            return false;
        }
    }
}

