using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FarmPlotUI : MonoBehaviour
{
    public Transform plotContainer;
    public GameObject farmPlotCellPrefab;

    private readonly List<GameObject> _cells = new();

    void Start()
    {
        if (FarmManager.Instance != null)
            FarmManager.Instance.OnPlotUpdated += HandlePlotUpdated;
        Rebuild();
    }

    void OnDestroy()
    {
        if (FarmManager.Instance != null)
            FarmManager.Instance.OnPlotUpdated -= HandlePlotUpdated;
    }

    void HandlePlotUpdated(FarmPlotState _) => Rebuild();

    public void Rebuild()
    {
        foreach (var c in _cells) if (c != null) Destroy(c);
        _cells.Clear();
        if (plotContainer == null || farmPlotCellPrefab == null || FarmManager.Instance == null) return;

        foreach (var plot in FarmManager.Instance.plots)
        {
            var go = Instantiate(farmPlotCellPrefab, plotContainer);
            _cells.Add(go);

            var label = go.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                string crop = plot.isPlanted ? plot.cropNameTH : "Empty";
                float pct = plot.daysToHarvest > 0 ? (float)plot.daysGrown / plot.daysToHarvest : 0f;
                label.text = $"{plot.plotID} {crop}\nGrowth {Mathf.RoundToInt(pct * 100)}%";
            }
        }
    }

    public void WaterPlot(int plotIndex)
    {
        if (FarmManager.Instance == null || plotIndex < 0 || plotIndex >= FarmManager.Instance.plots.Count) return;
        string plotID = FarmManager.Instance.plots[plotIndex].plotID;
        if (Inventory.Instance != null && Inventory.Instance.RemoveItem("UT001", 1, true, "farm water"))
            FarmManager.Instance.UseWateringItem(plotID, "UT001", fromWarehouse: false);
    }

    public void Harvest(int plotIndex)
    {
        if (FarmManager.Instance == null || plotIndex < 0 || plotIndex >= FarmManager.Instance.plots.Count) return;
        FarmManager.Instance.Harvest(FarmManager.Instance.plots[plotIndex].plotID);
    }
}
