using System.Collections.Generic;
using FantasyMerchant.Farm;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class FarmPlotUI : MonoBehaviour
    {
        public Transform plotContainer;
        public GameObject farmPlotCellPrefab;
        [SerializeField] private List<FarmTile> farmTiles = new List<FarmTile>();
        [SerializeField] private FarmSystem farmSystem;

        private readonly List<GameObject> _cells = new();

        private void Start()
        {
            Rebuild();
        }

        public void Rebuild()
        {
            foreach (GameObject cell in _cells)
            {
                if (cell != null)
                {
                    Destroy(cell);
                }
            }

            _cells.Clear();
            if (plotContainer == null || farmPlotCellPrefab == null)
            {
                return;
            }

            foreach (FarmTile tile in farmTiles)
            {
                GameObject go = Instantiate(farmPlotCellPrefab, plotContainer);
                _cells.Add(go);

                TextMeshProUGUI label = go.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    string crop = tile != null && tile.Crop != null ? tile.Crop.CropId : "Empty";
                    int pct = 0;
                    if (tile != null && tile.Crop != null && tile.Crop.GrowDays > 0)
                    {
                        pct = Mathf.RoundToInt((float)tile.DaysGrown / tile.Crop.GrowDays * 100f);
                    }

                    label.text = $"{crop}\nGrowth {pct}%";
                }
            }
        }

        public void WaterPlot(int plotIndex)
        {
            if (farmSystem == null || plotIndex < 0 || plotIndex >= farmTiles.Count)
            {
                return;
            }

            farmSystem.WaterCrop(farmTiles[plotIndex]);
            Rebuild();
        }

        public void Harvest(int plotIndex)
        {
            if (farmSystem == null || plotIndex < 0 || plotIndex >= farmTiles.Count)
            {
                return;
            }

            farmSystem.Harvest(farmTiles[plotIndex]);
            Rebuild();
        }
    }
}
