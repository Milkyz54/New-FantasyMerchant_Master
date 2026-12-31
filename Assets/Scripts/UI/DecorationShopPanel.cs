using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Robin's Construction shop UI — browses <see cref="HouseFurnitureData.json"/> categories,
    /// lists items with price, buys with gold into <see cref="HouseDecorationSystem"/> virtual inventory.
    /// Includes <b>Decorate House</b> when the player is inside the procedural interior,
    /// and <b>house expansion</b> (gold tiers) via <see cref="HouseUpgradeService"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DecorationShopPanel : MonoBehaviour
    {
        private const float SideButtons = 212f;                                                   // "Decorate House" and "Tab Inventory" stand left of the words
        private const float PanelWidth = 720f;
        private const float PanelHeight = 700f;

        private Font uiFont;
        private Canvas canvas;
        private Text statusGoldText;
        private Text resultText;
        private Transform categoryStrip;
        private ScrollRect categoryScrollRect;
        private Transform listContent;
        private ScrollRect listScroll;
        private readonly List<Button> categoryButtons = new List<Button>();
        private readonly List<GameObject> listRows = new List<GameObject>();

        private Text houseExpansionTitleText;
        private Text houseExpansionBodyText;
        private Button houseExpansionUpgradeButton;

        private bool panelVisible;
        private bool ownedInventoryViewActive;
        private RobinTabPanelCategoryRules.Category ownedViewCategory =
            RobinTabPanelCategoryRules.Category.FarmOutdoor;
        private Text tabInventoryButtonLabel;
        private string activeCategoryFilter = "flooring";

        public bool IsPanelVisible => panelVisible;

        private void Awake()
        {
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
            }
        }

        private void Update()
        {
            if (!panelVisible)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseShop();
            }
        }

        public void OpenShop()
        {
            EnsureEventSystem();
            if (canvas == null)
            {
                BuildShopUi();
            }

            if (panelVisible)
            {
                RefreshList();
                RefreshGoldLine();
                return;
            }

            ownedInventoryViewActive = false;
            if (tabInventoryButtonLabel != null)
            {
                tabInventoryButtonLabel.text = "Tab Inventory";
            }

            panelVisible = true;
            RobinShopTabInventoryAfterShopBridge.CloseTabPanelIfOpen();
            DecorationShopEventSystemNavigationBridge.SuppressWhileShopOpen();
            FantasyMerchant.Farm.RobinShopTabPanelLayerSyncBridge.SyncTabPanelLayerForRobinShop();
            if (canvas != null)
            {
                canvas.gameObject.SetActive(true);
            }

            activeCategoryFilter = DecorationShopFarmDecorationRules.CategoryKey;

            RebuildCategoryButtons();
            if (categoryScrollRect != null)
            {
                categoryScrollRect.horizontalNormalizedPosition = 0f;
            }

            RefreshList();
            RefreshGoldLine();
            RefreshHouseExpansionUi();
            if (resultText != null)
            {
                resultText.text = DecorationShopOwnedHintRules.ShopFooterHint;
            }
        }

        public void CloseShop()
        {
            if (!panelVisible)
            {
                return;
            }

            panelVisible = false;
            ownedInventoryViewActive = false;
            if (tabInventoryButtonLabel != null)
            {
                tabInventoryButtonLabel.text = "Tab Inventory";
            }
            DecorationShopEventSystemNavigationBridge.RestoreAfterShopClose();
            FantasyMerchant.Farm.RobinShopTabPanelLayerSyncBridge.SyncTabPanelLayerForRobinShop();
            NpcShopWanderPauseBridge.OnShopClosed();
            if (canvas != null)
            {
                canvas.gameObject.SetActive(false);
            }

            // The cards opened from the shop's rows go with it.
            ItemDetailPanelOpenBridge.Close();
            FurnitureDetailPanelOpenBridge.Close();
        }

        public void SetCategoryFilter(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return;
            }

            activeCategoryFilter = category.Trim().ToLowerInvariant();
            RefreshList();
        }

        private void RefreshList()
        {
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            for (int i = 0; i < listRows.Count; i++)
            {
                if (listRows[i] != null)
                {
                    Destroy(listRows[i]);
                }
            }

            listRows.Clear();
            if (listContent == null)
            {
                return;
            }

            if (ownedInventoryViewActive)
            {
                RefreshOwnedInventoryList();
                return;
            }

            if (DecorationShopFarmDecorationRules.IsFarmDecorationCategory(activeCategoryFilter))
            {
                RefreshFarmDecorationList();
                return;
            }

            if (sys == null)
            {
                return;
            }

            List<FurnitureDefinition> defs = sys.GetDefinitionsInCategory(activeCategoryFilter);
            for (int i = 0; i < defs.Count; i++)
            {
                FurnitureDefinition d = defs[i];
                GameObject row = CreateItemRow(listContent, d);
                listRows.Add(row);
            }

            if (listScroll != null)
            {
                listScroll.verticalNormalizedPosition = 1f;
            }

            SyncListContentWidth();
        }

        private void SyncListContentWidth()
        {
            if (listScroll == null || listContent == null)
            {
                return;
            }

            RectTransform contentRt = listContent as RectTransform;
            if (contentRt == null)
            {
                return;
            }

            DecorationShopPanelLayoutBridge.SyncListContentToViewport(listScroll, contentRt);
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRt);
        }

        private void RefreshFarmDecorationList()
        {
            var catalog = new List<ItemDbEntry>();
            DecorationShopFarmDecorationRules.CollectCatalog(catalog);
            for (int i = 0; i < catalog.Count; i++)
            {
                ItemDbEntry entry = catalog[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.id))
                {
                    continue;
                }

                GameObject row = CreateFarmDecorationItemRow(listContent, entry);
                listRows.Add(row);
            }

            if (listScroll != null)
            {
                listScroll.verticalNormalizedPosition = 1f;
            }

            SyncListContentWidth();
        }

        private GameObject CreateFarmDecorationItemRow(Transform parent, ItemDbEntry entry)
        {
            string itemId = entry.id.Trim();
            DecorationShopItemRowLayoutBridge.RowHost host = DecorationShopItemRowLayoutBridge.BuildRow(
                parent, uiFont, "Row_" + itemId);

            Image iconImg = host.IconGo.GetComponent<Image>();
            DecorationShopItemRowLayoutBridge.SetIconSprite(iconImg, itemId);
            DecorationShopItemRowLayoutBridge.BindFarmDecorationDetailTargets(host.IconGo, host.NameGo, itemId);

            host.NameText.text = ItemDatabase.GetItemDisplayName(entry);
            host.OwnedText.text = "Tab: " + DecorationShopFarmDecorationRules.CountOwnedInTab(itemId);
            host.OwnedText.color = new Color(0.75f, 0.8f, 0.95f, 1f);
            host.PriceText.text = entry.npcBuyPrice + "g";

            host.BuyButton.onClick.AddListener(() =>
            {
                if (TryBuyFarmDecoration(itemId))
                {
                    RefreshList();
                    RefreshGoldLine();
                }
            });

            return host.Row;
        }

        private bool TryBuyFarmDecoration(string itemId)
        {
            if (!DecorationShopFarmDecorationPurchaseBridge.TryPurchase(itemId, out string msg))
            {
                ShowResult(msg);
                return false;
            }

            ShowResult(msg);
            Debug.Log("[DecorationShop] FARM_DECO BUY " + itemId);
            return true;
        }

        private GameObject CreateItemRow(Transform parent, FurnitureDefinition d)
        {
            DecorationShopItemRowLayoutBridge.RowHost host = DecorationShopItemRowLayoutBridge.BuildRow(
                parent, uiFont, "Row_" + d.id);

            Image iconImg = host.IconGo.GetComponent<Image>();
            DecorationShopItemRowLayoutBridge.SetIconSprite(iconImg, d.id);
            DecorationShopItemRowLayoutBridge.BindHouseFurnitureDetailTargets(host.IconGo, host.NameGo, d.id);

            host.NameText.text = d.nameEn;
            int owned = HouseDecorationSystem.Instance != null
                ? HouseDecorationSystem.Instance.GetVirtualCount(d.id)
                : 0;
            host.OwnedText.text = "Tab: " + owned;
            host.OwnedText.color = new Color(0.75f, 0.8f, 0.95f, 1f);
            host.PriceText.text = d.price + "g";

            string fid = d.id;
            host.BuyButton.onClick.AddListener(() =>
            {
                bool ok = TryBuy(fid);
                if (ok)
                {
                    RefreshList();
                    RefreshGoldLine();
                }
            });

            return host.Row;
        }

        private void CreateBuyButton(Transform parent, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnGo = new GameObject("Buy");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0.5f);
            rt.sizeDelta = new Vector2(88f, 36f);
            rt.anchoredPosition = new Vector2(-14f, 0f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.2f, 0.45f, 0.28f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            GameObject lg = new GameObject("Label");
            lg.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = lg.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            Text t = lg.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = 13;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = "Buy";
        }

        private Text CreateText(Transform parent, string msg, int size, TextAnchor align,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            Text t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = size;
            t.alignment = align;
            t.color = Color.white;
            t.text = msg ?? string.Empty;
            return t;
        }

        private void RebuildCategoryButtons()
        {
            for (int i = 0; i < categoryButtons.Count; i++)
            {
                if (categoryButtons[i] != null && categoryButtons[i].gameObject != null)
                {
                    Destroy(categoryButtons[i].gameObject);
                }
            }

            categoryButtons.Clear();
            if (categoryStrip == null)
            {
                return;
            }

            if (ownedInventoryViewActive)
            {
                RebuildOwnedInventoryCategoryButtons();
                return;
            }

            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            var cats = new List<string> { DecorationShopFarmDecorationRules.CategoryKey };
            if (sys != null)
            {
                cats.AddRange(sys.GetAllCategoryKeys().FindAll(category => category is not ("farlight" or "pearl" or Sea.SeaMakings.Kind or Pawprint.PawShop.Kind)));
            }
            for (int i = 0; i < cats.Count; i++)
            {
                string cat = cats[i];
                GameObject btnGo = new GameObject("Cat_" + cat);
                btnGo.transform.SetParent(categoryStrip, false);
                RectTransform rt = btnGo.AddComponent<RectTransform>();
                LayoutElement le = btnGo.AddComponent<LayoutElement>();
                string display = FormatCategoryDisplayName(cat);
                le.preferredWidth = Mathf.Clamp(20f + LanguageText.Letters(display) * 7.4f, 76f, 200f);
                le.minHeight = 32f;
                le.preferredHeight = 32f;
                Image img = btnGo.AddComponent<Image>();
                bool active = string.Equals(cat, activeCategoryFilter, System.StringComparison.OrdinalIgnoreCase);
                img.color = active
                    ? new Color(0.28f, 0.46f, 0.72f, 1f)
                    : new Color(0.16f, 0.19f, 0.26f, 1f);
                Button btn = btnGo.AddComponent<Button>();
                btn.targetGraphic = img;
                ColorBlock cb = btn.colors;
                cb.highlightedColor = new Color(0.32f, 0.38f, 0.5f, 1f);
                cb.pressedColor = new Color(0.22f, 0.28f, 0.38f, 1f);
                cb.disabledColor = new Color(0.2f, 0.2f, 0.22f, 0.55f);
                btn.colors = cb;
                string captured = cat;
                btn.onClick.AddListener(() =>
                {
                    activeCategoryFilter = captured;
                    RebuildCategoryButtons();
                    RefreshList();
                });

                GameObject lg = new GameObject("Label");
                lg.transform.SetParent(btnGo.transform, false);
                RectTransform lrt = lg.AddComponent<RectTransform>();
                lrt.anchorMin = Vector2.zero;
                lrt.anchorMax = Vector2.one;
                lrt.offsetMin = new Vector2(8f, 2f);
                lrt.offsetMax = new Vector2(-8f, -2f);
                Text t = lg.AddComponent<Text>();
                t.font = uiFont;
                t.fontSize = 12;
                t.alignment = TextAnchor.MiddleCenter;
                t.color = Color.white;
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
                t.text = display;

                categoryButtons.Add(btn);
            }

            RectTransform contentRt = categoryStrip.GetComponent<RectTransform>();
            if (contentRt != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(contentRt);
            }
        }

        private void RebuildOwnedInventoryCategoryButtons()
        {
            RobinTabPanelCategoryRules.Category[] categories =
            {
                RobinTabPanelCategoryRules.Category.FarmOutdoor,
                RobinTabPanelCategoryRules.Category.HouseInterior
            };

            for (int i = 0; i < categories.Length; i++)
            {
                RobinTabPanelCategoryRules.Category cat = categories[i];
                string key = cat.ToString();
                GameObject btnGo = new GameObject("Cat_" + key);
                btnGo.transform.SetParent(categoryStrip, false);
                RectTransform rt = btnGo.AddComponent<RectTransform>();
                LayoutElement le = btnGo.AddComponent<LayoutElement>();
                string display = RobinTabPanelCategoryRules.GetDisplayName(cat);
                le.preferredWidth = Mathf.Clamp(20f + LanguageText.Letters(display) * 7.4f, 76f, 160f);
                le.minHeight = 32f;
                le.preferredHeight = 32f;
                Image img = btnGo.AddComponent<Image>();
                bool active = cat == ownedViewCategory;
                img.color = active
                    ? new Color(0.28f, 0.46f, 0.72f, 1f)
                    : new Color(0.16f, 0.19f, 0.26f, 1f);
                Button btn = btnGo.AddComponent<Button>();
                btn.targetGraphic = img;
                RobinTabPanelCategoryRules.Category captured = cat;
                btn.onClick.AddListener(() =>
                {
                    ownedViewCategory = captured;
                    RebuildCategoryButtons();
                    RefreshList();
                });

                GameObject lg = new GameObject("Label");
                lg.transform.SetParent(btnGo.transform, false);
                RectTransform lrt = lg.AddComponent<RectTransform>();
                lrt.anchorMin = Vector2.zero;
                lrt.anchorMax = Vector2.one;
                lrt.offsetMin = new Vector2(8f, 2f);
                lrt.offsetMax = new Vector2(-8f, -2f);
                Text t = lg.AddComponent<Text>();
                t.font = uiFont;
                t.fontSize = 12;
                t.alignment = TextAnchor.MiddleCenter;
                t.color = Color.white;
                t.text = display;
                categoryButtons.Add(btn);
            }

            RectTransform contentRt = categoryStrip.GetComponent<RectTransform>();
            if (contentRt != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(contentRt);
            }
        }

        private void RefreshOwnedInventoryList()
        {
            ClearListRows();
            int shown = DecorationShopOwnedInventoryViewBridge.PopulateOwnedRows(
                listContent,
                uiFont,
                ownedViewCategory,
                listRows);
            if (listScroll != null)
            {
                listScroll.verticalNormalizedPosition = 1f;
            }

            SyncListContentWidth();
            string categoryName = RobinTabPanelCategoryRules.GetDisplayName(ownedViewCategory);
            ShowResult(shown > 0
                ? "Owned " + categoryName + " items: " + shown
                : "No owned " + categoryName + " items yet — use Buy tabs.");
        }

        private void ClearListRows()
        {
            for (int i = 0; i < listRows.Count; i++)
            {
                if (listRows[i] != null)
                {
                    Destroy(listRows[i]);
                }
            }

            listRows.Clear();
        }

        /// <summary>
        /// Turns data keys like <c>ceiling_lamp</c> into readable chip labels.
        /// </summary>
        private static string FormatCategoryDisplayName(string categoryKey)
        {
            if (string.IsNullOrWhiteSpace(categoryKey))
            {
                return string.Empty;
            }

            if (DecorationShopFarmDecorationRules.IsFarmDecorationCategory(categoryKey))
            {
                return DecorationShopFarmDecorationRules.CategoryDisplayName;
            }

            string[] parts = categoryKey.Split('_');
            for (int p = 0; p < parts.Length; p++)
            {
                string s = parts[p];
                if (s.Length == 0)
                {
                    continue;
                }

                parts[p] = char.ToUpperInvariant(s[0]) + (s.Length > 1 ? s.Substring(1).ToLowerInvariant() : string.Empty);
            }

            return string.Join(" ", parts);
        }

        private void RefreshGoldLine()
        {
            if (statusGoldText == null)
            {
                return;
            }

            LedgerSystem led = LedgerSystem.Instance;
            int g = led != null ? led.Gold : 0;
            statusGoldText.text = "Your gold: " + FormatGold(g) + " gold";
            RefreshHouseExpansionUi();
        }

        public bool TryBuy(string furnitureId)
        {
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            LedgerSystem ledger = LedgerSystem.Instance;
            if (sys == null || ledger == null)
            {
                ShowResult("Shop systems unavailable.");
                return false;
            }

            if (!sys.TryGetDefinition(furnitureId, out FurnitureDefinition def) || def == null)
            {
                ShowResult("Unknown furniture id.");
                return false;
            }

            if (ledger.Gold < def.price)
            {
                ShowResult("Not enough gold (need " + def.price + "g, have " + ledger.Gold + "g).");
                return false;
            }

            if (!ledger.TryRecordExpense("RobinConstruction_Buy_" + def.id, def.price))
            {
                ShowResult("Could not deduct gold.");
                return false;
            }

            sys.AddToVirtualInventory(def.id, 1);
            ShowResult("Bought " + def.nameEn + " x1 (-" + def.price + "g). Tab inventory.");
            FantasyMerchant.Farm.HouseDecorationPurchaseSuccessToastBridge.ShowPurchased(def.id, def.nameEn);
            FantasyMerchant.Farm.RobinTabPanelRefreshBridge.RefreshIfOpen();
            Debug.Log("[DecorationShop] BUY " + def.id + " for " + def.price + "g.");
            return true;
        }

        private void ShowResult(string msg)
        {
            if (resultText != null)
            {
                resultText.text = msg ?? string.Empty;
            }
            else if (!string.IsNullOrEmpty(msg))
            {
                Debug.Log("[DecorationShop] " + msg);
            }
        }

        private void BuildShopUi()
        {
            GameObject canvasGo = new GameObject("DecorationShopCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 40;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject backdrop = new GameObject("Backdrop");
            backdrop.transform.SetParent(canvasGo.transform, false);
            RectTransform bdRt = backdrop.AddComponent<RectTransform>();
            bdRt.anchorMin = Vector2.zero;
            bdRt.anchorMax = Vector2.one;
            bdRt.offsetMin = Vector2.zero;
            bdRt.offsetMax = Vector2.zero;
            Image bdImg = backdrop.AddComponent<Image>();
            bdImg.color = new Color(0f, 0f, 0f, 0.5f);

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.sizeDelta = new Vector2(PanelWidth, PanelHeight);
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.anchoredPosition = Vector2.zero;
            Image bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.07f, 0.09f, 0.12f, 0.98f);

            CreateLabel(panelGo.transform, "Robin — Construction Shop",
                new Vector2(0f, PanelHeight / 2f - 26f), 20, FontStyle.Bold, Color.white);
            statusGoldText = CreateLabel(panelGo.transform, "Your gold: 0g",
                new Vector2(0f, PanelHeight / 2f - 52f), 14, FontStyle.Normal,
                new Color(1f, 0.85f, 0.45f, 1f));

            CreateCloseButton(panelGo.transform);
            CreateDecorateHouseButton(panelGo.transform);
            CreateOwnedFurnitureButton(panelGo.transform);
            CreateHouseExpansionSection(panelGo.transform);

            GameObject trayGo = new GameObject("CategoryTray");
            trayGo.transform.SetParent(panelGo.transform, false);
            RectTransform trayRt = trayGo.AddComponent<RectTransform>();
            DecorationShopPanelLayoutBridge.ApplyCategoryTrayLayout(trayRt);
            Image trayBg = trayGo.AddComponent<Image>();
            trayBg.color = new Color(0.04f, 0.06f, 0.09f, 0.94f);

            GameObject catScrollGo = new GameObject("CategoryScroll");
            catScrollGo.transform.SetParent(trayGo.transform, false);
            RectTransform catScrollRt = catScrollGo.AddComponent<RectTransform>();
            catScrollRt.anchorMin = Vector2.zero;
            catScrollRt.anchorMax = Vector2.one;
            catScrollRt.offsetMin = new Vector2(8f, 14f);
            catScrollRt.offsetMax = new Vector2(-8f, -6f);
            Image catScrollImg = catScrollGo.AddComponent<Image>();
            catScrollImg.color = new Color(0f, 0f, 0f, 0.12f);
            catScrollImg.raycastTarget = true;
            categoryScrollRect = catScrollGo.AddComponent<ScrollRect>();
            categoryScrollRect.horizontal = true;
            categoryScrollRect.vertical = false;
            categoryScrollRect.movementType = ScrollRect.MovementType.Clamped;
            categoryScrollRect.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
            categoryScrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            GameObject catViewport = new GameObject("Viewport");
            catViewport.transform.SetParent(catScrollGo.transform, false);
            RectTransform catVpRt = catViewport.AddComponent<RectTransform>();
            catVpRt.anchorMin = Vector2.zero;
            catVpRt.anchorMax = Vector2.one;
            catVpRt.offsetMin = Vector2.zero;
            catVpRt.offsetMax = Vector2.zero;
            Image catVpImg = catViewport.AddComponent<Image>();
            catVpImg.color = new Color(0f, 0f, 0f, 0.02f);
            catVpImg.raycastTarget = false;
            catViewport.AddComponent<Mask>().showMaskGraphic = false;
            categoryScrollRect.viewport = catVpRt;

            GameObject catContent = new GameObject("CategoryContent");
            catContent.transform.SetParent(catViewport.transform, false);
            RectTransform catContentRt = catContent.AddComponent<RectTransform>();
            catContentRt.anchorMin = new Vector2(0f, 0.5f);
            catContentRt.anchorMax = new Vector2(0f, 0.5f);
            catContentRt.pivot = new Vector2(0f, 0.5f);
            catContentRt.anchoredPosition = Vector2.zero;
            catContentRt.sizeDelta = new Vector2(0f, 34f);
            HorizontalLayoutGroup catHlg = catContent.AddComponent<HorizontalLayoutGroup>();
            catHlg.spacing = 8f;
            catHlg.padding = new RectOffset(2, 16, 0, 0);
            catHlg.childAlignment = TextAnchor.MiddleLeft;
            catHlg.childControlWidth = true;
            catHlg.childControlHeight = true;
            catHlg.childForceExpandWidth = false;
            catHlg.childForceExpandHeight = false;
            ContentSizeFitter catCsf = catContent.AddComponent<ContentSizeFitter>();
            catCsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            catCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            categoryScrollRect.content = catContentRt;
            categoryStrip = catContent.transform;
            DecorationShopPanelScrollBridge.ConfigureCategoryStrip(categoryScrollRect, trayGo.transform);

            GameObject scrollGo = new GameObject("ItemScroll");
            scrollGo.transform.SetParent(panelGo.transform, false);
            RectTransform scrollRt = scrollGo.AddComponent<RectTransform>();
            DecorationShopPanelLayoutBridge.ApplyItemListLayout(scrollRt);
            Image scrollBg = scrollGo.AddComponent<Image>();
            scrollBg.color = new Color(0f, 0f, 0f, 0.2f);
            listScroll = scrollGo.AddComponent<ScrollRect>();
            listScroll.horizontal = false;
            listScroll.vertical = true;

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollGo.transform, false);
            RectTransform vpRt = viewport.AddComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = Vector2.zero;
            vpRt.offsetMax = Vector2.zero;
            viewport.AddComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            viewport.AddComponent<Mask>().showMaskGraphic = false;
            listScroll.viewport = vpRt;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            RectTransform contentRt = content.AddComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = new Vector2(0f, 400f);
            listScroll.content = contentRt;
            listContent = content.transform;
            DecorationShopPanelScrollBridge.ConfigureItemList(listScroll);
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.spacing = 8f;
            vlg.padding = new RectOffset(4, 4, 8, 10);
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;

            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            resultText = CreateLabel(panelGo.transform, string.Empty,
                new Vector2(0f, -PanelHeight / 2f + 28f), 13, FontStyle.Italic,
                new Color(0.85f, 0.95f, 0.8f, 1f));

            DecorationShopPanelLeftNavLayerBridge.BringNavigationAboveScroll(panelGo.transform);
        }

        private Text CreateLabel(Transform parent, string text, Vector2 anchoredPos, int size, FontStyle style, Color color)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(PanelWidth - 40f, 28f);
            rt.anchoredPosition = anchoredPos;
            Text t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.text = text ?? string.Empty;
            return t;
        }

        private void CreateCloseButton(Transform parent)
        {
            GameObject btnGo = new GameObject("CloseButton");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(36f, 36f);
            rt.anchoredPosition = new Vector2(-8f, -8f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.55f, 0.12f, 0.15f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(CloseShop);

            GameObject xGo = new GameObject("X");
            xGo.transform.SetParent(btnGo.transform, false);
            RectTransform xRt = xGo.AddComponent<RectTransform>();
            xRt.anchorMin = Vector2.zero;
            xRt.anchorMax = Vector2.one;
            xRt.offsetMin = Vector2.zero;
            xRt.offsetMax = Vector2.zero;
            Text xTxt = xGo.AddComponent<Text>();
            xTxt.font = uiFont;
            xTxt.fontSize = 20;
            xTxt.alignment = TextAnchor.MiddleCenter;
            xTxt.color = Color.white;
            xTxt.text = "X";
        }

        private void CreateDecorateHouseButton(Transform parent)
        {
            GameObject btnGo = new GameObject("DecorateHouse");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(200f, 34f);
            rt.anchoredPosition = new Vector2(12f, -48f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.22f, 0.38f, 0.62f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(OnDecorateHouseClicked);

            GameObject lg = new GameObject("Label");
            lg.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = lg.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            Text t = lg.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = 13;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = "Decorate House";
        }

        private void CreateOwnedFurnitureButton(Transform parent)
        {
            GameObject btnGo = new GameObject("OwnedFurniture");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(200f, 34f);
            rt.anchoredPosition = new Vector2(12f, -88f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.22f, 0.38f, 0.62f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(OnTabInventoryClicked);

            GameObject lg = new GameObject("Label");
            lg.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = lg.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            Text t = lg.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = 13;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = "Tab Inventory";
            tabInventoryButtonLabel = t;
        }

        private void CreateHouseExpansionSection(Transform parent)
        {
            houseExpansionTitleText = CreateLabel(parent, "Hero home — size",
                new Vector2(SideButtons / 2f, PanelHeight / 2f - 92f), 15, FontStyle.Bold,
                new Color(0.96f, 0.94f, 1f, 1f));
            RectTransform titleRt = houseExpansionTitleText.GetComponent<RectTransform>();
            if (titleRt != null)
            {
                titleRt.sizeDelta = new Vector2(PanelWidth - 40f - SideButtons, 30f);
            }

            houseExpansionTitleText.alignment = TextAnchor.MiddleCenter;
            houseExpansionBodyText = CreateLabel(parent, "Loading…",
                new Vector2(SideButtons / 2f, PanelHeight / 2f - 146f), 13, FontStyle.Normal,
                new Color(0.86f, 0.91f, 0.97f, 1f));
            RectTransform bodyRt = houseExpansionBodyText.GetComponent<RectTransform>();
            if (bodyRt != null)
            {
                bodyRt.sizeDelta = new Vector2(PanelWidth - 48f - SideButtons, 78f);
            }

            houseExpansionBodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            houseExpansionBodyText.verticalOverflow = VerticalWrapMode.Overflow;
            houseExpansionBodyText.alignment = TextAnchor.UpperCenter;

            GameObject btnGo = new GameObject("ExpandHouse");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(PanelWidth - 40f, 42f);
            rt.anchoredPosition = new Vector2(20f, -218f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.32f, 0.24f, 0.52f, 1f);
            houseExpansionUpgradeButton = btnGo.AddComponent<Button>();
            houseExpansionUpgradeButton.targetGraphic = img;
            houseExpansionUpgradeButton.onClick.AddListener(OnHouseExpansionUpgradeClicked);

            GameObject lg = new GameObject("Label");
            lg.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = lg.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            Text t = lg.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = 14;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = "Upgrade house floor space";
        }

        private static string FormatGold(int amount)
        {
            return amount.ToString("N0", CultureInfo.InvariantCulture);
        }

        private void RefreshHouseExpansionUi()
        {
            if (houseExpansionTitleText == null || houseExpansionBodyText == null ||
                houseExpansionUpgradeButton == null)
            {
                return;
            }

            HouseTierSystem tierSys = HouseTierSystem.Instance;
            int tier = tierSys != null ? tierSys.CurrentTier : 1;
            tier = Mathf.Clamp(tier, HouseTierSystem.MinTier, HouseTierSystem.MaxTier);

            if (tier >= HouseTierSystem.MaxTier)
            {
                houseExpansionTitleText.text = "Hero home — fully expanded";
                houseExpansionBodyText.text =
                    "You are on tier 3 of 3.\n" +
                    "The interior is as large as it can get. No more gold upgrades.";
                houseExpansionBodyText.color = new Color(0.82f, 0.9f, 0.85f, 1f);
                houseExpansionUpgradeButton.interactable = false;
                Text btnLabel = houseExpansionUpgradeButton.GetComponentInChildren<Text>();
                if (btnLabel != null)
                {
                    btnLabel.text = "No further upgrades";
                }

                return;
            }

            int cost = HouseUpgradeCostTable.GetGoldCostToAdvanceFrom(tier);
            if (cost < 0)
            {
                houseExpansionTitleText.text = "Hero home — upgrade unavailable";
                houseExpansionBodyText.text = "Upgrade costs are not configured for this tier.";
                houseExpansionBodyText.color = new Color(1f, 0.72f, 0.72f, 1f);
                houseExpansionUpgradeButton.interactable = false;
                return;
            }

            LedgerSystem ledger = LedgerSystem.Instance;
            int gold = ledger != null ? ledger.Gold : 0;
            bool canAfford = gold >= cost;
            string costStr = FormatGold(cost);
            string goldStr = FormatGold(gold);

            houseExpansionTitleText.text = "Hero home — tier " + tier + " of 3";
            houseExpansionBodyText.text =
                "Next upgrade adds more floor space inside your house.\n" +
                "Price: " + costStr + " gold\n" +
                "Your gold: " + goldStr + " gold" +
                (canAfford ? string.Empty : "\n(need " + costStr + " gold to continue)");
            houseExpansionBodyText.color = canAfford
                ? new Color(0.86f, 0.91f, 0.97f, 1f)
                : new Color(1f, 0.82f, 0.72f, 1f);

            houseExpansionUpgradeButton.interactable = canAfford;
            Text bl = houseExpansionUpgradeButton.GetComponentInChildren<Text>();
            if (bl != null)
            {
                bl.text = canAfford
                    ? ("Pay " + costStr + " gold — go to tier " + (tier + 1))
                    : ("Need " + costStr + " gold (you have " + goldStr + ")");
            }
        }

        private void OnHouseExpansionUpgradeClicked()
        {
            if (HouseUpgradeService.TryPurchaseNextTier(out string msg))
            {
                ShowResult(msg);
            }
            else
            {
                ShowResult(msg);
            }

            RefreshGoldLine();
            RebuildCategoryButtons();
            RefreshList();
        }

        private void OnDecorateHouseClicked()
        {
            HouseInteriorManager him = HouseInteriorManager.Instance;
            HouseDecorationSystem deco = HouseDecorationSystem.Instance;
            if (deco == null)
            {
                ShowResult("Decoration systems unavailable.");
                return;
            }

            if (DecorationShopDecorateHouseClickRules.CanEnterInHouseDecorationMode(him))
            {
                CloseShop();
                deco.EnterDecorationMode();
                RobinTabPanelOpenBridge.OpenCategory(
                    RobinTabPanelCategoryRules.Category.HouseInterior);
                return;
            }

            ownedInventoryViewActive = true;
            ownedViewCategory = RobinTabPanelCategoryRules.Category.HouseInterior;
            if (tabInventoryButtonLabel != null)
            {
                tabInventoryButtonLabel.text = "Back to Shop";
            }

            RebuildCategoryButtons();
            RefreshList();
            ShowResult(DecorationShopDecorateHouseClickRules.OwnedHousePreviewHint);
        }

        private void OnTabInventoryClicked()
        {
            ownedInventoryViewActive = !ownedInventoryViewActive;
            if (ownedInventoryViewActive)
            {
                ownedViewCategory = RobinTabPanelCategoryRules.ResolveDefaultCategory();
            }

            if (tabInventoryButtonLabel != null)
            {
                tabInventoryButtonLabel.text = ownedInventoryViewActive ? "Back to Shop" : "Tab Inventory";
            }

            RebuildCategoryButtons();
            RefreshList();
        }

        private void OnOwnedFurnitureClicked()
        {
            if (HouseDecorationSystem.Instance == null)
            {
                ShowResult("Decoration systems unavailable.");
                return;
            }

            FantasyMerchant.Farm.RobinTabPanelOpenBridge.OpenCategory(
                FantasyMerchant.Farm.RobinTabPanelCategoryRules.Category.HouseInterior);
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }
}
