using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.Utilities;
using TMPro;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.City
{
    public sealed class CommercialPadPlacedBuildingPanel : MonoBehaviour
    {
        private static CommercialPadPlacedBuildingPanel instance;

        public static bool IsPanelOpen =>
            instance != null && instance.panelRoot != null && instance.panelRoot.activeSelf;

        private GameObject panelRoot;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI bodyText;
        private Button upgradeButton;
        private Button storeButton;
        private Button demolishButton;
        private bool wasDamaged;
        private Button closeButton;
        private Button serviceButton;
        private string served;
        private float servedUntil, nextLook;
        private const float ServedSeconds = 1.6f, LookSeconds = 0.2f;
        private CommercialPadPlacedBuildingPick boundPick;

        public static CommercialPadPlacedBuildingPanel EnsureInstance()
        {
            if (instance != null)
            {
                instance.EnsureStoreButtonExists();
                return instance;
            }

            GameObject host = new GameObject(nameof(CommercialPadPlacedBuildingPanel));
            instance = host.AddComponent<CommercialPadPlacedBuildingPanel>();
            instance.BuildUi();
            return instance;
        }

        public void Open(CommercialPadPlacedBuildingPick pick)
        {
            servedUntil = 0f;
            PlacedBuildingDemolishPanel.Cancel();
            boundPick = pick;
            if (boundPick != null
                && string.IsNullOrWhiteSpace(boundPick.InstanceGuid)
                && boundPick.MarkerRoot != null
                && CommercialPadPlacedBuildingPickRules.TryParseMarkerName(
                    boundPick.MarkerRoot.name,
                    out _,
                    out string guidSuffix)
                && CommercialPadPlacedBuildingResolveBridge.TryResolveInstanceGuid(guidSuffix, out string resolved))
            {
                boundPick = CommercialPadPlacedBuildingPick.Commercial(
                    pick.BuildingId,
                    resolved,
                    pick.MarkerRoot);
            }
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

            boundPick = null;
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
                return;
            }

            // The hero gets tired and rested, and gold comes and goes, while the window is open.
            if (Time.unscaledTime >= nextLook)
            {
                if (boundPick != null && BuildingSystem.Instance &&
                    BuildingSystem.Instance.IsPlacedDamaged(boundPick.InstanceGuid) != wasDamaged) Refresh();
                else RefreshService();
            }
        }

        private void BuildUi()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 19;
            gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            gameObject.AddComponent<GraphicRaycaster>();

            panelRoot = new GameObject("CommercialPadPanelRoot");
            panelRoot.transform.SetParent(transform, false);
            RectTransform panelRt = panelRoot.AddComponent<RectTransform>();
            panelRt.sizeDelta = new Vector2(
                CommercialPadPlacedBuildingPanelLayoutBridge.PanelWidth,
                CommercialPadPlacedBuildingPanelLayoutBridge.PanelHeight);
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRoot.AddComponent<Image>().color = new Color(0.08f, 0.1f, 0.14f, 0.96f);

            titleText = CreateLabel(
                panelRoot.transform,
                "Title",
                new Vector2(0f, CommercialPadPlacedBuildingPanelLayoutBridge.TitleAnchoredY),
                400f,
                CommercialPadPlacedBuildingPanelLayoutBridge.TitleHeight,
                20,
                FontStyles.Bold);
            titleText.alignment = TextAlignmentOptions.Center;
            bodyText = CreateLabel(
                panelRoot.transform,
                "Body",
                new Vector2(0f, CommercialPadPlacedBuildingPanelLayoutBridge.BodyAnchoredY),
                400f,
                CommercialPadPlacedBuildingPanelLayoutBridge.BodyHeight,
                14,
                FontStyles.Normal);
            bodyText.enableWordWrapping = true;
            bodyText.fontSizeMin = 12f;
            bodyText.fontSizeMax = 14f;
            bodyText.enableAutoSizing = true;
            bodyText.overflowMode = TextOverflowModes.Overflow;

            GameObject footer = new GameObject("Footer");
            footer.transform.SetParent(panelRoot.transform, false);
            RectTransform footerRt = footer.AddComponent<RectTransform>();
            footerRt.sizeDelta = new Vector2(400f, CommercialPadPlacedBuildingPanelLayoutBridge.FooterHeight);
            footerRt.anchoredPosition = new Vector2(0f, CommercialPadPlacedBuildingPanelLayoutBridge.FooterAnchoredY);
            footer.AddComponent<Image>().color = new Color(0.05f, 0.07f, 0.1f, 0.95f);

            upgradeButton = CreateButton(footer.transform, "UpgradeButton", "Upgrade", new Vector2(-130f, 0f));
            storeButton = CreateButton(footer.transform, "StoreButton", "Store in bag", new Vector2(0f, 0f));
            closeButton = CreateButton(footer.transform, "CloseButton", "Close", new Vector2(130f, 0f));
            upgradeButton.onClick.AddListener(OnUpgradeClicked);
            storeButton.onClick.AddListener(OnStoreClicked);
            closeButton.onClick.AddListener(Close);
            demolishButton = PlacedBuildingDemolishPanel.Add(panelRoot, 216, OnDemolish);

            serviceButton = CreateButton(panelRoot.transform, "ServiceButton", string.Empty, new Vector2(0f, CommercialPadPlacedBuildingPanelLayoutBridge.ServiceAnchoredY));
            serviceButton.GetComponent<Image>().color = new Color(0.24f, 0.55f, 0.3f, 1f);
            ((RectTransform)serviceButton.transform).sizeDelta = new Vector2(378f, CommercialPadPlacedBuildingPanelLayoutBridge.ServiceHeight);
            serviceButton.GetComponentInChildren<TextMeshProUGUI>().rectTransform.sizeDelta = new Vector2(362f, 30f);
            serviceButton.onClick.AddListener(OnServiceClicked);
            serviceButton.gameObject.SetActive(false);
            panelRoot.SetActive(false);
        }

        /// <summary>What a Tavern, a Hotel or a bath has for the hero: its price, why not now, and for a moment what it did.</summary>
        private void RefreshService()
        {
            nextLook = Time.unscaledTime + LookSeconds;
            if (serviceButton == null)
            {
                return;
            }

            BuildingServices.Service service = null;
            bool has = boundPick != null && BuildingServices.TryGet(boundPick.BuildingId, out service);
            serviceButton.gameObject.SetActive(has);
            if (!has)
            {
                return;
            }

            bool just = Time.unscaledTime < servedUntil;
            bool ruins = BuildingSystem.Instance != null && BuildingSystem.Instance.IsPlacedDamaged(boundPick.InstanceGuid);
            string why = just ? null : BuildingServices.Refusal(service, PlayerStats.Instance, LedgerSystem.Instance != null ? LedgerSystem.Instance.Gold : 0, ruins);
            serviceButton.interactable = !just && why == null;
            serviceButton.GetComponentInChildren<TextMeshProUGUI>().text = just ? served : why == null ? $"{service.Button} ({service.Cost}G)" : $"{service.Button}: {why}";
        }

        private void OnServiceClicked()
        {
            if (boundPick != null && BuildingServices.TryUse(boundPick.BuildingId, out string told))
            {
                served = told;
                servedUntil = Time.unscaledTime + ServedSeconds;
            }

            Refresh();
        }

        // Show the current tier, even when the player bought a higher tier directly.
        private static string TierLabel(string id)
        {
            var rows = BuildingDataCatalog.Upgrades?.rows;
            if (rows == null) return string.Empty;
            int level = 1;
            while (level <= rows.Length + 1)
            {
                var previous = System.Array.Find(rows, r => r != null && r.toId == id);
                if (previous == null)
                    return level > 1 || System.Array.Exists(rows, r => r != null && r.fromId == id)
                        ? $" · Lv {level}" : string.Empty;
                id = previous.fromId;
                level++;
            }
            return string.Empty;
        }

        private void Refresh()
        {
            if (boundPick == null)
            {
                return;
            }

            bool damaged = BuildingSystem.Instance && BuildingSystem.Instance.IsPlacedDamaged(boundPick.InstanceGuid);
            bool timed = PlacedBuildingDemolishBridge.Timed(boundPick.BuildingId);
            storeButton.gameObject.SetActive(!timed || damaged);
            storeButton.interactable = !damaged && !timed;
            wasDamaged = damaged;
            storeButton.GetComponentInChildren<TextMeshProUGUI>().text = damaged ? "repair it first" : "Store in bag";
            demolishButton.interactable = !damaged && !string.IsNullOrEmpty(boundPick.InstanceGuid);
            string buildingName = BuildingDataCatalog.GetBuildingDisplayName(boundPick.BuildingId);
            if (titleText != null)
            {
                titleText.text = buildingName + TierLabel(boundPick.BuildingId);
            }

            if (bodyText != null)
            {
                string body = CommercialPadPlacedBuildingPanelBodyBridge.Format(
                    boundPick.BuildingId,
                    boundPick.InstanceGuid);
                bodyText.text = body.StartsWith(buildingName, System.StringComparison.Ordinal)
                    ? body.Substring(buildingName.Length).TrimStart()              // the title above says the name already
                    : body;
            }

            EnsureExpandedLayout();
            RefreshService();

            if (upgradeButton != null && boundPick != null)
            {
                CommercialUpgradeButtonState state = CommercialPadPlacedBuildingUpgradeButtonBridge.Resolve(
                    boundPick.BuildingId,
                    boundPick.InstanceGuid);
                upgradeButton.interactable = state.Interactable;
                TextMeshProUGUI label = upgradeButton.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    label.text = state.Label;
                }
            }
        }

        private void OnUpgradeClicked()
        {
            if (boundPick == null)
            {
                return;
            }

            if (CommercialPadPlacedBuildingUpgradeButtonBridge.TryExecuteUpgrade(boundPick.InstanceGuid))
            {
                FollowUpgrade();
            }

            Refresh();
        }

        // The next bigger building stands in the place of this one, with a marker of its own: from now on the window is about that one.
        private void FollowUpgrade()
        {
            foreach (CommercialPadPlacedBuildingMarkerTag marker in FindObjectsByType<CommercialPadPlacedBuildingMarkerTag>(FindObjectsSortMode.None))
            {
                if (marker.InstanceGuid != boundPick.InstanceGuid || marker.BuildingId == boundPick.BuildingId)
                {
                    continue;
                }

                boundPick = CommercialPadPlacedBuildingPick.Commercial(marker.BuildingId, marker.InstanceGuid, marker.gameObject);
                KeepNear(marker.transform);
                return;
            }
        }

        private void OnDemolish()
        {
            if (boundPick != null)
                PlacedBuildingDemolishPanel.Ask(panelRoot, BuildingDataCatalog.GetBuildingDisplayName(boundPick.BuildingId),
                    boundPick.BuildingId, boundPick.InstanceGuid, boundPick.MarkerRoot, Close, Refresh);
        }

        private void OnStoreClicked()
        {
            if (boundPick == null)
            {
                return;
            }

            string title = BuildingDataCatalog.GetBuildingDisplayName(boundPick.BuildingId);
            PlacedBuildingStoreConfirmPanel.Show(title, () =>
            {
                if (CommercialPadBuildingSystemStoreToBagBridge.TryStoreToBag(
                        boundPick.BuildingId,
                        boundPick.InstanceGuid,
                        boundPick.MarkerRoot))
                {
                    Close();
                }
            });
        }

        private void EnsureExpandedLayout()
        {
            if (panelRoot == null || bodyText == null)
            {
                return;
            }

            Transform footer = panelRoot.transform.Find("Footer");
            CommercialPadPlacedBuildingPanelLayoutBridge.ApplyExpandedLayout(
                panelRoot.GetComponent<RectTransform>(),
                bodyText.rectTransform,
                footer != null ? footer.GetComponent<RectTransform>() : null,
                boundPick != null && BuildingServices.TryGet(boundPick.BuildingId, out _));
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

            storeButton = CreateButton(footer.transform, "StoreButton", "Store in bag", new Vector2(0f, 0f));
            storeButton.onClick.AddListener(OnStoreClicked);
        }

        private static TextMeshProUGUI CreateLabel(
            Transform parent,
            string name,
            Vector2 pos,
            float width,
            float height,
            int fontSize,
            FontStyles style)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = pos;
            TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.fontStyle = style;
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
            go.AddComponent<Image>().color = new Color(0.2f, 0.35f, 0.55f, 1f);
            Button button = go.AddComponent<Button>();
            TextMeshProUGUI text = CreateLabel(go.transform, "Label", Vector2.zero, 110f, 30f, 13, FontStyles.Normal);
            text.alignment = TextAlignmentOptions.Center;
            text.text = label;
            return button;
        }
    }
}
