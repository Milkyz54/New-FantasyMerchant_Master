using System;
using System.Collections.Generic;
using System.Reflection;
using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;

namespace FantasyMerchant.Farm
{
    public class FarmPanel : MonoBehaviour
    {
        [SerializeField] private MapZoneManager zoneManager;
        [SerializeField] private FarmSystem farmSystem;
        [SerializeField] private CropData defaultCrop;
        [SerializeField] private List<FarmTile> farmTiles = new List<FarmTile>();
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Button plantAllButton;
        [SerializeField] private Button waterAllButton;
        [SerializeField] private Button harvestAllButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private string selectedSeedItemId;
        [SerializeField, Min(0.5f)] private float farmActionMoveSpeed = 2.5f;
        [SerializeField, Min(0.05f)] private float arriveDistance = 0.35f;
        [SerializeField] private Vector3 tileStandOffset = new Vector3(0f, -0.6f, 0f);
        [SerializeField, Min(0f)] private float actionPauseSeconds = 0.2f;
        [SerializeField, Min(0.1f)] private float maxMoveSecondsPerTile = 4f;
        private int totalPlanted;
        private int totalWatered;
        private int totalHarvested;
        private bool seedSelectionMode;
        private bool actionInProgress;
        private CanvasGroup panelCanvasGroup;
        private readonly Dictionary<string, CropData> runtimeCropBySeed = new Dictionary<string, CropData>();

        private enum FarmUiTab
        {
            Animals,
            Storage
        }

        private FarmUiTab activeFarmTab = FarmUiTab.Animals;
        private GameObject farmTabBarRoot;
        private GameObject animalsTabRoot;
        private GameObject storageTabRoot;
        private Transform animalsListContent;
        private Button farmTabAnimalsButton;
        private Button farmTabStorageButton;
        private Transform storageListContent;

        public int TotalPlanted => totalPlanted;
        public int TotalWatered => totalWatered;
        public int TotalHarvested => totalHarvested;

        private void Awake()
        {
            zoneManager ??= MapZoneManager.Instance;
            farmSystem ??= UnityEngine.Object.FindFirstObjectByType<FarmSystem>();
            if (panelRoot == null)
            {
                panelRoot = gameObject;
            }

            panelCanvasGroup = panelRoot.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = panelRoot.AddComponent<CanvasGroup>();
            }

            WireButtonsIfNeeded();
            EnsureFarmTabUi();
            DisableRaycastOnAllTmpUnderFarmPanel();
        }

        public void OpenPanel()
        {
            // If a previous action coroutine or temporary seed-selection listeners were left behind,
            // reset to a clean interactive state every time the panel opens.
            StopAllCoroutines();
            actionInProgress = false;
            seedSelectionMode = false;

            this.gameObject.SetActive(true);
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
            else
            {
                panelRoot = gameObject;
                panelRoot.SetActive(true);
            }

            // Force visible even if a previous state disabled this root.
            gameObject.SetActive(true);
            SetPanelVisible(true);

            if (panelRoot != null)
            {
                panelRoot.transform.SetAsLastSibling();
            }
            else
            {
                transform.SetAsLastSibling();
            }

            WireButtonsIfNeeded();
            ExitSeedSelectionMode();
            BindCloseButton();
            UIManager.Instance?.ShowPrompt("Warehouse opened.");
            activeFarmTab = FarmUiTab.Animals;
            RecoverLivestockPenRegistrations();
            RefreshFarmTabVisibility();
            DisableRaycastOnAllTmpUnderFarmPanel();
        }

        private void Update()
        {
            // Farm panel is opened by FarmInteraction/InteractionManager only.
            // Do not bind E here, otherwise it conflicts with interaction flow.
        }

