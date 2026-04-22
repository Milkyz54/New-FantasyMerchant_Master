using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FarmPlotState
{
    public string plotID;
    public string cropItemID;
    public string cropNameTH;
    public Season preferredSeason = Season.Spring;
    public int daysToHarvest = 3;
    public int daysGrown;
    public int yieldAmount = 3;
    public bool isPlanted;
    public bool readyToHarvest;
    public int timesWatered;
}

public class FarmManager : MonoBehaviour
{
    public static FarmManager Instance { get; private set; }

    [Header("Farm Settings")]
    public List<FarmPlotState> plots = new();
    [Range(0.2f, 2f)] public float weatherGrowthMultiplier = 1f;
    [Range(0.5f, 1.5f)] public float offSeasonGrowthMultiplier = 0.5f;

    public event Action<FarmPlotState> OnPlotUpdated;
    public event Action<FarmPlotState, int> OnHarvestCompleted;
    public event Action<FarmPlotState, UtilityItemData> OnPlotWatered;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        EnsureDefaultPlots();

        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
    }

    public bool PlantCrop(string plotID, string cropItemID, string cropNameTH, Season preferredSeason, int daysToHarvest = 3, int yieldAmount = 3)
    {
        var plot = GetPlot(plotID);
        if (plot == null || plot.isPlanted) return false;

        plot.cropItemID = cropItemID;
        plot.cropNameTH = string.IsNullOrWhiteSpace(cropNameTH) ? cropItemID : cropNameTH;
        plot.preferredSeason = preferredSeason;
        plot.daysToHarvest = Mathf.Max(1, daysToHarvest);
        plot.daysGrown = 0;
        plot.yieldAmount = Mathf.Max(1, yieldAmount);
        plot.isPlanted = true;
        plot.readyToHarvest = false;
        plot.timesWatered = 0;
        OnPlotUpdated?.Invoke(plot);
        return true;
    }

    public bool UseWateringItem(string plotID, string utilityItemID, bool fromWarehouse = true)
    {
        var plot = GetPlot(plotID);
        var inventory = Inventory.Instance;
        var utility = CSVLoader.Instance?.GetUtilityItem(utilityItemID);
        if (plot == null || inventory == null || utility == null) return false;
        if (!plot.isPlanted || plot.readyToHarvest) return false;
        if (!string.Equals(utility.effectType, "Watering", StringComparison.OrdinalIgnoreCase)) return false;

        bool consumed = inventory.RemoveItem(utilityItemID, 1, fromWarehouse, $"watering:{plotID}");
        if (!consumed) return false;

        plot.daysGrown = Mathf.Min(plot.daysToHarvest, plot.daysGrown + Mathf.Max(1, utility.growthDays));
        plot.yieldAmount += Mathf.Max(0, utility.yieldBonus);
        plot.timesWatered++;
        if (plot.daysGrown >= plot.daysToHarvest)
            plot.readyToHarvest = true;

        OnPlotWatered?.Invoke(plot, utility);
        OnPlotUpdated?.Invoke(plot);
        return true;
    }

    public int Harvest(string plotID)
    {
        var plot = GetPlot(plotID);
        if (plot == null || !plot.readyToHarvest || Inventory.Instance == null) return 0;
        if (!Inventory.Instance.AddItem(plot.cropItemID, plot.yieldAmount, toWarehouse: true, desc: $"farm:{plot.plotID}"))
            return 0;

        int harvested = plot.yieldAmount;
        OnHarvestCompleted?.Invoke(plot, harvested);
        plot.isPlanted = false;
        plot.readyToHarvest = false;
        plot.daysGrown = 0;
        plot.cropItemID = string.Empty;
        plot.cropNameTH = string.Empty;
        plot.yieldAmount = 0;
        plot.timesWatered = 0;
        OnPlotUpdated?.Invoke(plot);
        return harvested;
    }

    public void SetWeatherGrowthMultiplier(float multiplier)
        => weatherGrowthMultiplier = Mathf.Clamp(multiplier, 0.2f, 2f);

    public FarmPlotState GetPlot(string plotID)
        => plots.Find(p => p.plotID == plotID);

    public bool AddPlot(string plotID)
    {
        if (string.IsNullOrWhiteSpace(plotID)) return false;
        if (plots.Exists(p => p.plotID == plotID)) return false;
        plots.Add(new FarmPlotState { plotID = plotID });
        return true;
    }

    public int GetDaysUntilHarvest(string plotID)
    {
        var plot = GetPlot(plotID);
        if (plot == null || !plot.isPlanted) return -1;
        return Mathf.Max(0, plot.daysToHarvest - plot.daysGrown);
    }

    public float GetEstimatedRealSecondsUntilHarvest(string plotID)
    {
        int daysLeft = GetDaysUntilHarvest(plotID);
        if (daysLeft < 0) return -1f;
        float secondsPerGameDay = Mathf.Max(1f, (GameTimeManager.Instance?.realSecondsPerGameHour ?? 60f) * 24f);
        return daysLeft * secondsPerGameDay;
    }

    void HandleDayEnd(CalendarDate date)
    {
        Season currentSeason = GameTimeManager.Instance?.CurrentSeason ?? Season.Spring;
        float weatherBonus = WeatherManager.Instance?.FarmGrowthMultiplier ?? 1f;
        foreach (var plot in plots)
        {
            if (plot == null || !plot.isPlanted || plot.readyToHarvest) continue;

            float seasonMult = currentSeason == plot.preferredSeason ? 1f : offSeasonGrowthMultiplier;
            int growth = Mathf.Max(1, Mathf.RoundToInt(weatherGrowthMultiplier * weatherBonus * seasonMult));
            plot.daysGrown += growth;
            if (plot.daysGrown >= plot.daysToHarvest)
                plot.readyToHarvest = true;

            OnPlotUpdated?.Invoke(plot);
        }
    }

    public List<FarmPlotState> GetSaveData() => new(plots);

    public void LoadFarm(List<FarmPlotState> savedPlots)
    {
        plots = savedPlots ?? new List<FarmPlotState>();
        EnsureDefaultPlots();
    }

    public void EnsureDefaultPlots()
    {
        if (plots == null) plots = new List<FarmPlotState>();
        if (!plots.Exists(p => p.plotID == "PLOT001")) plots.Add(new FarmPlotState { plotID = "PLOT001" });
        if (!plots.Exists(p => p.plotID == "PLOT002")) plots.Add(new FarmPlotState { plotID = "PLOT002" });
        if (!plots.Exists(p => p.plotID == "PLOT003")) plots.Add(new FarmPlotState { plotID = "PLOT003" });
    }
}
