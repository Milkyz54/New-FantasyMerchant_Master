using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Utilities
{
    public sealed class UtilityServicePanel : MonoBehaviour
    {
        private static UtilityServicePanel instance;

        public static bool IsPanelOpen =>
            instance != null && instance.panelRoot != null && instance.panelRoot.activeSelf;

        private GameObject panelRoot;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI bodyText;
        private Button upgradeButton;
        private Button storeButton;
        private Button demolishButton;
        private Button closeButton;
        private UtilityService boundService;
        private string boundBuildingCode = string.Empty;
        private GameObject boundMarkerRoot;

        public static UtilityServicePanel EnsureInstance()
        {
            if (instance != null)
            {
                instance.EnsureStoreButtonExists();
                return instance;
            }

            GameObject host = new GameObject(nameof(UtilityServicePanel));
            instance = host.AddComponent<UtilityServicePanel>();
            instance.BuildUi();
            return instance;
        }

        public void Open(UtilityService service)
        {
            boundBuildingCode = service != null ? service.BuildingCode : string.Empty;
            OpenPlacedBuilding(service, boundBuildingCode);
        }

        public void OpenPlacedBuilding(UtilityService service, string buildingCode, GameObject markerRoot = null)
        {
            PlacedBuildingDemolishPanel.Cancel();
            boundService = service;
            boundBuildingCode = buildingCode ?? string.Empty;
            boundMarkerRoot = markerRoot;
            EnsureInstance();
            EnsureStoreButtonExists();
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }

            UtilityPopupManager.NotifyUpgradePanelOpening();
            Refresh();
        }

        /// <summary>The panel closes when the hero walks away from the building, with its question whether to store it.</summary>
        public static void KeepNear(Component building)
        {
            WindowReach.Keep(building, () => IsPanelOpen, LeaveBuilding);
        }

        private static void LeaveBuilding()
        {
            PlacedBuildingStoreConfirmPanel.Hide();
            instance.Close();
        }

        public void Close()
        {
            PlacedBuildingDemolishPanel.Cancel();
            PlacedBuildingStoreConfirmPanel.Hide();
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }

            boundService = null;
            boundBuildingCode = string.Empty;
            boundMarkerRoot = null;
            UtilityPopupManager.NotifyUpgradePanelClosed();
        }

        private void Update()
        {
            if (panelRoot == null || !panelRoot.activeSelf)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (PlacedBuildingDemolishPanel.Cancel()) return;
                Close();
            }
        }

        private void BuildUi()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 20;
            gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            gameObject.AddComponent<GraphicRaycaster>();

            panelRoot = new GameObject("UtilityPanelRoot");
            panelRoot.transform.SetParent(transform, false);
            RectTransform panelRt = panelRoot.AddComponent<RectTransform>();
            panelRt.sizeDelta = new Vector2(440f, 360f);
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0.5f);
            Image bg = panelRoot.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.1f, 0.14f, 0.96f);

            titleText = CreateLabel(panelRoot.transform, "Title", new Vector2(0f, 144f), 400f, 36f);
            titleText.fontSize = 20f;
            titleText.fontStyle = FontStyles.Bold;
            titleText.alignment = TextAlignmentOptions.Center;

            bodyText = CreateLabel(panelRoot.transform, "Body", new Vector2(0f, 6f), 400f, 224f);
            bodyText.fontSize = 15f;
            bodyText.lineSpacing = -2f;

            GameObject footer = new GameObject("Footer");
            footer.transform.SetParent(panelRoot.transform, false);
            RectTransform footerRt = footer.AddComponent<RectTransform>();
            footerRt.sizeDelta = new Vector2(400f, 52f);
            footerRt.anchoredPosition = new Vector2(0f, -138f);
            footer.AddComponent<Image>().color = new Color(0.05f, 0.07f, 0.1f, 0.95f);

            storeButton = CreateButton(footer.transform, "StoreButton", "Store in bag", new Vector2(-130f, 0f));
            upgradeButton = CreateButton(footer.transform, "UpgradeButton", "Upgrade", new Vector2(0f, 0f));
            closeButton = CreateButton(footer.transform, "CloseButton", "Close", new Vector2(130f, 0f));
            storeButton.onClick.AddListener(OnStoreClicked);
            upgradeButton.onClick.AddListener(OnUpgradeClicked);
            closeButton.onClick.AddListener(Close);
            demolishButton = PlacedBuildingDemolishPanel.Add(panelRoot, 144, OnDemolish);
            panelRoot.SetActive(false);
        }

        private void Refresh()
        {
            demolishButton.interactable = boundMarkerRoot && UtilityBlueprintRegistry.IsBuilt(boundBuildingCode);
            if (titleText != null)
            {
                titleText.text = UtilityBlueprintInfoCatalog.GetDisplayTitle(boundBuildingCode);
            }

            if (bodyText != null)
            {
                bodyText.text = UtilityPlacedBuildingPanelBodyBridge.Format(boundService, boundBuildingCode);
            }

            if (upgradeButton != null)
            {
                UtilityUpgradeButtonState state =
                    UtilityPlacedBuildingUpgradeButtonBridge.Resolve(boundService);
                upgradeButton.interactable = state.Interactable;
                TextMeshProUGUI label = upgradeButton.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    label.text = state.Label;
                }
            }
        }

        private void OnDemolish()
        {
            if (boundMarkerRoot)
                PlacedBuildingDemolishPanel.Ask(panelRoot, UtilityBlueprintInfoCatalog.GetDisplayTitle(boundBuildingCode),
                    boundBuildingCode, null, boundMarkerRoot, Close, Refresh);
        }

        private void OnStoreClicked()
        {
            if (string.IsNullOrWhiteSpace(boundBuildingCode))
            {
                return;
            }

            string title = UtilityBlueprintInfoCatalog.GetDisplayTitle(boundBuildingCode);
            PlacedBuildingStoreConfirmPanel.Show(title, () =>
            {
                if (UtilityPlacedBuildingStoreToBagBridge.TryStoreToBag(boundBuildingCode, boundMarkerRoot))
                {
                    Close();
                }
            });
        }

        private void EnsureStoreButtonExists()
        {
            if (storeButton != null || panelRoot == null)
            {
                return;
            }

            Transform footer = panelRoot.transform.Find("Footer");
            if (footer == null)
            {
                return;
            }

            storeButton = CreateButton(footer, "StoreButton", "Store in bag", new Vector2(-130f, 0f));
            storeButton.onClick.AddListener(OnStoreClicked);
        }

        private void OnUpgradeClicked()
        {
            UtilityPlacedBuildingUpgradeButtonBridge.TryExecuteUpgrade(boundService);
            Refresh();
        }

        private static TextMeshProUGUI CreateLabel(Transform parent, string name, Vector2 pos, float width, float height)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = pos;
            TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
            text.fontSize = 16f;
            text.alignment = TextAlignmentOptions.TopLeft;
            text.color = Color.white;
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(118f, 40f);
            rt.anchoredPosition = pos;
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.35f, 0.55f, 1f);
            Button button = go.AddComponent<Button>();
            TextMeshProUGUI text = CreateLabel(go.transform, "Label", Vector2.zero, 130f, 30f);
            text.alignment = TextAlignmentOptions.Center;
            text.text = label;
            return button;
        }
    }
}