        public int PlantAll()
        {
            if (farmSystem == null)
            {
                return 0;
            }

            CropCatalog.EnsureLoaded(UnityEngine.Object.FindFirstObjectByType<CsvDataLibrary>());
            string seedItemId = selectedSeedItemId;
            if (string.IsNullOrWhiteSpace(seedItemId) && defaultCrop != null)
            {
                if (CropCatalog.TryGetByCropId(defaultCrop.CropId, out CropDefinition defByCrop))
                {
                    seedItemId = defByCrop.SeedItemId;
                }
                else
                {
                    seedItemId = defaultCrop.CropId;
                }
            }

            if (string.IsNullOrWhiteSpace(seedItemId))
            {
                List<string> available = GetAvailableSeedItemIdsFromInventory();
                if (available.Count > 0)
                {
                    seedItemId = available[0];
                }
            }

            if (string.IsNullOrWhiteSpace(seedItemId))
            {
                return 0;
            }

            CropData crop = ResolveCropForSeed(seedItemId);
            if (crop == null)
            {
                return 0;
            }

            if (TryShowSeasonalPlantDenial(crop.CropId, seedItemId))
            {
                return 0;
            }

            int planted = 0;
            for (int i = 0; i < farmTiles.Count; i++)
            {
                FarmTile tile = farmTiles[i];
                if (tile == null || tile.Crop != null)
                {
                    continue;
                }

                if (InventorySystem.Instance == null || !InventorySystem.Instance.RemoveItem(seedItemId, 1))
                {
                    break;
                }

                if (farmSystem.PlantCrop(tile, crop))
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

        public void OnPlantAllPressed()
        {
            if (actionInProgress || activeFarmTab != FarmUiTab.Animals)
            {
                return;
            }

            if (!seedSelectionMode)
            {
                EnterSeedSelectionMode();
                return;
            }
        }

        public void OnWaterAllPressed()
        {
            if (actionInProgress || activeFarmTab != FarmUiTab.Animals)
            {
                return;
            }

            StartCoroutine(RunActionOnTilesCoroutine(
                tile => tile != null && tile.Crop != null && !tile.IsReady,
                tile => farmSystem != null && farmSystem.WaterCrop(tile),
                "Water",
                count =>
                {
                    totalWatered += count;
                    UIManager.Instance?.ShowPrompt($"Watered: {count}");
                }));
        }

        public void OnHarvestAllPressed()
        {
            if (actionInProgress || activeFarmTab != FarmUiTab.Animals)
            {
                return;
            }

            StartCoroutine(RunActionOnTilesCoroutine(
                tile => tile != null && tile.IsReady,
                tile => farmSystem != null && farmSystem.Harvest(tile),
                "Harvest",
                count =>
                {
                    totalHarvested += count;
                    UIManager.Instance?.ShowPrompt($"Harvested: {count}");
                }));
        }

        private void WireButtonsIfNeeded()
        {
            plantAllButton ??= transform.Find("PlantAllButton")?.GetComponent<Button>();
            waterAllButton ??= transform.Find("WaterAllButton")?.GetComponent<Button>();
            harvestAllButton ??= transform.Find("HarvestAllButton")?.GetComponent<Button>();
            backButton ??= transform.Find("BackButton")?.GetComponent<Button>();
            closeButton ??= transform.Find("CloseButton")?.GetComponent<Button>();
            titleText ??= transform.Find("Title")?.GetComponent<TextMeshProUGUI>();

            if (plantAllButton != null)
            {
                plantAllButton.onClick.RemoveListener(OnPlantAllPressed);
                plantAllButton.onClick.AddListener(OnPlantAllPressed);
            }

            if (waterAllButton != null)
            {
                waterAllButton.onClick.RemoveListener(OnWaterAllPressed);
                waterAllButton.onClick.AddListener(OnWaterAllPressed);
            }

            if (harvestAllButton != null)
            {
                harvestAllButton.onClick.RemoveListener(OnHarvestAllPressed);
                harvestAllButton.onClick.AddListener(OnHarvestAllPressed);
            }

            if (backButton != null)
            {
                backButton.onClick.RemoveListener(OnBackPressed);
                backButton.onClick.AddListener(OnBackPressed);
            }

            BindCloseButton();

            DisableRaycastOnTmpUnderButton(plantAllButton);
            DisableRaycastOnTmpUnderButton(waterAllButton);
            DisableRaycastOnTmpUnderButton(harvestAllButton);
            DisableRaycastOnTmpUnderButton(backButton);
            DisableRaycastOnAllTmpUnderFarmPanel();
        }

        private void BindCloseButton()
        {
            Transform root = panelRoot != null ? panelRoot.transform : transform;
            if (closeButton == null)
            {
                Transform t = root.Find("CloseButton");
                if (t != null)
                {
                    closeButton = t.GetComponent<Button>();
                }
            }

            if (closeButton == null)
            {
                Button[] buttons = root.GetComponentsInChildren<Button>(true);
                for (int i = 0; i < buttons.Length; i++)
                {
                    if (buttons[i] != null &&
                        string.Equals(buttons[i].gameObject.name, "CloseButton", StringComparison.Ordinal))
                    {
                        closeButton = buttons[i];
                        break;
                    }
                }
            }

            if (closeButton == null)
            {
                return;
            }

            closeButton.onClick.RemoveListener(OnCloseButtonClicked);
            closeButton.onClick.AddListener(OnCloseButtonClicked);
            DisableRaycastOnTmpUnderButton(closeButton);
            closeButton.transform.SetAsLastSibling();
        }

        private void OnCloseButtonClicked()
        {
            Debug.Log("Close clicked");
            OnClosePressed();
        }

        private static void DisableRaycastOnTmpUnderButton(Button button)
        {
            if (button == null)
            {
                return;
            }

            TextMeshProUGUI[] tmps = button.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < tmps.Length; i++)
            {
                if (tmps[i] != null)
                {
                    tmps[i].raycastTarget = false;
                }
            }
        }

        /// <summary>Stops TMP labels from eating clicks on any button in the farm panel (same idea as NpcShopPanel).</summary>
        private void DisableRaycastOnAllTmpUnderFarmPanel()
        {
            Transform root = panelRoot != null ? panelRoot.transform : transform;
            TextMeshProUGUI[] tmps = root.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < tmps.Length; i++)
            {
                if (tmps[i] != null)
                {
                    tmps[i].raycastTarget = false;
                }
            }
        }

        private void EnterSeedSelectionMode()
        {
            activeFarmTab = FarmUiTab.Animals;
            RefreshFarmTabVisibility();

            List<string> inventorySeedIds = GetAvailableSeedItemIdsFromInventory();
            List<CropData> availableSeeds = new List<CropData>();
            List<string> availableSeedItemIds = new List<string>();
            for (int i = 0; i < inventorySeedIds.Count; i++)
            {
                string seedItemId = inventorySeedIds[i];
                CropData crop = ResolveCropForSeed(seedItemId);
                if (crop == null)
                {
                    continue;
                }

                availableSeeds.Add(crop);
                availableSeedItemIds.Add(seedItemId);
            }

            if (availableSeeds.Count == 0)
            {
                seedSelectionMode = true;
                if (titleText != null)
                {
                    titleText.text = "No Seed In Bag";
                }

                if (backButton != null)
                {
                    backButton.gameObject.SetActive(true);
                }

                SetupEmptySeedStateButton(plantAllButton, "No seed found");
                SetupEmptySeedStateButton(waterAllButton, "Add seed items");
                SetupEmptySeedStateButton(harvestAllButton, "then try again");
                UIManager.Instance?.ShowPrompt("No seed found in bag.");
                return;
            }

            seedSelectionMode = true;
            if (titleText != null)
            {
                titleText.text = "Select Seed (Bag)";
            }

            if (backButton != null)
            {
                backButton.gameObject.SetActive(true);
            }

            SetupSeedButton(plantAllButton, availableSeeds, availableSeedItemIds, 0);
            SetupSeedButton(waterAllButton, availableSeeds, availableSeedItemIds, 1);
            SetupSeedButton(harvestAllButton, availableSeeds, availableSeedItemIds, 2);
        }

        private void ExitSeedSelectionMode()
        {
            seedSelectionMode = false;
            if (titleText != null)
            {
                titleText.text = "Warehouse";
            }

            if (backButton != null)
            {
                backButton.gameObject.SetActive(false);
            }

            SetButtonLabel(plantAllButton, "Plant All");
            SetButtonLabel(waterAllButton, "Water All");
            SetButtonLabel(harvestAllButton, "Harvest All");
            SetButtonInteractable(plantAllButton, true);
            SetButtonInteractable(waterAllButton, true);
            SetButtonInteractable(harvestAllButton, true);

            WireButtonsIfNeeded();
        }

