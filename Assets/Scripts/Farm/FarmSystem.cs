using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using System.Collections.Generic;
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

        public void Initialize()
        {
            if (staminaTable == null)
            {
                staminaTable = FindAnyObjectByType<StaminaCostTable>();
            }

            if (fatigue == null)
            {
                fatigue = FindAnyObjectByType<FatigueSystem>();
            }

            if (inventory == null)
            {
                inventory = FindAnyObjectByType<InventorySystem>();
            }

            if (dailyCycle == null)
            {
                dailyCycle = FindAnyObjectByType<DailyCycleSystem>();
            }

            staminaTable?.Initialize();
            if (heroRoster == null)
            {
                heroRoster = FindAnyObjectByType<HeroRosterSystem>();
            }

            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }
        }

        private void OnDestroy()
        {
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        public bool PlantCrop(FarmTile tile, CropData crop)
        {
            if (tile == null || crop == null || staminaTable == null || fatigue == null)
            {
                return false;
            }

            float cost = ApplyHeroResourceCost(staminaTable.GetCost("Plant"));
            if (!fatigue.TrySpendStamina(cost))
            {
                return false;
            }

            tile.Plant(crop);
            TryTrackTile(tile);
            return true;
        }

        public bool WaterCrop(FarmTile tile)
        {
            if (tile == null || staminaTable == null || fatigue == null)
            {
                return false;
            }

            float cost = ApplyHeroResourceCost(staminaTable.GetCost("Water"));
            if (!fatigue.TrySpendStamina(cost))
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
            if (tile == null || staminaTable == null || fatigue == null || inventory == null || !tile.IsReady || tile.Crop == null)
            {
                return false;
            }

            float cost = ApplyHeroResourceCost(staminaTable.GetCost("Harvest"));
            if (!fatigue.TrySpendStamina(cost))
            {
                return false;
            }

            string cropId = tile.Crop.CropId;
            int count = tile.Harvest();
            inventory.AddItem(cropId, count);
            return true;
        }

        private void HandleDayAdvanced(int _)
        {
            float growthMultiplier = dailyCycle != null ? dailyCycle.GetGrowthMultiplier() : 1f;
            for (int i = 0; i < trackedTiles.Count; i++)
            {
                trackedTiles[i]?.AdvanceDay(growthMultiplier);
            }
        }

        private void TryTrackTile(FarmTile tile)
        {
            if (tile != null && !trackedTiles.Contains(tile))
            {
                trackedTiles.Add(tile);
            }
        }

        private float ApplyHeroResourceCost(float baseCost)
        {
            float multiplier = heroRoster != null ? heroRoster.GetActiveHeroResourceCostMultiplier() : 1f;
            return baseCost * multiplier;
        }
    }
}
