using System;
using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>NPC shop overlay: one panel, catalog filtered by which merchant opened (<see cref="NpcMerchantShopKind"/>).</summary>
    [DisallowMultipleComponent]
    public class NpcShopPanel : MonoBehaviour
    {
        public static NpcShopPanel Instance { get; private set; }

        private const float WindowWidth = 1120f, WindowHeight = 800f, RibbonHeight = 72f, RowHeight = 94f, ButtonWidth = 156f, TabWidth = 170f;

        /// <summary>Above CraftingSetup / dungeon overlay canvases (~32k−20, 31000); below Pause (~short.Max−10) and Sleep (short.Max).</summary>
        private const int OverlayCanvasSortingOrder = short.MaxValue - 15;

        private Canvas rootCanvas;
        private Text titleText;
        private Text goldText;
        private Transform scrollContent;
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

        /// <summary>Closes the shop, together with a detail card opened from one of its rows.</summary>
        public void Close()
        {
            NpcShopWanderPauseBridge.OnShopClosed();
            gameObject.SetActive(false);
            ItemDetailPanel.Instance?.Close();
            FurnitureDetailPanelOpenBridge.Close();
        }

        /// <summary>The shop closes when the hero walks away from the merchant.</summary>
        public void KeepNear(Component merchant)
        {
            WindowReach.Keep(merchant, () => this && gameObject.activeInHierarchy, Close);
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
            if (!titleText || !goldText)
            {
                return;
            }

            titleText.text = MerchantTitleTh(activeMerchantKind);
            goldText.text = $"{GetLedgerGoldForUi():N0}";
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

            ItemDatabase.CollectNpcMerchantShopInventory(activeMerchantKind, merchantInventory);   // filters the fungicide by season itself (Mac 2026-12-21)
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

        internal static string MerchantTitleTh(NpcMerchantShopKind kind)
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
                    return "Noland's Fishing Supplies";
                case NpcMerchantShopKind.RobinFarmDecorationShop:
                    return "Robin's Farm Decoration";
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

            Image sheet = PixelUi.Frame(transform, "Panel", PixelUi.Skin.Window);
            sheet.rectTransform.sizeDelta = new Vector2(WindowWidth, WindowHeight);
            PixelUiWindow.Hang(sheet);
            GameObject panel = sheet.gameObject;

            Image well = PixelUi.Frame(panel.transform, "Scroll", PixelUi.Skin.Well);
            PixelUi.Stretch(well.rectTransform, 24f, RibbonHeight + 66f, 24f, 24f);
            GameObject scrollGo = well.gameObject;
            ScrollRect sr = scrollGo.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;

            GameObject viewport = CreateChild(scrollGo, "Viewport", true);
            RectTransform vrt = viewport.GetComponent<RectTransform>();
            PixelUi.Stretch(vrt, 6f, 6f, 6f, 6f);
            viewport.AddComponent<RectMask2D>();
            sr.viewport = vrt;

            GameObject content = CreateChild(viewport, "Content", true);
            RectTransform crt2 = content.GetComponent<RectTransform>();
            crt2.anchorMin = new Vector2(0f, 1f);
            crt2.anchorMax = new Vector2(1f, 1f);
            crt2.pivot = new Vector2(0.5f, 1f);
            crt2.sizeDelta = new Vector2(0f, 0f);
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.padding = new RectOffset(8, 8, 8, 8);
            vlg.childForceExpandHeight = false;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;
            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = crt2;
            NpcShopPanelScrollBridge.Configure(sr, scrollGo.transform);
            scrollContent = content.transform;

            Image ribbon = PixelUi.Frame(panel.transform, "Header", PixelUi.Skin.Ribbon);
            PixelUi.At(ribbon, 0f, 0f, WindowWidth, RibbonHeight);
            titleText = PixelUi.Label(ribbon.transform, "Title", "Shop", PixelUi.TitleText, PixelUi.Cream);
            PixelUi.At(titleText, 44f, 0f, 620f, RibbonHeight - 4f);
            PixelUiInk.Shade(titleText);
            Button close = PixelUi.Press(ribbon.transform, "CloseBtn", "X", PixelUi.Skin.Red, PixelUi.HeadText);
            PixelUi.At(close, WindowWidth - 82f, 10f, 52f, 50f);
            close.onClick.AddListener(Close);

            // The purse hangs beside the close button, where it is seen while buying.
            Image purse = PixelUi.Frame(ribbon.transform, "Purse", PixelUi.Skin.Plaque);
            purse.raycastTarget = false;
            PixelUi.At(purse, WindowWidth - 312f, 11f, 216f, 48f);
            PixelUi.At(PixelUi.Icon(purse.transform, "Coin", PixelUi.Picture("coin")), 14f, 10f, 28f, 28f);
            goldText = PixelUi.Label(purse.transform, "Gold", "0", PixelUi.HeadText, PixelUi.Cream, TextAnchor.MiddleRight);
            PixelUi.Stretch(goldText.rectTransform, 48f, 0f, 16f, 2f);
            PixelUiInk.Shade(goldText);

            modeBuyButton = PixelUi.Press(panel.transform, "TabBuy", "Buy", PixelUi.Skin.Green, PixelUi.HeadText);
            PixelUi.At(modeBuyButton, 28f, RibbonHeight + 12f, TabWidth, 48f);
            modeBuyButton.onClick.AddListener(() => SetBuySellMode(true));
            modeSellButton = PixelUi.Press(panel.transform, "TabSell", "Sell", PixelUi.Skin.Wood, PixelUi.HeadText);
            PixelUi.At(modeSellButton, 28f + TabWidth + 10f, RibbonHeight + 12f, TabWidth, 48f);
            modeSellButton.onClick.AddListener(() => SetBuySellMode(false));
            Text hint = PixelUi.Label(panel.transform, "Hint", "Right-click a picture for details", PixelUi.SmallText, PixelUi.InkSoft, TextAnchor.MiddleRight);
            PixelUi.At(hint, WindowWidth - 548f, RibbonHeight + 14f, 516f, 44f);
            ApplyModeTabColors();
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
            bool canAfford = balance >= price;
            string warnText = !canAfford
                ? ErrorInlineFeedbackRules.FormatBuyBlockedInsufficientGold(price, balance)
                : ErrorInlineFeedbackRules.FormatBuyBlockedGate(!purchaseGateOk ? purchaseGateHint : string.Empty);
            Button buy = AddRow("Row_" + rowId, rowId, titleTh, $"{price:N0}", canAfford ? PixelUi.InkGold : PixelUi.InkRed, warnText, "Buy", canAfford ? PixelUi.Skin.Green : PixelUi.Skin.Grey, purchaseId);
            buy.onClick.AddListener(() =>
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
            buy.interactable = purchaseGateOk;
        }

        /// <summary>One thing on a card: its picture in a slot, its name, its price with a coin, and a button that is as wide in every row.</summary>
        private Button AddRow(string id, string pictureId, string title, string price, Color priceInk, string note, string action, PixelUi.Skin skin, string detailId)
        {
            Image card = PixelUi.Frame(scrollContent, id, PixelUi.Skin.Card);
            var size = card.gameObject.AddComponent<LayoutElement>();
            size.minHeight = size.preferredHeight = RowHeight;

            Image slot = PixelUi.Frame(card.transform, "Icon", PixelUi.Skin.Slot);
            PixelUi.At(slot, 10f, 8f, 76f, 76f);
            PixelUi.Stretch(PixelUi.Icon(slot.transform, "Picture", ShopPlaceholderSprites.GetOrCreate(pictureId, 80)).rectTransform, 8f, 8f, 8f, 8f);

            RectTransform texts = PixelUi.Node(card.transform, "Texts");
            PixelUi.Stretch(texts, 104f, 6f, ButtonWidth + 34f, 8f);
            Text name = PixelUi.Label(texts, "Name", title, PixelUi.HeadText, PixelUi.Ink);
            PixelUi.Stretch(name.rectTransform, 0f, 0f, 0f, 38f);
            name.resizeTextForBestFit = true;                                                  // a long name gets smaller letters instead of a second line
            name.resizeTextMinSize = PixelUi.SmallText;
            name.resizeTextMaxSize = PixelUi.HeadText;
            name.verticalOverflow = VerticalWrapMode.Truncate;
            RectTransform foot = PixelUi.Node(texts, "Foot");
            foot.anchorMin = Vector2.zero;
            foot.anchorMax = new Vector2(1f, 0f);
            foot.pivot = Vector2.zero;
            foot.sizeDelta = new Vector2(0f, 34f);
            var line = foot.gameObject.AddComponent<HorizontalLayoutGroup>();
            line.spacing = 8f;
            line.childAlignment = TextAnchor.MiddleLeft;
            line.childForceExpandWidth = line.childForceExpandHeight = false;
            var coin = PixelUi.Icon(foot, "Coin", PixelUi.Picture("coin")).gameObject.AddComponent<LayoutElement>();
            coin.minWidth = coin.preferredWidth = coin.minHeight = coin.preferredHeight = 28f;
            coin.gameObject.SetActive(!string.IsNullOrEmpty(price));                           // what is swapped has no price
            Text cost = PixelUi.Label(foot, "Price", price, PixelUi.HeadText, priceInk);
            cost.horizontalOverflow = HorizontalWrapMode.Overflow;
            if (!string.IsNullOrWhiteSpace(note))
            {
                Text why = PixelUi.Label(foot, "Warn", "  " + note, PixelUi.SmallText, PixelUi.InkSoft);
                why.horizontalOverflow = HorizontalWrapMode.Overflow;
            }

            Button button = PixelUi.Press(card.transform, action, action, skin, PixelUi.HeadText);
            var at = (RectTransform)button.transform;
            at.anchorMin = at.anchorMax = at.pivot = new Vector2(1f, .5f);
            at.anchoredPosition = new Vector2(-14f, 0f);
            at.sizeDelta = new Vector2(ButtonWidth, 56f);
            NpcShopRowRightClickDetailBridge.AttachDetailTargets(slot.gameObject, texts.gameObject, detailId);
            return button;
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
            if (modeBuyButton) modeBuyButton.GetComponent<PixelUiLook>().Skin = buyMode ? PixelUi.Skin.Green : PixelUi.Skin.Wood;
            if (modeSellButton) modeSellButton.GetComponent<PixelUiLook>().Skin = buyMode ? PixelUi.Skin.Wood : PixelUi.Skin.Gold;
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

            bool tide = activeMerchantKind == NpcMerchantShopKind.NolandFishingShop && AddTideRows();
            List<(string id, int qty, string sortKey)> rows = NpcShopHeroBagSellBridge.CollectSellRows();
            if (rows.Count == 0)
            {
                if (tide) return;
                AddSellPlaceholderRow("Nothing to sell from hero bag (I) right now.");
                return;
            }

            for (int i = 0; i < rows.Count; i++)
            {
                (string id, int qty, _) = rows[i];
                AddSellRow(id, qty);
            }
        }

        // What came out of The Long Blue, which only Noland buys (Sea/SeaMarket.cs). True when there was any.
        private bool AddTideRows()
        {
            List<(Sea.SeaFish fish, int count)> catches = Sea.SeaMarket.InBag();
            int litter = Sea.SeaMarket.Litter();
            if (catches.Count == 0 && litter == 0) return false;
            Text purse = PixelUi.Label(scrollContent, "TidePurse", Sea.SeaMarket.PurseLine(), PixelUi.BodyText, PixelUi.InkGold, TextAnchor.MiddleCenter);
            purse.gameObject.AddComponent<LayoutElement>().minHeight = 34f;
            Text remark = PixelUi.Label(scrollContent, "TideRemark", Sea.SeaMarket.Remark(), PixelUi.BodyText, PixelUi.InkSoft, TextAnchor.MiddleCenter);
            remark.gameObject.AddComponent<LayoutElement>().minHeight = 34f;
            void Row(string id, string title, string price, string detail, string button, PixelUi.Skin skin, System.Func<bool> deal, string card = null) =>
                AddRow("TideRow_" + id + button, id, title, price, PixelUi.InkGold, detail, button, skin, card ?? id).onClick.AddListener(() =>
                {
                    if (!deal()) return;
                    RefreshHeaderTexts();
                    RebuildRows();
                });
            foreach (var (fish, count) in catches)
            {
                (int price, string detail) = Sea.SeaMarket.Offer(fish, count);
                Row(fish.Id, ResolveSellRowSortKey(fish.Id), $"{price:N0}", detail, "Sell", PixelUi.Skin.Gold, () => Sea.SeaMarket.TrySell(fish.Id));
                if (fish == Sea.SeaFish.All[0] && count >= Sea.SeaMarket.KelpForSilver)
                    Row(fish.Id, Sea.SeaWords.KelpTrade, "", Sea.SeaWords.KelpTradeLine, Sea.SeaWords.Trade, PixelUi.Skin.Green, Sea.SeaMarket.TradeKelp);
            }
            foreach (var piece in Sea.SeaMakings.Ready()) Row(piece.Id, piece.Name, "", piece.Price, Sea.SeaWords.Trade, PixelUi.Skin.Green, () => Sea.SeaMakings.TryBuild(piece),
                piece.Id == Sea.SeaMakings.Sails ? piece.Needs[0].Fish.Id : null);         // sails are no thing one has; their card is that of the fish
            if (litter > 0) Row(Sea.SeaFish.Litter[2].Id, Sea.SeaWords.LitterTrade, "", string.Format(Sea.SeaWords.LitterTradeLine, litter), Sea.SeaWords.Trade, PixelUi.Skin.Green, Sea.SeaMarket.TradeLitter);
            return true;
        }

        private void AddSellPlaceholderRow(string message)
        {
            Text words = PixelUi.Label(scrollContent, "SellPlaceholder", message, PixelUi.HeadText, PixelUi.InkSoft, TextAnchor.MiddleCenter);
            words.gameObject.AddComponent<LayoutElement>().minHeight = 120f;
        }

        private void AddSellRow(string itemId, int quantity)
        {
            int unit = NpcShopHeroBagSellBridge.GetQuotedSellUnitPrice(itemId); // V9 R6 A1: = gold paid (quote)
            string title = ResolveSellRowSortKey(itemId);
            AddRow("SellRow_" + itemId, itemId, title, $"{unit:N0}", PixelUi.InkGold, $"each · {quantity} in the bag", "Sell", PixelUi.Skin.Gold, itemId)
                .onClick.AddListener(() => OnSellStackClicked(itemId));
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
    }
}
