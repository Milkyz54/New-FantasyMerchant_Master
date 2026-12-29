using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Active hero bag grid (20 slots) — key I. HS6.</summary>
    [DisallowMultipleComponent]
    public sealed class HeroActiveInventoryPanel : MonoBehaviour
    {
        public static HeroActiveInventoryPanel Instance { get; private set; }

        private const int OverlayCanvasSortingOrder = short.MaxValue - 14;
        private const string HostObjectName = "__HeroActiveInventoryPanelHost";

        private Canvas rootCanvas;
        private TextMeshProUGUI headerText;
        private TMP_FontAsset fontAsset;
        private bool panelOpen;
        private SlotWidget[] slotWidgets;
        private FarmToolSlotRefs farmToolSlotRefs;

        private struct SlotWidget
        {
            public GameObject root;
            public Image icon;
            public TextMeshProUGUI qtyLabel;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<HeroActiveInventoryPanel>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<HeroActiveInventoryPanel>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            BuildPanel();
            SetPanelOpen(false);
            HeroInventorySystem.OnInventoryChanged += HandleInventoryChanged;
            // Equipping a farm tool no longer moves the item, so refresh on the equip-selection change too
            // (otherwise the equipped tool would stay visible until the next inventory mutation).
            ActiveFarmToolStore.OnChanged += HandleInventoryChanged;
            ActiveSeedStore.OnChanged += HandleInventoryChanged;
            ActiveAnimalFeedStore.OnChanged += HandleInventoryChanged;
        }

        private void OnDestroy()
        {
            HeroInventorySystem.OnInventoryChanged -= HandleInventoryChanged;
            ActiveFarmToolStore.OnChanged -= HandleInventoryChanged;
            ActiveSeedStore.OnChanged -= HandleInventoryChanged;
            ActiveAnimalFeedStore.OnChanged -= HandleInventoryChanged;
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (HearsEscape && Input.GetKeyDown(KeyCode.Escape))
            {
                SetPanelOpen(false);
            }
        }

        /// <summary>Not while the achievements lie on top: Escape is theirs then.</summary>
        private bool HearsEscape => panelOpen && !HeroDetailPanelOpenBridge.IsOpen;

        private void HandleInventoryChanged()
        {
            RefreshIfOpen();
        }

        public void RefreshIfOpen()
        {
            if (panelOpen)
            {
                RefreshSlots();
            }
        }

        public bool IsPanelOpen => panelOpen;

        public void Open()
        {
            SetPanelOpen(true);
        }

        public void Toggle()
        {
            SetPanelOpen(!panelOpen);
        }

        public void Close()
        {
            SetPanelOpen(false);
        }

        private void SetPanelOpen(bool open)
        {
            panelOpen = open;
            if (rootCanvas != null)
            {
                rootCanvas.enabled = open;
            }

            if (!open)
            {
                HeroDetailPanelOpenBridge.Close();
                ItemDetailPanelOpenBridge.Close();
            }
            else
            {
                RefreshHeader();
                RefreshSlots();
            }
        }

        private void RefreshHeader()
        {
            if (headerText == null)
            {
                return;
            }

            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            string heroName = heroId;
            HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
            if (roster?.heroes != null)
            {
                for (int i = 0; i < roster.heroes.Length; i++)
                {
                    HeroRosterEntryJson e = roster.heroes[i];
                    if (e != null && string.Equals(e.id, heroId, StringComparison.Ordinal))
                    {
                        heroName = e.name;
                        break;
                    }
                }
            }

            headerText.text = HeroInventoryPanelUiRules.FormatHeader(heroId, heroName);
        }

        private void RefreshSlots()
        {
            if (slotWidgets == null)
            {
                return;
            }

            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            IReadOnlyList<HeroItemSlot> bag = inv != null ? inv.GetBagReadOnly(heroId) : null;

            // The equipped farm tool stays in the bag but one instance is hidden here so it reads as
            // "worn" — mirroring how equipped weapons/armor disappear from the bag.
            string equippedTool = ActiveFarmToolEquipBridge.ResolveEquippedToolId();
            string equippedSeed = ActiveSeedEquipBridge.ResolveEquippedSeedId();
            string equippedFeed = ActiveAnimalFeedEquipBridge.ResolveEquippedFeedId();
            bool hidEquippedTool = false;
            bool hidEquippedSeed = false;
            bool hidEquippedFeed = false;

            for (int i = 0; i < slotWidgets.Length; i++)
            {
                HeroItemSlot slot = bag != null && i < bag.Count ? bag[i] : HeroItemSlot.Empty;

                if (!hidEquippedTool && !slot.IsEmpty && !string.IsNullOrEmpty(equippedTool) &&
                    string.Equals(slot.itemId, equippedTool, StringComparison.OrdinalIgnoreCase))
                {
                    hidEquippedTool = true;
                    int shown = slot.quantity - 1;
                    slot = shown > 0
                        ? new HeroItemSlot { itemId = slot.itemId, quantity = shown, upgradeTier = slot.upgradeTier }
                        : HeroItemSlot.Empty;
                }
                else if (!hidEquippedSeed && !slot.IsEmpty && !string.IsNullOrEmpty(equippedSeed) &&
                    string.Equals(slot.itemId, equippedSeed, StringComparison.OrdinalIgnoreCase))
                {
                    hidEquippedSeed = true;
                    int shown = slot.quantity - 1;
                    slot = shown > 0
                        ? new HeroItemSlot { itemId = slot.itemId, quantity = shown, upgradeTier = slot.upgradeTier }
                        : HeroItemSlot.Empty;
                }
                else if (!hidEquippedFeed && !slot.IsEmpty && !string.IsNullOrEmpty(equippedFeed) &&
                    string.Equals(slot.itemId, equippedFeed, StringComparison.OrdinalIgnoreCase))
                {
                    hidEquippedFeed = true;
                    int shown = slot.quantity - 1;
                    slot = shown > 0
                        ? new HeroItemSlot { itemId = slot.itemId, quantity = shown, upgradeTier = slot.upgradeTier }
                        : HeroItemSlot.Empty;
                }

                ApplySlotVisual(slotWidgets[i], slot, heroId);
            }

            FarmToolSlotBridge.Refresh(farmToolSlotRefs);
        }

        private void ApplySlotVisual(SlotWidget widget, HeroItemSlot slot, string heroId)
        {
            if (widget.root == null)
            {
                return;
            }

            bool empty = slot.IsEmpty;
            if (widget.icon != null)
            {
                widget.icon.enabled = !empty;
                if (!empty)
                {
                    widget.icon.sprite = ShopPlaceholderSprites.GetOrCreate(slot.itemId, HeroInventoryPanelUiRules.SlotSizePixels - 12);
                    widget.icon.color = Color.white;
                }
            }

            if (widget.qtyLabel != null)
            {
                widget.qtyLabel.text = empty
                    ? string.Empty
                    : HeroInventorySlotTierLabelBridge.FormatQuantityLabel(slot);
            }

            int tier = empty ? 0 : HeroInventoryGearTierStackRules.GetSlotTier(slot);
            BindSlotClick(widget.root, empty ? null : slot.itemId, heroId, slot.quantity, tier);
        }

        private void BindSlotClick(GameObject root, string itemId, string heroId, int quantity, int upgradeTier)
        {
            EventTrigger trigger = root.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = root.AddComponent<EventTrigger>();
            }

            trigger.triggers.Clear();
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            string capturedItem = itemId.Trim();
            string capturedHero = heroId;
            int capturedQty = Mathf.Max(1, quantity);
            int capturedTier = upgradeTier;

            EventTrigger.Entry rightDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            rightDown.callback.AddListener(data => OnSlotRightDown(data, capturedHero, capturedItem, capturedQty, capturedTier));
            trigger.triggers.Add(rightDown);

            EventTrigger.Entry entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            entry.callback.AddListener(_ => OnSlotClicked(capturedHero, capturedItem, capturedQty, capturedTier));
            trigger.triggers.Add(entry);
        }

        private static void OnSlotRightDown(BaseEventData data, string heroId, string itemId, int quantity, int upgradeTier)
        {
            if (data is not PointerEventData ped || ped.button != PointerEventData.InputButton.Right)
            {
                return;
            }

            if (HouseWardrobePanel.IsOpen && WardrobeRules.CanAccept(itemId))
            {
                if (HouseWardrobeTransferBridge.TryDepositFromHeroBag(itemId, upgradeTier, out string depositMsg))
                {
                    Instance?.RefreshIfOpen();
                    HouseWardrobePanel.Instance?.RefreshIfOpen();
                    return;
                }

                if (!string.IsNullOrWhiteSpace(depositMsg))
                {
                    HouseWardrobePanel.Instance?.SetStatusMessage(depositMsg);
                }

                return;
            }

            if (HeroBagRmbPriorityBridge.TryHandle(itemId, quantity, upgradeTier, out bool refreshBag))
            {
                if (refreshBag)
                {
                    Instance?.RefreshIfOpen();
                }

                return;
            }

            HeroBagRightClickPlacementBridge.TryBeginFromHeroBag(heroId, itemId);
        }

        private static float _lastClickTime = -999f;
        private static string _lastClickItemId;
        private static string _lastClickHeroId;

        private void OnSlotClicked(string heroId, string itemId, int quantity, int upgradeTier)
        {
            if (Time.unscaledTime - _lastClickTime < 0.35f &&
                _lastClickItemId == itemId &&
                _lastClickHeroId == heroId)
            {
                if (NightSupplies.TryUse(heroId,itemId) || HeroFoodHeroBagEatBridge.TryEatFromHeroBag(heroId, itemId))
                {
                    RefreshSlots();
                }

                _lastClickTime = -999f;
                return;
            }

            ItemDetailPanelOpenBridge.Show(itemId, quantity, upgradeTier);
            _lastClickTime = Time.unscaledTime;
            _lastClickItemId = itemId;
            _lastClickHeroId = heroId;
        }

        private void BuildPanel()
        {
            rootCanvas = gameObject.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlayCanvasSortingOrder;
            gameObject.AddComponent<GraphicRaycaster>();
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            float gridW = HeroInventoryPanelUiRules.GridColumns * HeroInventoryPanelUiRules.SlotSizePixels +
                (HeroInventoryPanelUiRules.GridColumns - 1) * HeroInventoryPanelUiRules.SlotSpacingPixels;
            float gridH = HeroInventoryPanelUiRules.GridRows * HeroInventoryPanelUiRules.SlotSizePixels +
                (HeroInventoryPanelUiRules.GridRows - 1) * HeroInventoryPanelUiRules.SlotSpacingPixels;

            GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(transform, false);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.72f, 0.5f);
            prt.anchorMax = new Vector2(0.72f, 0.5f);
            prt.sizeDelta = new Vector2(
                FarmToolSlotLayoutRules.ComputePanelWidth(gridW),
                FarmToolSlotLayoutRules.ComputePanelHeight(gridH));
            panel.GetComponent<Image>().color = new Color(0.94f, 0.97f, 1f, 0.98f);

            GameObject header = new GameObject("Header", typeof(RectTransform), typeof(TextMeshProUGUI));
            header.transform.SetParent(panel.transform, false);
            RectTransform hrt = header.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0f, 1f);
            hrt.anchorMax = new Vector2(1f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.sizeDelta = new Vector2(0f, 44f);
            headerText = header.GetComponent<TextMeshProUGUI>();
            headerText.fontSize = 22f;
            headerText.fontStyle = FontStyles.Bold;
            headerText.alignment = TextAlignmentOptions.MidlineLeft;
            headerText.margin = new Vector4(14f, 0f, 14f, 0f);
            headerText.color = Color.black;
            if (fontAsset != null)
            {
                headerText.font = fontAsset;
            }

            AddCloseButton(panel.transform);
            if (headerText != null)
            {
                headerText.margin = new Vector4(14f, 0f, 64f, 0f);
            }

            AddDetailsButton(panel.transform);
            farmToolSlotRefs = FarmToolSlotBridge.Build(panel.GetComponent<RectTransform>(), fontAsset);

            GameObject hint = new GameObject("Hint", typeof(RectTransform), typeof(TextMeshProUGUI));
            hint.transform.SetParent(panel.transform, false);
            RectTransform hintRt = hint.GetComponent<RectTransform>();
            hintRt.anchorMin = new Vector2(0f, 0f);
            hintRt.anchorMax = new Vector2(1f, 0f);
            hintRt.pivot = new Vector2(0.5f, 0f);
            hintRt.sizeDelta = new Vector2(0f, FarmToolSlotLayoutRules.BottomHintHeightPixels);
            hintRt.anchoredPosition = new Vector2(0f, FarmToolSlotLayoutRules.BottomHintOffsetPixels);
            TextMeshProUGUI hintTmp = hint.GetComponent<TextMeshProUGUI>();
            hintTmp.text = "Right-click building/plot to place · Double-click food to eat\nI closes · Achievements";
            hintTmp.fontSize = 13f;
            hintTmp.enableWordWrapping = true;
            hintTmp.overflowMode = TextOverflowModes.Overflow;
            hintTmp.lineSpacing = -4f;
            hintTmp.color = new Color(0.35f, 0.32f, 0.38f, 1f);
            hintTmp.alignment = TextAlignmentOptions.MidlineLeft;
            hintTmp.margin = new Vector4(FarmToolSlotLayoutRules.ComputeGridLeftInsetPixels(), 0f, FarmToolSlotLayoutRules.ComputeGridLeftInsetPixels(), 0f);
            if (fontAsset != null)
            {
                hintTmp.font = fontAsset;
            }

            GameObject gridHost = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridHost.transform.SetParent(panel.transform, false);
            RectTransform gridRt = gridHost.GetComponent<RectTransform>();
            gridRt.anchorMin = new Vector2(0.5f, 1f);
            gridRt.anchorMax = new Vector2(0.5f, 1f);
            gridRt.pivot = new Vector2(0.5f, 1f);
            gridRt.sizeDelta = new Vector2(gridW, gridH);
            gridRt.anchoredPosition = new Vector2(0f, -FarmToolSlotLayoutRules.GridTopOffsetFromPanelTop);

            GridLayoutGroup grid = gridHost.GetComponent<GridLayoutGroup>();
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = HeroInventoryPanelUiRules.GridColumns;
            grid.cellSize = new Vector2(HeroInventoryPanelUiRules.SlotSizePixels, HeroInventoryPanelUiRules.SlotSizePixels);
            grid.spacing = new Vector2(HeroInventoryPanelUiRules.SlotSpacingPixels, HeroInventoryPanelUiRules.SlotSpacingPixels);
            grid.childAlignment = TextAnchor.UpperLeft;

            slotWidgets = new SlotWidget[HeroInventoryPanelUiRules.TotalSlots];
            for (int i = 0; i < slotWidgets.Length; i++)
            {
                slotWidgets[i] = CreateSlotWidget(gridHost.transform, i);
            }
        }

        private void AddDetailsButton(Transform panelRoot)
        {
            GameObject btnGo = new GameObject("DetailsBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(panelRoot, false);
            RectTransform rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(-28f, 36f);
            rt.anchoredPosition = new Vector2(0f, -48f);

            Image bg = btnGo.GetComponent<Image>();
            bg.color = new Color(0.88f, 0.93f, 1f, 1f);

            Button btn = btnGo.GetComponent<Button>();
            btn.onClick.AddListener(HeroDetailPanelOpenBridge.Toggle);

            GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = labelGo.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = labelGo.GetComponent<TextMeshProUGUI>();
            tmp.text = HeroDetailPanel.Title;
            tmp.fontSize = 17f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.12f, 0.18f, 0.32f, 1f);
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }
        }

        private void AddCloseButton(Transform panelRoot)
        {
            GameObject btnGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(panelRoot, false);
            RectTransform rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(44f, 40f);
            rt.anchoredPosition = new Vector2(-8f, -6f);

            Image bg = btnGo.GetComponent<Image>();
            bg.color = new Color(0.85f, 0.91f, 1f, 1f);

            Button btn = btnGo.GetComponent<Button>();
            btn.onClick.AddListener(Close);

            GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = labelGo.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = labelGo.GetComponent<TextMeshProUGUI>();
            tmp.text = "X";
            tmp.fontSize = 26f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.black;
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }
        }

        private SlotWidget CreateSlotWidget(Transform parent, int index)
        {
            GameObject root = new GameObject("Slot_" + index, typeof(RectTransform), typeof(Image));
            root.transform.SetParent(parent, false);
            Image bg = root.GetComponent<Image>();
            bg.color = new Color(1f, 1f, 1f, 0.85f);

            GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(root.transform, false);
            RectTransform iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.1f, 0.1f);
            iconRt.anchorMax = new Vector2(0.9f, 0.9f);
            iconRt.offsetMin = Vector2.zero;
            iconRt.offsetMax = Vector2.zero;
            Image icon = iconGo.GetComponent<Image>();
            icon.preserveAspect = true;
            icon.enabled = false;

            GameObject qtyGo = new GameObject("Qty", typeof(RectTransform), typeof(TextMeshProUGUI));
            qtyGo.transform.SetParent(root.transform, false);
            RectTransform qtyRt = qtyGo.GetComponent<RectTransform>();
            qtyRt.anchorMin = new Vector2(1f, 0f);
            qtyRt.anchorMax = new Vector2(1f, 0f);
            qtyRt.pivot = new Vector2(1f, 0f);
            qtyRt.anchoredPosition = new Vector2(-4f, 4f);
            qtyRt.sizeDelta = new Vector2(40f, 22f);
            TextMeshProUGUI qty = qtyGo.GetComponent<TextMeshProUGUI>();
            qty.fontSize = 16f;
            qty.fontStyle = FontStyles.Bold;
            qty.alignment = TextAlignmentOptions.BottomRight;
            qty.color = Color.black;
            if (fontAsset != null)
            {
                qty.font = fontAsset;
            }

            return new SlotWidget { root = root, icon = icon, qtyLabel = qty };
        }
    }
}