        private void SetupSeedButton(Button button, List<CropData> seeds, List<string> seedItemIds, int index)
        {
            if (button == null)
            {
                return;
            }

            if (index >= seeds.Count)
            {
                button.gameObject.SetActive(false);
                return;
            }

            button.gameObject.SetActive(true);
            SetButtonInteractable(button, true);
            CropData selected = seeds[index];
            string selectedSeedId = seedItemIds[index];
            int count = InventorySystem.Instance != null ? InventorySystem.Instance.GetCount(selectedSeedId) : 0;
            SetButtonLabel(button, $"{BeautifySeedLabel(selectedSeedId)} x{count}");
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                defaultCrop = selected;
                selectedSeedItemId = selectedSeedId;
                ExitSeedSelectionMode();
                SetPanelVisible(false);
                StartPlantAllWithSelectedSeed(selectedSeedId);
            });
        }

        private static void SetButtonLabel(Button button, string label)
        {
            if (button == null)
            {
                return;
            }

            TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (text != null)
            {
                text.text = label;
            }
        }

        private static void SetButtonInteractable(Button button, bool interactable)
        {
            if (button != null)
            {
                button.interactable = interactable;
            }
        }

        private static void SetupEmptySeedStateButton(Button button, string label)
        {
            if (button == null)
            {
                return;
            }

            button.gameObject.SetActive(true);
            SetButtonLabel(button, label);
            SetButtonInteractable(button, false);
            button.onClick.RemoveAllListeners();
        }

        private List<string> GetAvailableSeedItemIdsFromInventory()
        {
            List<string> result = new List<string>();
            InventorySystem inventory = InventorySystem.Instance;
            if (inventory == null)
            {
                return result;
            }

            FieldInfo countsField = typeof(InventorySystem).GetField("itemCounts", BindingFlags.NonPublic | BindingFlags.Instance);
            if (countsField?.GetValue(inventory) is Dictionary<string, int> itemCounts)
            {
                foreach (KeyValuePair<string, int> pair in itemCounts)
                {
                    if (pair.Value <= 0 || string.IsNullOrWhiteSpace(pair.Key))
                    {
                        continue;
                    }

                    string id = pair.Key.Trim();
                    if (IsPlantableInventoryId(id))
                    {
                        result.Add(id);
                    }
                }
            }

            if (result.Count == 0 && defaultCrop != null && !string.IsNullOrWhiteSpace(defaultCrop.CropId))
            {
                CropCatalog.EnsureLoaded(UnityEngine.Object.FindFirstObjectByType<CsvDataLibrary>());
                if (CropCatalog.TryGetByCropId(defaultCrop.CropId, out CropDefinition def))
                {
                    int c = inventory.GetCount(def.SeedItemId);
                    if (c > 0)
                    {
                        result.Add(def.SeedItemId);
                    }
                }
                else
                {
                    int fallbackCount = inventory.GetCount(defaultCrop.CropId);
                    if (fallbackCount > 0 && IsPlantableInventoryId(defaultCrop.CropId))
                    {
                        result.Add(defaultCrop.CropId);
                    }
                }
            }

            return result;
        }

        private bool IsPlantableInventoryId(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            CropCatalog.EnsureLoaded(UnityEngine.Object.FindFirstObjectByType<CsvDataLibrary>());
            return IsSeedItemId(itemId) || CropCatalog.IsRegisteredPlantingItem(itemId);
        }

        private int CountSeedsInInventory()
        {
            return GetAvailableSeedItemIdsFromInventory().Count;
        }

        private CropData ResolveCropForSeed(string seedItemId)
        {
            if (string.IsNullOrWhiteSpace(seedItemId))
            {
                return null;
            }

            string seedKey = seedItemId.Trim();
            if (runtimeCropBySeed.TryGetValue(seedKey, out CropData cached) && cached != null)
            {
                return cached;
            }

            CropCatalog.EnsureLoaded(UnityEngine.Object.FindFirstObjectByType<CsvDataLibrary>());
            if (CropCatalog.TryGetBySeedItemId(seedKey, out CropDefinition def))
            {
                CropData fromCsv = ScriptableObject.CreateInstance<CropData>();
                SetCropPrivateField(fromCsv, "cropId", def.CropId);
                SetCropPrivateField(fromCsv, "harvestItemId", def.HarvestItemId);
                SetCropPrivateField(fromCsv, "growDays", def.GrowDays);
                SetCropPrivateField(fromCsv, "staminaCost", 1f);
                SetCropPrivateField(fromCsv, "yieldCount", def.YieldCount);
                runtimeCropBySeed[seedKey] = fromCsv;
                return fromCsv;
            }

            if (defaultCrop != null && string.Equals(defaultCrop.CropId, seedKey, System.StringComparison.OrdinalIgnoreCase))
            {
                runtimeCropBySeed[seedKey] = defaultCrop;
                return defaultCrop;
            }

            if (!IsSeedItemId(seedKey))
            {
                return null;
            }

            CropData runtimeCrop = ScriptableObject.CreateInstance<CropData>();
            SetCropPrivateField(runtimeCrop, "cropId", seedKey);
            SetCropPrivateField(runtimeCrop, "harvestItemId", seedKey);
            SetCropPrivateField(runtimeCrop, "growDays", 1);
            SetCropPrivateField(runtimeCrop, "staminaCost", 1f);
            SetCropPrivateField(runtimeCrop, "yieldCount", 1);
            runtimeCropBySeed[seedKey] = runtimeCrop;
            return runtimeCrop;
        }

        private static bool IsSeedItemId(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string normalized = itemId.Trim();
            return normalized.IndexOf("seed", System.StringComparison.OrdinalIgnoreCase) >= 0
                || normalized.IndexOf("seed", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string BeautifySeedLabel(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return "Unknown Seed";
            }

            string name = ItemDatabase.GetItemDisplayName(itemId);
            return string.IsNullOrWhiteSpace(name) ? itemId.Trim() : name;
        }

        public void OnBackPressed()
        {
            if (activeFarmTab == FarmUiTab.Animals)
            {
                return;
            }

            if (!seedSelectionMode)
            {
                return;
            }

            ExitSeedSelectionMode();
            UIManager.Instance?.ShowPrompt("Back to Warehouse");
        }

        public void OnClosePressed()
        {
            if (seedSelectionMode)
            {
                ExitSeedSelectionMode();
            }

            SetPanelVisible(false);
            UIManager.Instance?.ShowPrompt("Warehouse closed.");
        }

        [ContextMenu("Debug Farm State")]
        public void DebugFarmState()
        {
            Debug.Log("[FarmPanel Debug] farmTiles.Count = " + farmTiles.Count);
            Debug.Log("[FarmPanel Debug] farmSystem assigned = " + (farmSystem != null));
            Debug.Log("[FarmPanel Debug] seeds in inventory = " + CountSeedsInInventory());
        }

        private void EnsureFarmTabUi()
        {
            if (farmTabBarRoot != null)
            {
                return;
            }

            Transform root = panelRoot != null ? panelRoot.transform : transform;
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            farmTabBarRoot = new GameObject("FarmTabBar");
            farmTabBarRoot.transform.SetParent(root, false);
            RectTransform barRt = farmTabBarRoot.AddComponent<RectTransform>();
            barRt.anchorMin = new Vector2(0f, 1f);
            barRt.anchorMax = new Vector2(1f, 1f);
            barRt.pivot = new Vector2(0.5f, 1f);
            barRt.sizeDelta = new Vector2(0f, 42f);
            barRt.anchoredPosition = new Vector2(0f, -2f);

            HorizontalLayoutGroup h = farmTabBarRoot.AddComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleCenter;
            h.spacing = 10f;
            h.padding = new RectOffset(10, 10, 4, 4);

            GameObject animalsGo = new GameObject("TabAnimals");
            animalsGo.transform.SetParent(barRt, false);
            LayoutElement la = animalsGo.AddComponent<LayoutElement>();
            la.flexibleWidth = 1f;
            la.preferredHeight = 34f;
            farmTabAnimalsButton = animalsGo.AddComponent<Button>();
            SetupSimpleButtonBackground(farmTabAnimalsButton, new Color(0.28f, 0.32f, 0.52f, 1f));
            AttachChildText(animalsGo.transform, font, "Animals", 14);

            GameObject storageGo = new GameObject("TabStorage");
            storageGo.transform.SetParent(barRt, false);
            LayoutElement ls = storageGo.AddComponent<LayoutElement>();
            ls.flexibleWidth = 1f;
            ls.preferredHeight = 34f;
            farmTabStorageButton = storageGo.AddComponent<Button>();
            SetupSimpleButtonBackground(farmTabStorageButton, new Color(0.42f, 0.34f, 0.2f, 1f));
            AttachChildText(storageGo.transform, font, "Storage", 14);

            farmTabAnimalsButton.onClick.AddListener(() =>
            {
                activeFarmTab = FarmUiTab.Animals;
                RecoverLivestockPenRegistrations();
                RefreshFarmTabVisibility();
                UIManager.Instance?.ShowPrompt("Animals tab — manage pens. Feed via animal interaction in world/barn.");
            });
            farmTabStorageButton.onClick.AddListener(() =>
            {
                activeFarmTab = FarmUiTab.Storage;
                RefreshFarmTabVisibility();
                UIManager.Instance?.ShowPrompt("Storage tab — read-only inventory view.");
            });

            animalsTabRoot = new GameObject("AnimalsTabContent");
            animalsTabRoot.transform.SetParent(root, false);
            RectTransform atr = animalsTabRoot.AddComponent<RectTransform>();
            atr.anchorMin = new Vector2(0f, 0f);
            atr.anchorMax = new Vector2(1f, 1f);
            atr.offsetMin = new Vector2(12f, 10f);
            atr.offsetMax = new Vector2(-12f, -48f);

            GameObject inner = new GameObject("AnimalsList");
            inner.transform.SetParent(atr, false);
            RectTransform ir = inner.AddComponent<RectTransform>();
            StretchRectFull(ir);
            VerticalLayoutGroup vlg = inner.AddComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.spacing = 10f;
            vlg.padding = new RectOffset(4, 4, 6, 6);
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;
            ContentSizeFitter cf = inner.AddComponent<ContentSizeFitter>();
            cf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            animalsListContent = inner.transform;

            storageTabRoot = new GameObject("StorageTabContent");
            storageTabRoot.transform.SetParent(root, false);
            RectTransform str = storageTabRoot.AddComponent<RectTransform>();
            str.anchorMin = new Vector2(0f, 0f);
            str.anchorMax = new Vector2(1f, 1f);
            str.offsetMin = new Vector2(12f, 10f);
            str.offsetMax = new Vector2(-12f, -48f);

            GameObject storageInner = new GameObject("StorageList");
            storageInner.transform.SetParent(str, false);
            RectTransform sir = storageInner.AddComponent<RectTransform>();
            StretchRectFull(sir);
            VerticalLayoutGroup svlg = storageInner.AddComponent<VerticalLayoutGroup>();
            svlg.childAlignment = TextAnchor.UpperLeft;
            svlg.spacing = 8f;
            svlg.padding = new RectOffset(8, 8, 8, 8);
            svlg.childControlHeight = true;
            svlg.childControlWidth = true;
            svlg.childForceExpandWidth = true;
            svlg.childForceExpandHeight = false;
            ContentSizeFitter scf = storageInner.AddComponent<ContentSizeFitter>();
            scf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            storageListContent = storageInner.transform;

            // New tab roots default to active; without this, both panels stack and Storage draws on top.
            RefreshFarmTabVisibility();
        }

        private static void StretchRectFull(RectTransform rt)
        {
            if (rt == null)
            {
                return;
            }

            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetupSimpleButtonBackground(Button button, Color color)
        {
            if (button == null)
            {
                return;
            }

            Image img = button.gameObject.GetComponent<Image>();
            if (img == null)
            {
                img = button.gameObject.AddComponent<Image>();
            }

            img.color = color;
        }

        private static void AttachChildText(Transform parent, Font font, string msg, int size)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = msg;
            RectTransform rt = go.GetComponent<RectTransform>();
            StretchRectFull(rt);
        }

        private void RefreshFarmTabVisibility()
        {
            bool animals = activeFarmTab == FarmUiTab.Animals;
            bool storage = activeFarmTab == FarmUiTab.Storage;
            if (animalsTabRoot != null)
            {
                animalsTabRoot.SetActive(animals);
            }

            if (storageTabRoot != null)
            {
                storageTabRoot.SetActive(storage);
            }

            if (plantAllButton != null)
            {
                plantAllButton.gameObject.SetActive(false);
            }

            if (waterAllButton != null)
            {
                waterAllButton.gameObject.SetActive(false);
            }

            if (harvestAllButton != null)
            {
                harvestAllButton.gameObject.SetActive(false);
            }

            if (titleText != null)
            {
                titleText.text = storage ? "Warehouse — Storage" : "Warehouse — Animals";
            }

            if (animals)
            {
                RefreshAnimalsListUi();
            }
            else if (storage)
            {
                RefreshStorageListUi();
            }
        }

        private void RefreshStorageListUi()
        {
            if (storageListContent == null)
            {
                return;
            }

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for (int i = storageListContent.childCount - 1; i >= 0; i--)
            {
                Destroy(storageListContent.GetChild(i).gameObject);
            }

            InventorySystem inv = InventorySystem.Instance;
            if (inv == null)
            {
                AddStorageNotice(font, "Inventory unavailable.");
                return;
            }

            InventoryItemSnapshot[] snapshots = inv.CaptureInventoryForSave();
            if (snapshots == null || snapshots.Length == 0)
            {
                AddStorageNotice(font, "Bag is empty.");
                return;
            }

            Array.Sort(snapshots, (a, b) =>
            {
                string an = ItemDatabase.GetItemDisplayName(a?.itemId);
                string bn = ItemDatabase.GetItemDisplayName(b?.itemId);
                return string.Compare(an, bn, StringComparison.OrdinalIgnoreCase);
            });

            for (int i = 0; i < snapshots.Length; i++)
            {
                InventoryItemSnapshot s = snapshots[i];
                if (s == null || string.IsNullOrWhiteSpace(s.itemId) || s.quantity <= 0)
                {
                    continue;
                }

                string label = ItemDatabase.GetItemDisplayName(s.itemId);
                AddStorageLine(font, $"{label} x{s.quantity}");
            }
        }

        private void AddStorageNotice(Font font, string msg)
        {
            AddStorageLine(font, msg, new Color(0.95f, 0.95f, 0.9f, 1f), 13, FontStyle.Italic);
        }

        private void AddStorageLine(Font font, string msg, Color? color = null, int size = 14, FontStyle style = FontStyle.Normal)
        {
            if (storageListContent == null)
            {
                return;
            }

            GameObject go = new GameObject("StorageLine");
            go.transform.SetParent(storageListContent, false);
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color ?? Color.white;
            t.alignment = TextAnchor.MiddleLeft;
            t.text = msg;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = 24f;
            le.flexibleWidth = 1f;
        }

        private void RecoverLivestockPenRegistrations()
        {
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            BuildingSystem bs = BuildingSystem.Instance;
            if (afs == null || bs == null)
            {
                return;
            }

            IReadOnlyList<BuildingSystem.PlacedBuilding> placed = bs.GetPlacedBuildings();
            for (int i = 0; i < placed.Count; i++)
            {
                BuildingSystem.PlacedBuilding pb = placed[i];
                if (pb == null ||
                    !string.Equals(pb.buildingId, AnimalFarmSystem.LivestockPenBuildingId, System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                afs.TryRegisterPen(pb.instanceGuid, pb.buildingId);
            }
        }

        private void RefreshAnimalsListUi()
        {
            if (animalsListContent == null)
            {
                return;
            }

            RecoverLivestockPenRegistrations();

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for (int i = animalsListContent.childCount - 1; i >= 0; i--)
            {
                Destroy(animalsListContent.GetChild(i).gameObject);
            }

            BuildingSystem bs = BuildingSystem.Instance;
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (bs == null || afs == null)
            {
                AddAnimalsNotice(font, animalsListContent, "Animal farm services unavailable.");
                return;
            }

            List<Tuple<string, string>> pens = CollectAf001Placements(bs);
            if (pens.Count == 0)
            {
                AddAnimalsNotice(
                    font,
                    animalsListContent,
                    $"No livestock pens ({AnimalFarmSystem.LivestockPenBuildingId}). Buy a pen from the Building NPC shop, place it from inventory, then return here.");
                return;
            }

            int tick = afs.GetCurrentGameDayIndex();
            int calendarDay = tick + 1;
            AddAnimalsNotice(
                font,
                animalsListContent,
                $"Day {calendarDay} (day tick {tick}; feed animals by interacting directly with them in world/barn).");

            for (int p = 0; p < pens.Count; p++)
            {
                string guid = pens[p].Item1;
                string shortId = guid.Length > 8 ? guid.Substring(0, 8) : guid;

                AnimalPenState penState;
                bool hasState = afs.TryGetPen(guid, out penState) && penState != null && penState.slots != null;
                if (!hasState)
                {
                    afs.TryRegisterPen(guid, pens[p].Item2);
                    afs.TryGetPen(guid, out penState);
                }

                GameObject penGo = new GameObject("Pen_" + shortId, typeof(RectTransform));
                Transform penBlock = penGo.transform;
                penBlock.SetParent(animalsListContent, false);
                VerticalLayoutGroup penV = penGo.AddComponent<VerticalLayoutGroup>();
                penV.spacing = 6f;
                penV.padding = new RectOffset(6, 6, 4, 4);
                penV.childAlignment = TextAnchor.UpperCenter;
                penV.childForceExpandWidth = true;
                penV.childControlHeight = true;
                penV.childControlWidth = true;
                Image penBg = penGo.AddComponent<Image>();
                penBg.color = new Color(0.12f, 0.12f, 0.14f, 0.92f);
                penBg.raycastTarget = false;

                AddAnimalsLineText(font, penBlock, $"Pen {shortId}… ({AnimalFarmSystem.LivestockPenBuildingId})", 15, FontStyle.Bold);
                LayoutElement penLe = penGo.AddComponent<LayoutElement>();
                penLe.flexibleWidth = 1f;
                penLe.minHeight = 72f;

                if (penState == null || penState.slots == null)
                {
                    AddAnimalsLineText(font, penBlock, "Could not initialize pen.", 13, FontStyle.Normal);
                    penLe.minHeight = 96f;
                    continue;
                }

                int slotCount = penState.slots.Count;
                penLe.minHeight = Mathf.Max(72f, 28f + 22f + slotCount * 38f);

                for (int si = 0; si < slotCount; si++)
                {
                    AnimalFarmSlotState slot = penState.slots[si];
                    CreateAnimalSlotRow(font, penBlock, guid, si, slot, afs);
                }
            }

            if (animalsListContent is RectTransform listRt)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(listRt);
            }

            DisableRaycastOnAllTmpUnderFarmPanel();
            BindCloseButton();
        }

        private static List<Tuple<string, string>> CollectAf001Placements(BuildingSystem bs)
        {
            var pens = new List<Tuple<string, string>>();
            IReadOnlyList<BuildingSystem.PlacedBuilding> placed = bs.GetPlacedBuildings();
            for (int i = 0; i < placed.Count; i++)
            {
                BuildingSystem.PlacedBuilding pb = placed[i];
                if (pb != null &&
                    string.Equals(pb.buildingId, AnimalFarmSystem.LivestockPenBuildingId, System.StringComparison.OrdinalIgnoreCase))
                {
                    pens.Add(Tuple.Create(pb.instanceGuid, pb.buildingId));
                }
            }

            return pens;
        }

        private void CreateAnimalSlotRow(
            Font font,
            Transform penBlock,
            string instanceGuid,
            int slotIndex,
            AnimalFarmSlotState slot,
            AnimalFarmSystem afs)
        {
            GameObject row = new GameObject("Slot_" + slotIndex, typeof(RectTransform));
            row.transform.SetParent(penBlock, false);
            LayoutElement rowLe = row.AddComponent<LayoutElement>();
            rowLe.minHeight = 34f;
            rowLe.preferredHeight = 36f;
            rowLe.flexibleWidth = 1f;
            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleLeft;
            h.spacing = 6f;
            h.padding = new RectOffset(4, 4, 2, 2);
            h.childForceExpandHeight = true;
            h.childForceExpandWidth = false;
            h.childControlHeight = true;
            h.childControlWidth = true;

            GameObject textCol = new GameObject("Info", typeof(RectTransform));
            textCol.transform.SetParent(row.transform, false);
            LayoutElement tle = textCol.AddComponent<LayoutElement>();
            tle.flexibleWidth = 1f;
            tle.minWidth = 160f;
            tle.minHeight = 30f;
            Text info = textCol.AddComponent<Text>();
            info.font = font;
            info.fontSize = 12;
            info.color = Color.white;
            info.alignment = TextAnchor.MiddleLeft;
            info.text = FormatAnimalSlotLine(slot);
            info.horizontalOverflow = HorizontalWrapMode.Wrap;
            info.verticalOverflow = VerticalWrapMode.Overflow;

            string g = instanceGuid;
            int idx = slotIndex;
            bool slotEmpty = slot == null ||
                string.IsNullOrWhiteSpace(slot.animalDefId) ||
                slot.phase == AnimalFarmSlotPhase.Empty;

            AddMiniButton(row.transform, font, "Add", () =>
            {
                TryAssignFirstLivestockFromBag(g, idx);
                RefreshAnimalsListUi();
            });
            if (!slotEmpty)
            {
                AddMiniButton(row.transform, font, "Collect", () =>
                {
                    bool ok = afs.TryCollectSlot(g, idx);
                    UIManager.Instance?.ShowPrompt(ok ? "Collected product." : "Nothing to collect.");
                    RefreshAnimalsListUi();
                });
                AddMiniButton(row.transform, font, "Remove", () =>
                {
                    bool ok = afs.TryRemoveAnimalFromSlot(g, idx);
                    UIManager.Instance?.ShowPrompt(ok ? "Animal returned to bag." : "Cannot remove (empty or must collect first).");
                    RefreshAnimalsListUi();
                });
            }
        }

        private void AddMiniButton(Transform parent, Font font, string label, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject("Btn_" + label, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredWidth = 68f;
            le.preferredHeight = 28f;
            Button b = go.AddComponent<Button>();
            SetupSimpleButtonBackground(b, new Color(0.3f, 0.3f, 0.35f, 1f));
            b.onClick.AddListener(onClick);
            GameObject txtGo = new GameObject("T");
            txtGo.transform.SetParent(go.transform, false);
            Text t = txtGo.AddComponent<Text>();
            t.font = font;
            t.fontSize = 11;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = label;
            t.raycastTarget = false;
            RectTransform rt = txtGo.GetComponent<RectTransform>();
            StretchRectFull(rt);
        }

        private void AddAnimalsNotice(Font font, Transform parent, string msg)
        {
            GameObject go = new GameObject("Notice");
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = 13;
            t.color = new Color(0.95f, 0.95f, 0.9f, 1f);
            t.text = msg;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = 36f;
            le.flexibleWidth = 1f;
        }

        private void AddAnimalsLineText(Font font, Transform parent, string msg, int size, FontStyle style)
        {
            GameObject go = new GameObject("Line");
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = Color.white;
            t.text = msg;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = 22f;
            le.flexibleWidth = 1f;
        }

        private string FormatAnimalSlotLine(AnimalFarmSlotState slot)
        {
            if (slot == null || string.IsNullOrWhiteSpace(slot.animalDefId) || slot.phase == AnimalFarmSlotPhase.Empty)
            {
                return $"Slot — empty";
            }

            ItemDatabase.EnsureLoaded();
            if (!ItemDatabase.TryGetAnimalDefinition(slot.animalDefId, out AnimalFarmDefJson def) || def == null)
            {
                return $"Slot — {slot.animalDefId} (unknown def)";
            }

            int need = ItemDatabase.GetAnimalProductionGameDays(def);
            string name = ItemDatabase.GetAnimalDisplayName(def);
            switch (slot.phase)
            {
                case AnimalFarmSlotPhase.IdleNeedsFeed:
                    return $"{name}: needs daily feed (progress 0/{need})";
                case AnimalFarmSlotPhase.Producing:
                    return $"{name}: producing {slot.productionDaysAccumulated}/{need} days fed";
                case AnimalFarmSlotPhase.ReadyToCollect:
                    return $"{name}: ready to collect";
                default:
                    return $"{name}: {slot.phase}";
            }
        }

        /// <summary>Legacy / display-only bag ids that must map to canonical ItemDB + animals[].id.</summary>
        private static readonly (string legacyBagId, string canonicalAnimalItemId)[] LegacyLivestockBagIdMigrations =
        {
            ("Cow", "AN-NEW01"),
            ("Pig", "AN-NEW02"),
            ("Chicken", "AN002"),
            ("Bee", "AN001"),
        };

        private static void NormalizeLegacyLivestockBagIds(InventorySystem inv)
        {
            if (inv == null)
            {
                return;
            }

            ItemDatabase.EnsureLoaded();
            for (int i = 0; i < LegacyLivestockBagIdMigrations.Length; i++)
            {
                string legacy = LegacyLivestockBagIdMigrations[i].legacyBagId;
                string canonical = LegacyLivestockBagIdMigrations[i].canonicalAnimalItemId;
                if (string.IsNullOrWhiteSpace(legacy) || string.IsNullOrWhiteSpace(canonical))
                {
                    continue;
                }

                if (!ItemDatabase.TryGetAnimalDefinition(canonical, out AnimalFarmDefJson defVerify) || defVerify == null)
                {
                    continue;
                }

                int n = inv.GetCount(legacy);
                if (n <= 0 || string.Equals(legacy, canonical, StringComparison.Ordinal))
                {
                    continue;
                }

                for (int k = 0; k < n; k++)
                {
                    if (inv.RemoveItem(legacy, 1))
                    {
                        inv.AddItem(canonical, 1);
                    }
                }
            }
        }

        private void TryAssignFirstLivestockFromBag(string instanceGuid, int slotIndex)
        {
            ItemDatabase.EnsureLoaded();
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs == null || HeroInventorySystem.Instance == null)
            {
                return;
            }

            var candidates = new List<AnimalFarmDefJson>(8);
            void TryAddCandidate(AnimalFarmDefJson d)
            {
                if (d == null || string.IsNullOrWhiteSpace(d.id))
                {
                    return;
                }

                if (FarmPlotHeroBagBridge.CountItem(d.id) <= 0)
                {
                    return;
                }

                for (int c = 0; c < candidates.Count; c++)
                {
                    if (candidates[c] != null && string.Equals(candidates[c].id, d.id, StringComparison.Ordinal))
                    {
                        return;
                    }
                }

                candidates.Add(d);
            }

            IReadOnlyList<AnimalFarmDefJson> defs = ItemDatabase.GetAnimalDefinitions();
            for (int i = 0; i < defs.Count; i++)
            {
                TryAddCandidate(defs[i]);
            }

            List<ItemDbEntry> items = ItemDatabase.GetAllItemEntriesSnapshot();
            for (int i = 0; i < items.Count; i++)
            {
                ItemDbEntry e = items[i];
                if (e == null || string.IsNullOrWhiteSpace(e.id))
                {
                    continue;
                }

                if (!string.Equals(e.category, "animal_livestock", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (FarmPlotHeroBagBridge.CountItem(e.id) <= 0)
                {
                    continue;
                }

                if (ItemDatabase.TryGetAnimalDefinition(e.id, out AnimalFarmDefJson byItem) && byItem != null)
                {
                    TryAddCandidate(byItem);
                }
            }

            for (int i = 0; i < candidates.Count; i++)
            {
                AnimalFarmDefJson d = candidates[i];
                if (AnimalFarmHeroBagBridge.TryAssignAnimalToSlotFromHeroBag(instanceGuid, slotIndex, d.id))
                {
                    UIManager.Instance?.ShowPrompt($"Placed {ItemDatabase.GetAnimalDisplayName(d)} in pen.");
                    return;
                }
            }

            UIManager.Instance?.ShowPrompt("No livestock in bag for this slot (or slot not empty).");
        }

        private static void SetCropPrivateField(CropData crop, string fieldName, object value)
        {
            if (crop == null || string.IsNullOrWhiteSpace(fieldName))
            {
                return;
            }

            FieldInfo field = typeof(CropData).GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            field?.SetValue(crop, value);
        }

        private static void TryPlayPlayerFarmAction(string triggerName)
        {
            PlayerAnimator animator = UnityEngine.Object.FindFirstObjectByType<PlayerAnimator>();
            if (animator == null || string.IsNullOrWhiteSpace(triggerName))
            {
                return;
            }

            animator.PlayFarmAction(triggerName);
        }

        private IEnumerator RunActionOnTilesCoroutine(
            System.Func<FarmTile, bool> tileFilter,
            System.Func<FarmTile, bool> tileAction,
            string actionTrigger,
            System.Action<int> onComplete)
        {
            actionInProgress = true;
            PlayerController controller = UnityEngine.Object.FindFirstObjectByType<PlayerController>();
            Transform player = controller != null ? controller.transform : null;
            bool restoreCanMove = false;
            if (controller != null)
            {
                restoreCanMove = controller.CanMove;
                controller.CanMove = false;
            }

            int totalTargets = 0;
            for (int i = 0; i < farmTiles.Count; i++)
            {
                FarmTile t = farmTiles[i];
                if (t != null && tileFilter != null && tileFilter(t))
                {
                    totalTargets++;
                }
            }

            int completed = 0;
            for (int i = 0; i < farmTiles.Count; i++)
            {
                FarmTile tile = farmTiles[i];
                if (tile == null || tileFilter == null || !tileFilter(tile))
                {
                    continue;
                }

                UIManager.Instance?.ShowPrompt($"{actionTrigger}... {completed + 1}/{Mathf.Max(1, totalTargets)}");
                if (player != null)
                {
                    Vector3 destination = GetBestStandPositionForTile(tile);
                    float moveElapsed = 0f;
                    while (Vector3.Distance(player.position, destination) > arriveDistance)
                    {
                        player.position = Vector3.MoveTowards(
                            player.position,
                            destination,
                            Mathf.Max(0.1f, farmActionMoveSpeed) * Time.deltaTime);
                        moveElapsed += Time.deltaTime;
                        if (moveElapsed >= maxMoveSecondsPerTile)
                        {
                            Debug.LogWarning($"[FarmPanel] Move timeout at tile {tile.name}; continuing action.");
                            player.position = destination;
                            break;
                        }
                        yield return null;
                    }
                }

                TryPlayPlayerFarmAction(actionTrigger);
                bool actionOk = tileAction != null && tileAction(tile);
                if (actionOk)
                {
                    completed++;
                }

                if (actionPauseSeconds > 0f)
                {
                    yield return new WaitForSeconds(actionPauseSeconds);
                }
                else
                {
                    yield return null;
                }
            }

            if (controller != null)
            {
                controller.CanMove = restoreCanMove;
            }

            actionInProgress = false;
            onComplete?.Invoke(completed);
            SetPanelVisible(false);
        }

        private void StartPlantAllWithSelectedSeed(string seedItemId)
        {
            if (actionInProgress)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(seedItemId))
            {
                seedItemId = selectedSeedItemId;
            }

            if (string.IsNullOrWhiteSpace(seedItemId))
            {
                seedItemId = defaultCrop != null ? defaultCrop.CropId : null;
            }

            if (string.IsNullOrWhiteSpace(seedItemId))
            {
                UIManager.Instance?.ShowPrompt("No seed selected.");
                return;
            }

            int availableTiles = 0;
            for (int i = 0; i < farmTiles.Count; i++)
            {
                FarmTile t = farmTiles[i];
                if (t != null && t.Crop == null)
                {
                    availableTiles++;
                }
            }

            if (availableTiles <= 0)
            {
                UIManager.Instance?.ShowPrompt("No farm tiles available");
                return;
            }

            selectedSeedItemId = seedItemId;
            StartCoroutine(RunActionOnTilesCoroutine(
                tile => tile != null && tile.Crop == null,
                TryPlantTileWithSelectedSeed,
                "Plant",
                count =>
                {
                    totalPlanted += count;
                    UIManager.Instance?.ShowPrompt($"Planted {ItemDatabase.GetItemDisplayName(seedItemId)}: {count}");
                }));
        }

        private bool TryShowSeasonalPlantDenial(string cropId, string displayItemId)
        {
            DailyCycleSystem cycle = UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(
                UnityEngine.FindObjectsInactive.Include);
            string display = ItemDatabase.GetItemDisplayName(displayItemId);
            if (SeasonalCropPlantingRules.TryGetDenialMessage(cropId, cycle, display, out string denial))
            {
                UIManager.Instance?.ShowPrompt(denial);
                return true;
            }

            return false;
        }

        private bool TryPlantTileWithSelectedSeed(FarmTile tile)
        {
            farmSystem ??= UnityEngine.Object.FindFirstObjectByType<FarmSystem>();
            if (tile == null || farmSystem == null)
            {
                Debug.LogWarning("[FarmPanel] Plant fail: tile or farmSystem is null.");
                return false;
            }

            string seedItemId = string.IsNullOrWhiteSpace(selectedSeedItemId)
                ? (defaultCrop != null ? defaultCrop.CropId : null)
                : selectedSeedItemId;
            if (string.IsNullOrWhiteSpace(seedItemId))
            {
                Debug.LogWarning("[FarmPanel] Plant fail: seedItemId is empty.");
                return false;
            }

            CropData crop = ResolveCropForSeed(seedItemId);
            if (crop == null || InventorySystem.Instance == null)
            {
                Debug.LogWarning("[FarmPanel] Plant fail: crop or inventory is null.");
                return false;
            }

            if (TryShowSeasonalPlantDenial(crop.CropId, seedItemId))
            {
                return false;
            }

            if (!InventorySystem.Instance.RemoveItem(seedItemId, 1))
            {
                Debug.LogWarning($"[FarmPanel] Plant fail: no seed left ({seedItemId}).");
                return false;
            }

            bool planted = farmSystem.PlantCrop(tile, crop);
            if (!planted)
            {
                InventorySystem.Instance.AddItem(seedItemId, 1);
                Debug.LogWarning("[FarmPanel] Plant fail: FarmSystem rejected plant; seed refunded.");
            }

            return planted;
        }

        private void SetPanelVisible(bool visible)
        {
            if (panelRoot == null)
            {
                panelRoot = gameObject;
            }

            // Important: keep FarmPanel GameObject active so coroutines can run.
            // We only hide visuals and input when needed.
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = panelRoot.GetComponent<CanvasGroup>();
                if (panelCanvasGroup == null)
                {
                    panelCanvasGroup = panelRoot.AddComponent<CanvasGroup>();
                }
            }

            panelCanvasGroup.alpha = visible ? 1f : 0f;
            panelCanvasGroup.interactable = visible;
            panelCanvasGroup.blocksRaycasts = visible;
        }

        private Vector3 GetBestStandPositionForTile(FarmTile tile)
        {
            if (tile == null)
            {
                return Vector3.zero;
            }

            Vector3 basePos = tile.transform.position + tileStandOffset;
            Collider2D col = tile.GetComponent<Collider2D>();
            if (col == null)
            {
                return basePos;
            }

            PlayerController controller = UnityEngine.Object.FindFirstObjectByType<PlayerController>();
            Transform player = controller != null ? controller.transform : null;
            if (player == null)
            {
                return basePos;
            }

            Vector2 closest = col.ClosestPoint(player.position);
            Vector3 closestPos = new Vector3(closest.x, closest.y, tile.transform.position.z);
            Vector3 away = (closestPos - tile.transform.position).normalized;
            if (away.sqrMagnitude < 0.0001f)
            {
                away = Vector3.down;
            }

            return closestPos + away * 0.25f;
        }
    }
}
