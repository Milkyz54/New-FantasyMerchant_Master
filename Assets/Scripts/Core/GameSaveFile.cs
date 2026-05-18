using System;

namespace FantasyMerchant.Core
{
    [Serializable]
    public class AnimalFarmSlotSnapshot
    {
        public string animalDefId;
        public int phase;
        public int productionDaysAccumulated;
        public int lastFedDayIndex;
        public int affection;
    }

    [Serializable]
    public class AnimalFarmPenSnapshot
    {
        public string instanceGuid;
        public string buildingId;
        public AnimalFarmSlotSnapshot[] slots;
    }

    [Serializable]
    public class PlacedBuildingSnapshot
    {
        public string instanceGuid;
        public string buildingId;
        public float worldX;
        public float worldY;
        public float worldZ;
    }

    [Serializable]
    public class InventoryItemSnapshot
    {
        public string itemId;
        public int quantity;
    }

    /// <summary>Serializable hero roster row for save/load (enums as ints for JsonUtility).</summary>
    [Serializable]
    public class HeroRosterSnapshot
    {
        public string heroId;
        public int heroGrade;
        public int level;
        public bool assignedToCityDefense;
        public int specialization;
    }

    [Serializable]
    public class FarmPlotSnapshot
    {
        public string instanceGuid;
        /// <summary>Matches <see cref="FantasyMerchant.Farm.FarmPlotWorldInteract.PlotState"/> name (Empty/Seeded/Growing/Ready).</summary>
        public string state;
        /// <summary>Seed inventory item id (empty when plot is idle).</summary>
        public string cropId;
        public int daysGrown;
        public int totalGrowDays;
        public float worldX;
        public float worldY;
    }

    [Serializable]
    public class GameSaveFile
    {
        /// <summary>0 = legacy payload (gold + hero only). 1 = extended payload with inventory, farm plots, watering can, animal pens.</summary>
        public int saveDataVersion;
        public int gold;
        public string playerHeroId;
        public int savedAtUnixSeconds;
        /// <summary>Display day index (<see cref="FantasyMerchant.Environment.DailyCycleSystem.TotalDaysElapsed"/> + 1).</summary>
        public int currentDay;
        /// <summary>Matches <see cref="FantasyMerchant.Environment.DailyCycleSystem.TotalDaysElapsed"/> (completed day ticks).</summary>
        public int totalGameDaysElapsed;
        /// <summary><see cref="FantasyMerchant.Environment.WeatherType"/> ordinal; -1 = legacy save (re-roll once on load).</summary>
        public int currentWeather = -1;
        public PlacedBuildingSnapshot[] placedBuildings;
        public InventoryItemSnapshot[] inventoryItems;
        public AnimalFarmPenSnapshot[] animalFarmPens;
        public FarmPlotSnapshot[] farmPlots;
        public int wateringCanCharge;
        /// <summary>When non-null, replaces full roster on load (grades, levels, city defense, specialization).</summary>
        public HeroRosterSnapshot[] heroRosterSnapshots;
        /// <summary>Matches <see cref="FantasyMerchant.Hero.HeroRosterSystem"/> switch cooldown day index.</summary>
        public int heroNextAllowedSwitchDay;
    }
}
