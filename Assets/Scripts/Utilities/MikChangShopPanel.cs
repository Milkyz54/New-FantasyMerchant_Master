using FantasyMerchant.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Utilities
{
    public sealed class MikChangShopPanel : MonoBehaviour
    {
        // Two buttons of 120 side by side with room to the edge; they used to lie half over each other and stick out of the window.
        private const float BuyX = 78f, SellX = 208f;

        private static MikChangShopPanel instance;

        public static bool IsShopOpen { get; private set; }

        private MikChangShop shop;
        private GameObject panelRoot;
        private TextMeshProUGUI goldText;
        private readonly Button[] buyButtons = new Button[4];
        private readonly Button[] sellButtons = new Button[4];
        private readonly Image[] rowIcons = new Image[4];
        private readonly TextMeshProUGUI[] rowNameLabels = new TextMeshProUGUI[4];

        public static MikChangShopPanel EnsureInstance()
        {
            if (instance != null)
            {
                instance.EnsureSellButtonsExist();
                return instance;
            }

            GameObject host = new GameObject(nameof(MikChangShopPanel));
            instance = host.AddComponent<MikChangShopPanel>();
            instance.BuildUi();
            return instance;
        }

        public void Open(MikChangShop mikChangShop)
        {
            shop = mikChangShop;
            EnsureInstance();
            EnsureSellButtonsExist();
            if (shop?.Data != null)
            {
                UtilityBlueprintInventorySyncBridge.SyncMissingTokens(shop.Data);
            }

            panelRoot.SetActive(true);
            IsShopOpen = true;
            MikChangShopRowPopupBridge.BindShopToRows(shop);
            Refresh();
        }

        public void Close()
        {
            UtilityPopupManager.CloseAllShopPopups();
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }

            IsShopOpen = false;
        }

        public void RefreshFromInfoPanel()
        {
            Refresh();
        }

        private void BuildUi()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 18;
            gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            gameObject.AddComponent<GraphicRaycaster>();

            panelRoot = new GameObject("MikChangShopRoot");
            panelRoot.transform.SetParent(transform, false);
            RectTransform rt = panelRoot.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(620f, 420f);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            Image bg = panelRoot.AddComponent<Image>();
            bg.color = new Color(0.07f, 0.09f, 0.14f, 0.97f);

            CreateLabel(panelRoot.transform, "Title", "Mik Chang Utility Supply", new Vector2(0f, 160f), 22);
            goldText = CreateLabel(panelRoot.transform, "Gold", "Gold: 0G", new Vector2(0f, 130f), 16);

            string[] codes = { "UT001", "UT002", "UT003", "UT004" };
            for (int i = 0; i < codes.Length; i++)
            {
                float y = 70f - i * 58f;
                rowIcons[i] = CreateRowIcon(panelRoot.transform, $"Icon_{codes[i]}", codes[i], new Vector2(-250f, y));
                MikChangShopRowPopupBridge.AttachDetailsTarget(rowIcons[i].gameObject, codes[i]);
                rowNameLabels[i] = CreateLabel(panelRoot.transform, $"Name_{codes[i]}", string.Empty, new Vector2(-108f, y), 15);
                if (rowNameLabels[i] != null)
                {
                    rowNameLabels[i].rectTransform.sizeDelta = new Vector2(220f, 36f);
                    rowNameLabels[i].raycastTarget = true;
                    MikChangShopRowPopupBridge.AttachDetailsTarget(rowNameLabels[i].gameObject, codes[i]);
                }

                buyButtons[i] = CreateButton(panelRoot.transform, $"Buy_{codes[i]}", "Buy", new Vector2(BuyX, y));
                sellButtons[i] = CreateButton(panelRoot.transform, $"Sell_{codes[i]}", "Sell", new Vector2(SellX, y));
                int captured = i;
                buyButtons[i].onClick.AddListener(() => OnBuyClicked(codes[captured]));
                sellButtons[i].onClick.AddListener(() => OnSellClicked(codes[captured]));
            }

            Button close = CreateButton(panelRoot.transform, "Close", "Close", new Vector2(0f, -170f));
            close.onClick.AddListener(Close);
            panelRoot.SetActive(false);
        }

        private void Refresh()
        {
            if (shop == null)
            {
                return;
            }

            int gold = MikChangShopLedgerBridge.ResolveLedger()?.Gold ?? 0;
            if (goldText != null)
            {
                goldText.text = $"Gold: {gold}G";
            }

            UtilityBlueprintEntry[] entries = shop.Data.entries;
            for (int i = 0; i < buyButtons.Length && i < entries.Length; i++)
            {
                UtilityBlueprintEntry entry = entries[i];
                Button button = buyButtons[i];
                Button sellButton = sellButtons[i];
                if (entry == null || button == null)
                {
                    continue;
                }

                if (rowNameLabels[i] != null)
                {
                    rowNameLabels[i].text = entry.displayName;
                }

                if (rowIcons[i] != null)
                {
                    rowIcons[i].sprite = UtilityBlueprintShopUiSprites.GetIcon(entry.buildingCode);
                }

                int bagCount = UtilityBlueprintHeroBagCountBridge.CountInActiveHero(entry.buildingCode);
                RefreshSellButton(sellButton, entry, bagCount);

                bool owned = UtilityBlueprintRegistry.IsUnlocked(entry.buildingCode);
                UtilityBlueprintButtonState state = UtilityBlueprintShopRules.ResolveButtonState(entry, gold, owned);
                TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
                switch (state)
                {
                    case UtilityBlueprintButtonState.Owned:
                        label.text = bagCount > 0 ? "Owned (in bag)" : "Owned";
                        button.interactable = false;
                        break;
                    case UtilityBlueprintButtonState.Locked:
                        label.text = "Locked";
                        button.interactable = false;
                        break;
                    case UtilityBlueprintButtonState.CannotAfford:
                        label.text = "Cannot afford";
                        button.interactable = false;
                        if (label != null)
                        {
                            label.color = Color.red;
                        }

                        break;
                    default:
                        label.text = $"Buy {entry.blueprintPriceGold}G";
                        button.interactable = true;
                        if (label != null)
                        {
                            label.color = Color.white;
                        }

                        break;
                }
            }
        }

        private static void RefreshSellButton(Button sellButton, UtilityBlueprintEntry entry, int bagCount)
        {
            if (sellButton == null || entry == null)
            {
                return;
            }

            TextMeshProUGUI label = sellButton.GetComponentInChildren<TextMeshProUGUI>();
            int sellPrice = Mathf.Max(1, entry.blueprintPriceGold / 2);
            if (bagCount > 0)
            {
                sellButton.interactable = true;
                if (label != null)
                {
                    label.text = $"Sell {sellPrice}G";
                    label.color = Color.white;
                }
            }
            else
            {
                sellButton.interactable = false;
                if (label != null)
                {
                    label.text = "Sell";
                    label.color = new Color(0.65f, 0.65f, 0.65f, 1f);
                }
            }
        }

        private void OnBuyClicked(string buildingCode)
        {
            if (shop == null)
            {
                return;
            }

            shop.TryPurchaseBlueprint(buildingCode, out _);
            Refresh();
        }

        private void OnSellClicked(string buildingCode)
        {
            if (MikChangShopBlueprintSellBridge.TrySellBlueprintFromBag(buildingCode, out _))
            {
                Refresh();
            }
        }

        private void EnsureSellButtonsExist()
        {
            if (panelRoot == null || sellButtons[0] != null)
            {
                return;
            }

            string[] codes = { "UT001", "UT002", "UT003", "UT004" };
            for (int i = 0; i < codes.Length; i++)
            {
                float y = 70f - i * 58f;
                sellButtons[i] = CreateButton(panelRoot.transform, $"Sell_{codes[i]}", "Sell", new Vector2(SellX, y));
                int captured = i;
                sellButtons[i].onClick.AddListener(() => OnSellClicked(codes[captured]));
            }
        }

        private static TextMeshProUGUI CreateLabel(Transform parent, string name, string text, Vector2 pos, int size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(480f, 28f);
            rt.anchoredPosition = pos;
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = size;
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.color = Color.white;
            tmp.text = text;
            return tmp;
        }

        private static Image CreateRowIcon(Transform parent, string name, string buildingCode, Vector2 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(40f, 40f);
            rt.anchoredPosition = pos;
            Image img = go.AddComponent<Image>();
            img.sprite = UtilityBlueprintShopUiSprites.GetIcon(buildingCode);
            img.preserveAspect = true;
            return img;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(120f, 32f);
            rt.anchoredPosition = pos;
            go.AddComponent<Image>().color = new Color(0.2f, 0.35f, 0.55f, 1f);
            Button button = go.AddComponent<Button>();
            TextMeshProUGUI tmp = CreateLabel(go.transform, "Label", label, Vector2.zero, 14);
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.rectTransform.sizeDelta = new Vector2(110f, 28f);
            return button;
        }
    }
}
