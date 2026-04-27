using System.Collections.Generic;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public class FarmPanel : MonoBehaviour
    {
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private MapZoneManager zoneManager;
        [SerializeField] private FarmSystem farmSystem;
        [SerializeField] private CropData defaultCrop;
        [SerializeField] private List<FarmTile> farmTiles = new List<FarmTile>();
        [SerializeField] private GameObject panelRoot;
        private int totalPlanted;
        private int totalWatered;
        private int totalHarvested;

        public int TotalPlanted => totalPlanted;
        public int TotalWatered => totalWatered;
        public int TotalHarvested => totalHarvested;

        private void Awake()
        {
            zoneManager ??= MapZoneManager.Instance;
            if (panelRoot == null)
            {
                panelRoot = gameObject;
            }
        }

        private void Update()
        {
            zoneManager ??= MapZoneManager.Instance;
            if (zoneManager == null || zoneManager.CurrentZone != ZoneType.Farm)
            {
                return;
            }

            if (!Input.GetKeyDown(interactKey))
            {
                return;
            }

            bool canToggleRoot = panelRoot != null && panelRoot != gameObject;
            bool nextActive = !canToggleRoot || !panelRoot.activeSelf;
            if (canToggleRoot)
            {
                panelRoot.SetActive(nextActive);
            }

            if (nextActive)
            {
                UIManager.Instance?.ShowPrompt("Farm Panel opened");
            }
        }

        public int PlantAll()
        {
            if (farmSystem == null || defaultCrop == null)
            {
                return 0;
            }

            int planted = 0;
            for (int i = 0; i < farmTiles.Count; i++)
            {
                FarmTile tile = farmTiles[i];
                if (tile != null && tile.Crop == null && farmSystem.PlantCrop(tile, defaultCrop))
                {
                    planted++;
                }
            }

            totalPlanted += planted;
            return planted;
        }

        public int WaterAll()
        {
            if (farmSystem == null)
            {
                return 0;
            }

            int watered = 0;
            for (int i = 0; i < farmTiles.Count; i++)
            {
                FarmTile tile = farmTiles[i];
                if (tile != null && tile.Crop != null && !tile.IsReady && farmSystem.WaterCrop(tile))
                {
                    watered++;
                }
            }

            totalWatered += watered;
            return watered;
        }

        public int HarvestAll()
        {
            if (farmSystem == null)
            {
                return 0;
            }

            int harvested = 0;
            for (int i = 0; i < farmTiles.Count; i++)
            {
                FarmTile tile = farmTiles[i];
                if (tile != null && tile.IsReady && farmSystem.Harvest(tile))
                {
                    harvested++;
                }
            }

            totalHarvested += harvested;
            return harvested;
        }
    }
}
