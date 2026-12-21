using System;
using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>NPC shop overlay: one panel, catalog filtered by which merchant opened (<see cref="NpcMerchantShopKind"/>).</summary>
    [DisallowMultipleComponent]
    public class NpcShopPanel : MonoBehaviour
    {
        public static NpcShopPanel Instance { get; private set; }

        private static readonly Color PastelPanel = new Color(1f, 0.94f, 0.98f, 1f);
        private static readonly Color PastelHeader = new Color(0.93f, 0.86f, 1f, 1f);
        private static readonly Color OutlineBrown = new Color(0.32f, 0.22f, 0.18f, 1f);
        private static readonly Color BuyPink = new Color(1f, 0.65f, 0.78f, 1f);
        private static readonly Color SellTabGold = new Color(0.92f, 0.78f, 0.45f, 1f);
        private static readonly Color TabInactiveDim = new Color(0.78f, 0.76f, 0.82f, 0.72f);
        private static readonly Color HeaderAccent = new Color(1f, 0.85f, 0.92f, 1f);

        /// <summary>Above CraftingSetup / dungeon overlay canvases (~32k−20, 31000); below Pause (~short.Max−10) and Sleep (short.Max).</summary>
        private const int OverlayCanvasSortingOrder = short.MaxValue - 15;

        private Canvas rootCanvas;
        private TextMeshProUGUI headerGoldText;
        private Transform scrollContent;
        private TMP_FontAsset fontAsset;
        private NpcMerchantShopKind activeMerchantKind = NpcMerchantShopKind.SeedShop;

        public NpcMerchantShopKind ActiveMerchantKind => activeMerchantKind;
        private readonly List<ItemDbEntry> merchantInventory = new List<ItemDbEntry>();
        private readonly List<BuildingEntryJson> buildingInventory = new List<BuildingEntryJson>();
        private bool buyMode = true;
        private Button modeBuyButton;
        private Button modeSellButton;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            ResolveFont();
            BuildUi();
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            LedgerSystem.OnBalanceChanged -= HandleGoldChanged;
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnEnable()
        {
            LedgerSystem.OnBalanceChanged += HandleGoldChanged;
            RefreshHeaderTexts();
        }

        private void OnDisable()
        {
            LedgerSystem.OnBalanceChanged -= HandleGoldChanged;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (UnityEngine.Object.FindFirstObjectByType<NpcShopPanel>() != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(NpcShopPanel));
            host.AddComponent<NpcShopPanel>();
        }

        private void ResolveFont()
        {
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        }

        /// <inheritdoc cref="Open"/>
        public void Open(NpcMerchantShopKind shopKind)
        {
            if (!ProgressiveUIGatekeeperPanelOpenBridge.TryOpenOrShowLocked(
                    ProgressiveUIGatekeeperRules.NpcShopPanelKey))
            {
                return;
            }

            CoachMarkAdvanceBridge.NotifyNpcShopOpened();
            activeMerchantKind = shopKind;
            buyMode = true;
            NpcShopWanderPauseBridge.OnShopOpened();
            gameObject.SetActive(true);
            RefreshMerchantInventory();
            RefreshHeaderTexts();
            ApplyModeTabColors();
            RebuildRows();
            StartCoroutine(CoDeferredRefreshAfterOpen());
        }

        public void Close()
        {
            NpcShopWanderPauseBridge.OnShopClosed();
            gameObject.SetActive(false);
        }

        private void HandleGoldChanged(int _)
        {
            RefreshHeaderTexts();
            RebuildRows();
        }

        /// <summary>Single source for shop gold display: prefer <see cref="LedgerSystem.Instance"/>, then any ledger in loaded scenes.</summary>
        private static int GetLedgerGoldForUi()
        {
            LedgerSystem led = ResolveLedger();
            return led != null ? led.GetBalance() : 0;
        }

        /// <summary>Prefer <see cref="LedgerSystem.Instance"/>; if unset, find the active ledger in loaded content (avoids stale/null singleton edge cases).</summary>
        private static LedgerSystem ResolveLedger()
        {
            LedgerSystem led = LedgerSystem.Instance;
            if (led != null)
            {
                return led;
            }

            return UnityEngine.Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
        }

        private IEnumerator CoDeferredRefreshAfterOpen()
        {
            yield return null;
            if (!isActiveAndEnabled)
            {
                yield break;
            }

            RefreshHeaderTexts();
            RebuildRows();
        }

        private void RefreshHeaderTexts()
        {
            if (headerGoldText == null)
            {
                return;
            }

            int g = GetLedgerGoldForUi();
            headerGoldText.text = $"{MerchantTitleTh(activeMerchantKind)}\nGold: {g:N0}";
        }

        private void RefreshMerchantInventory()
        {
            merchantInventory.Clear();
            buildingInventory.Clear();
            if (activeMerchantKind == NpcMerchantShopKind.BuildingShop)
            {
                BuildingDataCatalog.EnsureLoaded();
                BuildingDbRootJson db = BuildingDataCatalog.Database;
                if (db?.buildings != null)
                {
                    for (int i = 0; i < db.buildings.Length; i++)
                    {
                        BuildingEntryJson b = db.buildings[i];
                        if (b != null && b.npcBuyPrice > 0)
                        {
                            buildingInventory.Add(b);
                        }
                    }
                }

                buildingInventory.Sort(CompareBuildingDisplayOrder);
                return;
            }

            ItemDatabase.CollectNpcMerchantShopInventory(activeMerchantKind, merchantInventory);
            SeasonalNpcShopItemGate.FilterMerchantInventory(merchantInventory);   // fungicide in the rainy season only (season plan §13)
        }

        private static int CompareBuildingDisplayOrder(BuildingEntryJson a, BuildingEntryJson b)
        {
            string ka = BuildingSortKey(a);
            string kb = BuildingSortKey(b);
            return string.Compare(ka, kb, StringComparison.OrdinalIgnoreCase);
        }

        private static string BuildingSortKey(BuildingEntryJson x)
        {
            return BuildingDataCatalog.GetBuildingDisplayName(x);
        }

        private static string MerchantTitleTh(NpcMerchantShopKind kind)
        {
            switch (kind)
            {
                case NpcMerchantShopKind.SeedShop:
                    return "Seed Shop";
                case NpcMerchantShopKind.LivestockShop:
                    return "Livestock Shop";
                case NpcMerchantShopKind.MaterialShop:
                    return "Materials Shop";
                case NpcMerchantShopKind.BuildingShop:
                    return "Building Shop";
                case NpcMerchantShopKind.NolandFishingShop:
                    return "Noland Shop — Fishing Supplies";
                case NpcMerchantShopKind.RobinFarmDecorationShop:
                    return "Robin — Farm Decoration";
                default:
                    return "Shop";
            }
        }

        private void BuildUi()
        {
            rootCanvas = gameObject.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlayCanvasSortingOrder;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();

            GameObject dim = CreateChild(gameObject, "Dim", true);
            RectTransform dimRt = dim.GetComponent<RectTransform>();
            StretchFull(dimRt);
            Image dimImg = dim.AddComponent<Image>();
            dimImg.color = new Color(0.15f, 0.12f, 0.18f, 0.45f);

            GameObject panel = CreateChild(gameObject, "Panel", true);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(920f, 640f);
            prt.anchoredPosition = Vector2.zero;
            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = PastelPanel;
            panelBg.raycastTarget = false;
            Outline panelOutline = panel.AddComponent<Outline>();
            panelOutline.effectColor = OutlineBrown;
            panelOutline.effectDistance = new Vector2(5f, -5f);

            GameObject scrollGo = CreateChild(panel, "Scroll", true);
            RectTransform srt = scrollGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 1f);
            srt.offsetMin = new Vector2(24f, 24f);
            srt.offsetMax = new Vector2(-24f, -100f);
            ScrollRect sr = scrollGo.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            Image scrollBg = scrollGo.AddComponent<Image>();
            scrollBg.color = new Color(1f, 1f, 1f, 0.35f);

            GameObject viewport = CreateChild(scrollGo, "Viewport", true);
            RectTransform vrt = viewport.GetComponent<RectTransform>();
            StretchFull(vrt);
            viewport.AddComponent<RectMask2D>();
            Image vimg = viewport.AddComponent<Image>();
            vimg.color = Color.white;
            sr.viewport = vrt;

            GameObject content = CreateChild(viewport, "Content", true);
            RectTransform crt2 = content.GetComponent<RectTransform>();
            crt2.anchorMin = new Vector2(0f, 1f);
            crt2.anchorMax = new Vector2(1f, 1f);
            crt2.pivot = new Vector2(0.5f, 1f);
            crt2.sizeDelta = new Vector2(0f, 0f);
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.padding = new RectOffset(10, 10, 10, 10);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;
            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = crt2;
            NpcShopPanelScrollBridge.Configure(sr, scrollGo.transform);
            scrollContent = content.transform;

            GameObject header = CreateChild(panel, "Header", true);
            RectTransform hr = header.GetComponent<RectTransform>();
            hr.anchorMin = new Vector2(0f, 1f);
            hr.anchorMax = new Vector2(1f, 1f);
            hr.pivot = new Vector2(0.5f, 1f);
            hr.sizeDelta = new Vector2(0f, 88f);
            hr.anchoredPosition = new Vector2(0f, 0f);
            Image hBg = header.AddComponent<Image>();
            hBg.color = PastelHeader;
            // Block rays for the whole header bar so Scroll/viewport under the panel does not steal clicks (e.g. close X).
            hBg.raycastTarget = true;
            LayoutElement hLe = header.AddComponent<LayoutElement>();
            hLe.minHeight = 88f;

            headerGoldText = CreateTmp(header.transform, "HeaderInfo", "Shop\nGold: 0", 30, TextAlignmentOptions.MidlineLeft);
            headerGoldText.lineSpacing = -4f;
            RectTransform grt = headerGoldText.rectTransform;
            grt.anchorMin = new Vector2(0f, 0f);
            grt.anchorMax = new Vector2(0.48f, 1f);
            grt.offsetMin = new Vector2(24f, 8f);
            grt.offsetMax = new Vector2(-8f, -8f);

            GameObject tabHost = CreateChild(header, "ModeTabs", true);
            RectTransform tabRt = tabHost.GetComponent<RectTransform>();
            tabRt.anchorMin = new Vector2(0.48f, 0f);
            tabRt.anchorMax = new Vector2(1f, 1f);
            tabRt.offsetMin = new Vector2(4f, 10f);
            tabRt.offsetMax = new Vector2(-76f, -10f);
            HorizontalLayoutGroup tabH = tabHost.AddComponent<HorizontalLayoutGroup>();
            tabH.padding = new RectOffset(8, 0, 0, 0);
            tabH.spacing = 10f;
            tabH.childAlignment = TextAnchor.MiddleRight;
            tabH.childControlHeight = true;
            tabH.childControlWidth = false;
            tabH.childForceExpandHeight = false;
            tabH.childForceExpandWidth = false;

            modeBuyButton = CreateButton(tabHost.transform, "TabBuy", "Buy", 22, BuyPink, () => SetBuySellMode(true));
            LayoutElement buyTabLe = modeBuyButton.gameObject.AddComponent<LayoutElement>();
            buyTabLe.preferredWidth = 96f;
            buyTabLe.preferredHeight = 50f;

            modeSellButton = CreateButton(tabHost.transform, "TabSell", "Sell", 22, SellTabGold, () => SetBuySellMode(false));
            LayoutElement sellTabLe = modeSellButton.gameObject.AddComponent<LayoutElement>();
            sellTabLe.preferredWidth = 96f;
            sellTabLe.preferredHeight = 50f;

            ApplyModeTabColors();

            Button closeBtn = CreateButton(header.transform, "CloseBtn", "X", 32, HeaderAccent, Close);
            closeBtn.transform.SetAsLastSibling();
            RectTransform crt = closeBtn.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(1f, 0.5f);
            crt.anchorMax = new Vector2(1f, 0.5f);
            crt.pivot = new Vector2(1f, 0.5f);
            crt.sizeDelta = new Vector2(64f, 56f);
            crt.anchoredPosition = new Vector2(-16f, 0f);
        }

        private void RebuildRows()
        {
            if (scrollContent == null)
            {
                return;
            }

            // Destroy() is deferred; Open + deferred refresh can rebuild before children are removed → doubled Buy rows / ghost UI.
            while (scrollContent.childCount > 0)
            {
                DestroyImmediate(scrollContent.GetChild(0).gameObject);
            }

            if (!buyMode)
            {
                RebuildSellRows();
                return;
            }

            int balance = GetLedgerGoldForUi();

            if (activeMerchantKind == NpcMerchantShopKind.BuildingShop)
            {
                for (int i = 0; i < buildingInventory.Count; i++)
                {
                    BuildingEntryJson b = buildingInventory[i];
                    if (b == null || string.IsNullOrWhiteSpace(b.id))
                    {
                        continue;
                    }

                    string title = BuildingDataCatalog.GetBuildingDisplayName(b);
                    int merchantLv = NpcShopBuildingMerchantLevelBridge.ResolveForBuildingShopGate();
                    int heroLv = FantasyMerchant.Hero.HeroBuildingUnlockBridge.ResolveActiveHeroLevel();
                    bool gateOk = FantasyMerchant.Hero.HeroBuildingUnlockBridge.MeetsDualGate(b, merchantLv, heroLv);
                    string gateHint = gateOk
                        ? string.Empty
                        : FantasyMerchant.Hero.HeroBuildingUnlockBridge.BuildGateHintEnglish(b, merchantLv, heroLv);
                    AddPurchaseRow(b.id, title, b.npcBuyPrice, balance, b.id.Trim(), purchaseAsItem: false, gateOk, gateHint);
                }

                return;
            }

            for (int i = 0; i < merchantInventory.Count; i++)
            {
                ItemDbEntry e = merchantInventory[i];
                if (e == null || string.IsNullOrWhiteSpace(e.id))
                {
                    continue;
                }

                AddPurchaseRow(e.id, ItemDatabase.GetItemDisplayName(e),
                    FantasyMerchant.Hero.HeroStatsAndRingsRules.ApplyShopDiscount(e.npcBuyPrice), balance, e.id.Trim(), purchaseAsItem: true);
            }
        }

        private void AddPurchaseRow(
            string rowId,
            string titleTh,
            int price,
            int balance,
            string purchaseId,
            bool purchaseAsItem,
            bool purchaseGateOk = true,
            string purchaseGateHint = null)
        {
            GameObject row = CreateChild(scrollContent.gameObject, "Row_" + rowId, true);
            RectTransform rr = row.GetComponent<RectTransform>();
            rr.sizeDelta = new Vector2(0f, 96f);
            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(12, 12, 8, 8);
            h.spacing = 16f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandHeight = true;
            h.childForceExpandWidth = false;

            GameObject iconGo = CreateChild(row, "Icon", true);
            RectTransform ir = iconGo.GetComponent<RectTransform>();
            ir.sizeDelta = new Vector2(80f, 80f);
            LayoutElement ile = iconGo.AddComponent<LayoutElement>();
            ile.preferredWidth = 80f;
            ile.preferredHeight = 80f;
            Image iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = ShopPlaceholderSprites.GetOrCreate(rowId, 80);
            iconImg.preserveAspect = true;
            Outline io = iconGo.AddComponent<Outline>();
            io.effectColor = OutlineBrown;
            io.effectDistance = new Vector2(3f, -3f);

            GameObject textCol = CreateChild(row, "Texts", true);
            LayoutElement tle = textCol.AddComponent<LayoutElement>();
            tle.flexibleWidth = 1f;
            VerticalLayoutGroup v = textCol.AddComponent<VerticalLayoutGroup>();
            v.childAlignment = TextAnchor.MiddleLeft;
            v.spacing = 4f;
            TextMeshProUGUI nameTmp = CreateTmp(textCol.transform, "Name", titleTh, 28, TextAlignmentOptions.MidlineLeft);
            LayoutElement nle = nameTmp.gameObject.AddComponent<LayoutElement>();
            nle.preferredHeight = 36f;
            TextMeshProUGUI priceTmp = CreateTmp(textCol.transform, "Price", $"{price:N0} gold", 24, TextAlignmentOptions.MidlineLeft);
            priceTmp.color = new Color(0.35f, 0.3f, 0.28f, 1f);
            LayoutElement ple = priceTmp.gameObject.AddComponent<LayoutElement>();
            ple.preferredHeight = 30f;

            GameObject btnCol = CreateChild(row, "BuyCol", true);
            LayoutElement ble = btnCol.AddComponent<LayoutElement>();
            ble.preferredWidth = 200f;
            VerticalLayoutGroup bv = btnCol.AddComponent<VerticalLayoutGroup>();
            bv.childAlignment = TextAnchor.MiddleCenter;
            bv.spacing = 4f;

            bool canAfford = balance >= price;
            Button buy = CreateButton(btnCol.transform, "Buy", "Buy", 26, BuyPink, () =>
            {
                Debug.Log($"Buy button clicked: {purchaseId}");
                if (!canAfford)
                {
                    ErrorToastBridge.ShowInsufficientGold(price, balance);
                    return;
                }

                if (!TryPurchase(purchaseId, price, purchaseAsItem))
                {
                    return;
                }

                RefreshHeaderTexts();
                RebuildRows();
            });
            LayoutElement buyLe = buy.gameObject.AddComponent<LayoutElement>();
            buyLe.preferredHeight = 48f;
            buy.interactable = purchaseGateOk;
            Image buyImg = buy.GetComponent<Image>();
            if (buyImg != null)
            {
                buyImg.color = canAfford ? BuyPink : new Color(0.75f, 0.75f, 0.78f, 0.6f);
            }

            ColorBlock cb = buy.colors;
            cb.disabledColor = new Color(0.75f, 0.75f, 0.78f, 0.6f);
            buy.colors = cb;

            string warnText = !canAfford
                ? ErrorInlineFeedbackRules.FormatBuyBlockedInsufficientGold(price, balance)
                : ErrorInlineFeedbackRules.FormatBuyBlockedGate(!purchaseGateOk ? purchaseGateHint : string.Empty);
            TextMeshProUGUI warn = CreateTmp(btnCol.transform, "Warn", warnText ?? string.Empty, 20, TextAlignmentOptions.Midline);
            warn.color = new Color(0.85f, 0.35f, 0.35f, 1f);
            LayoutElement wle = warn.gameObject.AddComponent<LayoutElement>();
            wle.preferredHeight = 22f;

            NpcShopRowRightClickDetailBridge.AttachDetailTargets(iconGo, textCol, purchaseId);
        }

        private static bool TryPurchase(string id, int price, bool purchaseAsItem)
        {
            LedgerSystem led = ResolveLedger();
            InventorySystem inv = InventorySystem.Instance;
            NpcShopSystem shop = NpcShopSystem.Instance;
            if (led == null || shop == null)
            {
                return false;
            }

            if (led.GetBalance() < price)
            {
                ErrorToastBridge.ShowInsufficientGold(price, led.GetBalance());
                return false;
            }

            if (purchaseAsItem)
            {
                if (inv == null)
                {
                    return false;
                }

                if (!shop.TryPurchaseItem(id, 1, led, inv))
                {
                    ErrorToastBridge.ShowBagFull();
                    return false;
                }

                return true;
            }

            // A building goes to the hero bag, and BuildingSystem.TryBuyFromNpc refuses a full bag
            // before it charges anything - correctly, but without a word on screen. The Buy button
            // still looks live, so the click reads as "it took my gold and gave me nothing", which is
            // the opposite of what happened. Items already toast for this; buildings never did.
            if (!HeroInventoryBagSpaceRules.CanFit(HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId(), id, 1))
            {
                ErrorToastBridge.ShowBagFull();
                return false;
            }

            return shop.TryPurchaseBuildingFromNpc(id, PlayerStats.Instance);
        }

        private void SetBuySellMode(bool buy)
        {
            if (buyMode == buy)
            {
                return;
            }

            buyMode = buy;
            ApplyModeTabColors();
            RebuildRows();
        }

        private void ApplyModeTabColors()
        {
            if (modeBuyButton != null)
            {
                Image img = modeBuyButton.GetComponent<Image>();
                if (img != null)
                {
                    img.color = buyMode ? BuyPink : TabInactiveDim;
                }
            }

            if (modeSellButton != null)
            {
                Image img = modeSellButton.GetComponent<Image>();
                if (img != null)
                {
                    img.color = buyMode ? TabInactiveDim : SellTabGold;
                }
            }
        }

        private static string ResolveSellRowSortKey(string itemId)
        {
            BuildingDataCatalog.EnsureLoaded();
            if (BuildingDataCatalog.TryGetBuilding(itemId, out _))
            {
                return BuildingDataCatalog.GetBuildingDisplayName(itemId);
            }

            ItemDatabase.EnsureLoaded();
            if (ItemDatabase.TryGetItem(itemId, out ItemDbEntry e) && e != null && !string.IsNullOrWhiteSpace(e.nameEn))
            {
                return e.nameEn.Trim();
            }

            return itemId;
        }

        private void RebuildSellRows()
        {
            if (HeroInventorySystem.Instance == null)
            {
                AddSellPlaceholderRow("(Open hero bag — press I — to load inventory)");
                return;
            }

            List<(string id, int qty, string sortKey)> rows = NpcShopHeroBagSellBridge.CollectSellRows();
            if (rows.Count == 0)
            {
                AddSellPlaceholderRow("Nothing to sell from hero bag (I) right now.");
                return;
            }

            for (int i = 0; i < rows.Count; i++)
            {
                (string id, int qty, _) = rows[i];
                AddSellRow(id, qty);
            }
        }

        private void AddSellPlaceholderRow(string message)
        {
            GameObject row = CreateChild(scrollContent.gameObject, "SellPlaceholder", true);
            LayoutElement le = row.AddComponent<LayoutElement>();
            le.minHeight = 56f;
            le.preferredHeight = 56f;
            TextMeshProUGUI tmp = CreateTmp(row.transform, "Msg", message, 26, TextAlignmentOptions.MidlineLeft);
            tmp.raycastTarget = false;
            tmp.enableWordWrapping = true;
            RectTransform trt = tmp.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(16f, 8f);
            trt.offsetMax = new Vector2(-16f, -8f);
        }

        private void AddSellRow(string itemId, int quantity)
        {
            int unit = NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice(itemId); // V9 R6 A1: = gold paid (quote)
            string title = ResolveSellRowSortKey(itemId);
            string rowId = itemId;

            GameObject row = CreateChild(scrollContent.gameObject, "SellRow_" + rowId, true);
            RectTransform rr = row.GetComponent<RectTransform>();
            rr.sizeDelta = new Vector2(0f, 96f);
            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(12, 12, 8, 8);
            h.spacing = 16f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandHeight = true;
            h.childForceExpandWidth = false;

            GameObject iconGo = CreateChild(row, "Icon", true);
            RectTransform ir = iconGo.GetComponent<RectTransform>();
            ir.sizeDelta = new Vector2(80f, 80f);
            LayoutElement ile = iconGo.AddComponent<LayoutElement>();
            ile.preferredWidth = 80f;
            ile.preferredHeight = 80f;
            Image iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = ShopPlaceholderSprites.GetOrCreate(rowId, 80);
            iconImg.preserveAspect = true;
            Outline io = iconGo.AddComponent<Outline>();
            io.effectColor = OutlineBrown;
            io.effectDistance = new Vector2(3f, -3f);

            GameObject textCol = CreateChild(row, "Texts", true);
            LayoutElement tle = textCol.AddComponent<LayoutElement>();
            tle.flexibleWidth = 1f;
            VerticalLayoutGroup v = textCol.AddComponent<VerticalLayoutGroup>();
            v.childAlignment = TextAnchor.MiddleLeft;
            v.spacing = 4f;
            TextMeshProUGUI nameTmp = CreateTmp(textCol.transform, "Name", $"{title}  (x{quantity} in bag)", 28, TextAlignmentOptions.MidlineLeft);
            LayoutElement nle = nameTmp.gameObject.AddComponent<LayoutElement>();
            nle.preferredHeight = 36f;
            TextMeshProUGUI priceTmp = CreateTmp(textCol.transform, "Price", $"{unit:N0} gold each (sell x1)", 24, TextAlignmentOptions.MidlineLeft);
            priceTmp.color = new Color(0.35f, 0.3f, 0.28f, 1f);
            LayoutElement ple = priceTmp.gameObject.AddComponent<LayoutElement>();
            ple.preferredHeight = 30f;

            GameObject btnCol = CreateChild(row, "SellCol", true);
            LayoutElement ble = btnCol.AddComponent<LayoutElement>();
            ble.preferredWidth = 200f;
            VerticalLayoutGroup bv = btnCol.AddComponent<VerticalLayoutGroup>();
            bv.childAlignment = TextAnchor.MiddleCenter;
            bv.spacing = 4f;

            string idCaptured = itemId;
            Button sellBtn = CreateButton(btnCol.transform, "Sell", "Sell", 26, SellTabGold, () => OnSellStackClicked(idCaptured));
            LayoutElement sellLe = sellBtn.gameObject.AddComponent<LayoutElement>();
            sellLe.preferredHeight = 48f;

            NpcShopRowRightClickDetailBridge.AttachDetailTargets(iconGo, textCol, itemId);
        }

        private void OnSellStackClicked(string itemId)
        {
            string id = string.IsNullOrWhiteSpace(itemId) ? string.Empty : itemId.Trim();
            BuildingDataCatalog.EnsureLoaded();
            bool buildingToken = !string.IsNullOrEmpty(id) && BuildingDataCatalog.TryGetBuilding(id, out _);
            if (!NpcShopHeroBagSellBridge.TrySellOneFromHeroBag(itemId))
            {
                if (buildingToken)
                {
                    UIManager.Instance?.ShowPrompt(
                        "Sell failed — building token could not be sold from hero bag right now.");
                }

                return;
            }

            Debug.Log($"Sell button clicked: {id}");
            CoachMarkAdvanceBridge.NotifyHeroBagSold();
            RefreshHeaderTexts();
            RebuildRows();
        }

        private static GameObject CreateChild(GameObject parent, string name, bool hasRect)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            if (hasRect)
            {
                go.AddComponent<RectTransform>();
            }

            return go;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private TextMeshProUGUI CreateTmp(Transform parent, string name, string text, float fontSize, TextAlignmentOptions align)
        {
            GameObject go = CreateChild(parent.gameObject, name, true);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100f, 40f);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.fontStyle = FontStyles.Bold;
            tmp.enableAutoSizing = false;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            tmp.color = new Color(0.25f, 0.2f, 0.22f, 1f);
            tmp.raycastTarget = false;
            Material matInstance = new Material(tmp.fontSharedMaterial);
            tmp.fontSharedMaterial = matInstance;
            matInstance.SetFloat(TMPro.ShaderUtilities.ID_OutlineWidth, 0.22f);
            matInstance.SetColor(TMPro.ShaderUtilities.ID_OutlineColor, OutlineBrown);
            return tmp;
        }

        private Button CreateButton(Transform parent, string name, string label, float fontSize, Color bg, Action onClick)
        {
            GameObject go = CreateChild(parent.gameObject, name, true);
            Image img = go.AddComponent<Image>();
            img.color = bg;
            img.raycastTarget = true;
            Outline o = go.AddComponent<Outline>();
            o.effectColor = OutlineBrown;
            o.effectDistance = new Vector2(3f, -3f);
            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            GameObject txtGo = CreateChild(go, "Label", true);
            RectTransform tr = txtGo.GetComponent<RectTransform>();
            StretchFull(tr);
            TextMeshProUGUI tmp = txtGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Midline;
            tmp.fontStyle = FontStyles.Bold;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            tmp.color = OutlineBrown;
            tmp.raycastTarget = false;
            Material matInstance = new Material(tmp.fontSharedMaterial);
            tmp.fontSharedMaterial = matInstance;
            matInstance.SetFloat(TMPro.ShaderUtilities.ID_OutlineWidth, 0.18f);
            matInstance.SetColor(TMPro.ShaderUtilities.ID_OutlineColor, Color.white);
            return btn;
        }
    }
}
