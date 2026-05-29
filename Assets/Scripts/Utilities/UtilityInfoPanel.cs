using FantasyMerchant.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Utilities
{
    public sealed class UtilityInfoPanel : MonoBehaviour
    {
        private static UtilityInfoPanel instance;

        public static bool IsPanelOpen =>
            instance != null && instance.root != null && instance.root.activeSelf;

        private GameObject root;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI bodyText;
        private Button buyButton;
        private Button closeButton;
        private string activeBuildingCode = string.Empty;
        private MikChangShop activeShop;

        public static UtilityInfoPanel EnsureInstance()
        {
            if (instance != null)
            {
                return instance;
            }

            GameObject host = new GameObject(nameof(UtilityInfoPanel));
            instance = host.AddComponent<UtilityInfoPanel>();
            instance.BuildUi();
            return instance;
        }

        public void Open(string buildingCode, MikChangShop shop)
        {
            if (string.IsNullOrWhiteSpace(buildingCode))
            {
                return;
            }

            UtilityPopupManager.NotifyInfoPanelOpening();
            activeBuildingCode = buildingCode.Trim();
            activeShop = shop;
            EnsureInstance();
            Refresh();
            if (root != null)
            {
                root.SetActive(true);
            }
        }

        public void CloseImmediate()
        {
            if (root != null)
            {
                root.SetActive(false);
            }

            activeBuildingCode = string.Empty;
            activeShop = null;
            UtilityPopupManager.NotifyInfoPanelClosed();
        }

        private void Update()
        {
            if (root == null || !root.activeSelf)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseImmediate();
            }
        }

        private void Refresh()
        {
            if (titleText != null)
            {
                titleText.text = UtilityBlueprintInfoCatalog.GetDisplayTitle(activeBuildingCode);
            }

            if (bodyText != null)
            {
                bodyText.text = UtilityBlueprintInfoCatalog.BuildInfoPanelBody(activeBuildingCode);
            }

            if (buyButton == null)
            {
                return;
            }

            UtilityBlueprintEntry entry = activeShop?.Data?.Find(activeBuildingCode);
            int gold = MikChangShopLedgerBridge.ResolveLedger()?.Gold ?? 0;
            bool owned = UtilityBlueprintRegistry.IsUnlocked(activeBuildingCode);
            UtilityBlueprintButtonState state = entry != null
                ? UtilityBlueprintShopRules.ResolveButtonState(entry, gold, owned)
                : UtilityBlueprintButtonState.Locked;

            TextMeshProUGUI label = buyButton.GetComponentInChildren<TextMeshProUGUI>();
            switch (state)
            {
                case UtilityBlueprintButtonState.Owned:
                    buyButton.interactable = false;
                    if (label != null)
                    {
                        label.text = "Blueprint owned";
                    }

                    break;
                case UtilityBlueprintButtonState.Locked:
                    buyButton.interactable = false;
                    if (label != null)
                    {
                        label.text = "Locked";
                    }

                    break;
                case UtilityBlueprintButtonState.CannotAfford:
                    buyButton.interactable = false;
                    if (label != null)
                    {
                        label.text = "Cannot afford";
                        label.color = Color.red;
                    }

                    break;
                default:
                    buyButton.interactable = true;
                    if (label != null)
                    {
                        int price = UtilityBlueprintInfoCatalog.GetBlueprintPriceGold(activeBuildingCode);
                        label.text = $"Buy Blueprint {price}G";
                        label.color = Color.white;
                    }

                    break;
            }
        }

        private void OnBuyClicked()
        {
            if (activeShop == null || string.IsNullOrWhiteSpace(activeBuildingCode))
            {
                return;
            }

            activeShop.TryPurchaseBlueprint(activeBuildingCode, out _);
            MikChangShopPanel.EnsureInstance().RefreshFromInfoPanel();
            Refresh();
        }

        private void BuildUi()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 14;
            gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            gameObject.AddComponent<GraphicRaycaster>();

            root = new GameObject("InfoPanelRoot");
            root.transform.SetParent(transform, false);
            RectTransform panelRt = root.AddComponent<RectTransform>();
            panelRt.sizeDelta = new Vector2(460f, 520f);
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0.5f);
            Image bg = root.AddComponent<Image>();
            bg.color = new Color(0.06f, 0.08f, 0.13f, 0.98f);

            titleText = CreateLabel(root.transform, "Title", new Vector2(0f, 210f), 420f, 36f, 20);
            titleText.fontStyle = FontStyles.Bold;
            bodyText = CreateLabel(root.transform, "Body", new Vector2(0f, -20f), 420f, 340f, 14);
            buyButton = CreateButton(root.transform, "Buy", "Buy Blueprint", new Vector2(-90f, -220f));
            closeButton = CreateButton(root.transform, "Close", "Close", new Vector2(100f, -220f));
            buyButton.onClick.AddListener(OnBuyClicked);
            closeButton.onClick.AddListener(CloseImmediate);
            root.SetActive(false);
        }

        private static TextMeshProUGUI CreateLabel(
            Transform parent,
            string name,
            Vector2 pos,
            float width,
            float height,
            int fontSize)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = pos;
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.TopLeft;
            tmp.color = Color.white;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            return tmp;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(150f, 36f);
            rt.anchoredPosition = pos;
            go.AddComponent<Image>().color = new Color(0.2f, 0.35f, 0.55f, 1f);
            Button button = go.AddComponent<Button>();
            TextMeshProUGUI tmp = CreateLabel(go.transform, "Label", Vector2.zero, 140f, 30f, 14);
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.text = label;
            return button;
        }
    }
}
