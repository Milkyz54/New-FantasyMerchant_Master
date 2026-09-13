using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// RO-lite equipment window: five equip slots (WeaponCraft v1.3), hero preview, ATK/DEF, hero-bag list.
    /// Press Q to toggle. Supersedes legacy <see cref="EquipmentPanel"/> when active.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EquipmentCharacterPanel : MonoBehaviour
    {
        public const string HostObjectName = "__EquipmentCharacterPanelHost";

        private const KeyCode ToggleKey = KeyCode.Q;

        private static EquipmentCharacterPanel instance;

        [SerializeField] private Vector2 panelSize = EquipmentCharacterPanelLayoutRules.PanelSize;

        private Canvas canvas;
        private RectTransform panel;
        private RectTransform inventoryScrollContent;
        private Text statusText;
        private Text statsText;
        private Text foodBuffText;
        private Text cityBuffText;
        private RectTransform durabilityContent;
        private Text bagListHeaderText;
        private Image previewImage;
        private Text activeFarmToolText;
        private EquipmentCharacterPanelToolSlotRefs farmToolSlotRefs;
        private EquipmentCharacterPanelFiveSlotRefs fiveSlotRefs;
        private readonly List<GameObject> inventoryRows = new List<GameObject>();
        private bool panelVisible;
        private Font uiFont;

        public static bool SupersedesLegacyPanel => instance != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<EquipmentCharacterPanel>();
        }

        private void Awake()
        {
            instance = this;
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            DisableLegacyPanelHost();
            BuildUi();
            SetPanelVisible(false);
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void OnEnable()
        {
            EquipmentSystem.OnEquipmentChanged += HandleEquipmentChanged;
            HeroInventorySystem.OnInventoryChanged += HandleEquipmentChanged;
            DurabilityRepairSystem.OnItemRepaired += HandleItemRepaired;
            FoodBuffRuntimeBridge.OnBuffsChanged += HandleFoodBuffsChanged;
            ActiveFarmToolStore.OnChanged += HandleEquipmentChanged;
            ActiveSeedStore.OnChanged += HandleEquipmentChanged;
            ActiveAnimalFeedStore.OnChanged += HandleEquipmentChanged;
            SubscribeCityPlacements();
        }

        private void OnDisable()
        {
            EquipmentSystem.OnEquipmentChanged -= HandleEquipmentChanged;
            HeroInventorySystem.OnInventoryChanged -= HandleEquipmentChanged;
            DurabilityRepairSystem.OnItemRepaired -= HandleItemRepaired;
            FoodBuffRuntimeBridge.OnBuffsChanged -= HandleFoodBuffsChanged;
            ActiveFarmToolStore.OnChanged -= HandleEquipmentChanged;
            ActiveSeedStore.OnChanged -= HandleEquipmentChanged;
            ActiveAnimalFeedStore.OnChanged -= HandleEquipmentChanged;
            UnsubscribeCityPlacements();
        }

        private void SubscribeCityPlacements()
        {
            BuildingSystem bs = BuildingSystem.Instance;
            if (bs != null)
            {
                bs.PlacementsChanged -= HandleCityPlacementsChanged;
                bs.PlacementsChanged += HandleCityPlacementsChanged;
            }
        }

        private void UnsubscribeCityPlacements()
        {
            BuildingSystem bs = BuildingSystem.Instance;
            if (bs != null)
            {
                bs.PlacementsChanged -= HandleCityPlacementsChanged;
            }
        }

        private void HandleCityPlacementsChanged()
        {
            if (panelVisible)
            {
                RefreshAll();
            }
        }

        private void HandleFoodBuffsChanged()
        {
            if (!panelVisible)
            {
                return;
            }

            EquipmentCharacterPanelFoodBuffStatusBridge.Refresh(statusText, statsText, foodBuffText);
            EquipmentCharacterPanelCityBuffSectionBridge.Refresh(cityBuffText);
        }

        private void HandleItemRepaired(string itemId)
        {
            HandleEquipmentChanged();
        }

        private void Update()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return;
            }

            if (Input.GetKeyDown(ToggleKey))
            {
                if (DecorationInventoryPanel.IsAnyVisible() ||
                    (HouseDecorationSystem.Instance != null && HouseDecorationSystem.Instance.IsDecorationModeActive))
                {
                    return;
                }

                TogglePanel();
            }
        }

        private static void DisableLegacyPanelHost()
        {
            GameObject legacy = GameObject.Find(EquipmentPanel.LegacyHostObjectName);
            if (legacy != null)
            {
                legacy.SetActive(false);
            }
        }

        private void HandleEquipmentChanged()
        {
            if (panelVisible)
            {
                RefreshAll();
            }
        }

        private void TogglePanel()
        {
            SetPanelVisible(!panelVisible);
            if (panelVisible)
            {
                RefreshAll();
            }
        }

        private void SetPanelVisible(bool visible)
        {
            panelVisible = visible;
            if (canvas != null)
            {
                canvas.gameObject.SetActive(visible);
                canvas.sortingOrder = visible
                    ? EquipmentCharacterPanelLayoutRules.SortOrderWhenOpen
                    : EquipmentCharacterPanelLayoutRules.SortOrderWhenClosed;
            }
        }

        private void RefreshAll()
        {
            RefreshSlots();
            EquipmentCharacterPanelToolSlotBridge.Refresh(activeFarmToolText);
            EquipmentCharacterPanelToolSlotBridge.RefreshSlot(farmToolSlotRefs);
            EquipmentCharacterPanelPreviewBridge.Refresh(previewImage);
            RebuildInventoryList();
            if (durabilityContent != null)
            {
                EquipmentCharacterPanelEquippedDurabilityBridge.Rebuild(durabilityContent, uiFont);
            }

            if (statsText != null)
            {
                statsText.text = EquipmentCharacterPanelStatsFoodBuffBridge.BuildSummaryBlock();
            }

            EquipmentCharacterPanelFoodBuffStatusBridge.Refresh(statusText, statsText, foodBuffText);
            EquipmentCharacterPanelCityBuffSectionBridge.Refresh(cityBuffText);
        }

        private void BuildUi()
        {
            EnsureEventSystemExists();

            GameObject host = new GameObject("EquipmentCharacterPanelUi");
            host.transform.SetParent(transform, false);
            canvas = host.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = EquipmentCharacterPanelLayoutRules.SortOrderWhenClosed;
            host.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            host.AddComponent<GraphicRaycaster>();

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(host.transform, false);
            panel = panelGo.AddComponent<RectTransform>();
            panel.sizeDelta = panelSize;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.anchoredPosition = Vector2.zero;
            var bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.14f, 0.96f);

            CreateTitle(panel, "Equipped Items", new Vector2(0f, panelSize.y / 2f - 22f), 20, FontStyle.Bold);
            CreateCloseButton(panel);
            activeFarmToolText = EquipmentCharacterPanelToolSlotBridge.Build(panel, uiFont);

            RectTransform equipZone = EquipmentCharacterPanelSectionLayoutBridge.CreateEquipZone(panel);
            fiveSlotRefs = new EquipmentCharacterPanelFiveSlotRefs();
            previewImage = EquipmentCharacterPanelHeroCenterUiBridge.BuildHeroPortraitAndSlots(
                equipZone, uiFont, fiveSlotRefs, UnequipFiveSlot);
            farmToolSlotRefs = EquipmentCharacterPanelToolSlotBridge.BuildEquipSlot(equipZone, uiFont, UnequipFarmTool);

            bagListHeaderText = CreateLabel(panel, "Hero bag — equippable (0)", Vector2.zero, 15, FontStyle.Bold);
            EquipmentCharacterPanelSectionLayoutBridge.PlaceBagHeader(bagListHeaderText);

            RectTransform bagScroll = BuildBagScroll(panel);
            EquipmentCharacterPanelSectionLayoutBridge.PlaceBagScroll(bagScroll);

            durabilityContent = CreateDurabilitySection(panel);
            EquipmentCharacterPanelSectionLayoutBridge.PlaceDurabilitySection(durabilityContent);

            statsText = CreateLabel(panel, EquipmentCharacterPanelStatsBridge.BuildSummaryBlock(),
                Vector2.zero, 14, FontStyle.Normal);
            statsText.alignment = TextAnchor.MiddleCenter;
            statsText.color = new Color(0.92f, 0.94f, 0.98f, 1f);
            EquipmentCharacterPanelSectionLayoutBridge.PlaceStatsLabel(statsText);

            foodBuffText = EquipmentCharacterPanelFoodBuffSectionBridge.Create(panel, uiFont);
            cityBuffText = EquipmentCharacterPanelCityBuffSectionBridge.Create(panel, uiFont);

            Text equipHint = CreateLabel(panel, "Equip · green button or right-click row.",
                Vector2.zero, 12, FontStyle.Italic);
            EquipmentCharacterPanelSectionLayoutBridge.PlaceEquipHintLabel(equipHint);

            statusText = CreateLabel(panel, "Press Q to close.", Vector2.zero, 12, FontStyle.Italic);
            EquipmentCharacterPanelSectionLayoutBridge.PlaceStatusLabel(statusText);
        }

        private RectTransform CreateDurabilitySection(RectTransform parent)
        {
            GameObject sectionGo = new GameObject("DurabilitySection");
            sectionGo.transform.SetParent(parent, false);
            RectTransform sectionRt = sectionGo.AddComponent<RectTransform>();
            sectionRt.anchorMin = sectionRt.anchorMax = sectionRt.pivot = new Vector2(0.5f, 0.5f);
            sectionRt.sizeDelta = EquipmentCharacterPanelLayoutRules.DurabilitySize;
            sectionRt.anchoredPosition = EquipmentCharacterPanelLayoutRules.DurabilityOffset;

            GameObject vGo = new GameObject("Rows");
            vGo.transform.SetParent(sectionGo.transform, false);
            RectTransform content = vGo.AddComponent<RectTransform>();
            Stretch(content);
            VerticalLayoutGroup vlg = vGo.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 4f;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = false;
            return content;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private RectTransform BuildBagScroll(RectTransform parent)
        {
            GameObject scrollGo = new GameObject("BagScroll");
            scrollGo.transform.SetParent(parent, false);
            var scrollRt = scrollGo.AddComponent<RectTransform>();
            var scrollBg = scrollGo.AddComponent<Image>();
            scrollBg.color = new Color(0f, 0f, 0f, 0.35f);
            scrollGo.AddComponent<RectMask2D>();

            GameObject contentGo = new GameObject("Content");
            contentGo.transform.SetParent(scrollGo.transform, false);
            inventoryScrollContent = contentGo.AddComponent<RectTransform>();
            inventoryScrollContent.anchorMin = new Vector2(0f, 1f);
            inventoryScrollContent.anchorMax = new Vector2(1f, 1f);
            inventoryScrollContent.pivot = new Vector2(0.5f, 1f);
            inventoryScrollContent.anchoredPosition = Vector2.zero;
            inventoryScrollContent.sizeDelta = new Vector2(0f, 0f);
            var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.spacing = 4f;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            var fitter = contentGo.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return scrollRt;
        }

        private void RefreshSlots()
        {
            EquipmentCharacterPanelFiveSlotBridge.Refresh(fiveSlotRefs);
        }

        private void UnequipFiveSlot(EquipmentFiveSlotKind slot)
        {
            if (HeroFiveSlotEquipBridge.TryUnequip(slot, out string message))
            {
                RefreshAll();
                if (statusText != null)
                {
                    statusText.text = message;
                }
            }
            else if (statusText != null)
            {
                statusText.text = message;
            }
        }

        private void UnequipFarmTool()
        {
            if (ActiveSeedEquipBridge.Unequip())
            {
                RefreshAll();
                if (statusText != null)
                {
                    statusText.text = "Unequipped seed";
                }

                return;
            }

            if (ActiveAnimalFeedEquipBridge.Unequip())
            {
                RefreshAll();
                if (statusText != null)
                {
                    statusText.text = "Unequipped feed";
                }

                return;
            }

            if (ActiveFarmToolEquipBridge.Unequip())
            {
                RefreshAll();
                if (statusText != null)
                {
                    statusText.text = "Unequipped farm tool";
                }
            }
        }

        private void RebuildInventoryList()
        {
            ClearInventoryButtons();
            if (inventoryScrollContent == null)
            {
                return;
            }

            List<EquipmentPanelHeroBagRow> rows = EquipmentPanelHeroBagListBridge.CollectEquippableRows();
            if (bagListHeaderText != null)
            {
                bagListHeaderText.text = "Hero bag — equippable (" + rows.Count + ")";
            }

            for (int i = 0; i < rows.Count; i++)
            {
                EquipmentPanelHeroBagRow row = rows[i];
                string bonusText = EquipmentPanelUiRules.FormatBonusLine(row.itemId);
                string detail =
                    $"{EquipmentCharacterPanelEnglishBridge.FormatItemWithTier(row.itemId, row.upgradeTier)}  x{row.quantity}  [{bonusText}]";
                GameObject rowGo = EquipmentCharacterPanelBagRowBridge.Build(
                    inventoryScrollContent,
                    uiFont,
                    row.itemId,
                    row.quantity,
                    row.upgradeTier,
                    detail,
                    RefreshAll,
                    msg =>
                    {
                        if (statusText != null)
                        {
                            statusText.text = msg;
                        }
                    });
                if (rowGo != null)
                {
                    inventoryRows.Add(rowGo);
                }
            }

            if (statusText != null)
            {
                statusText.text = rows.Count == 0
                    ? "No gear in hero bag (I) — craft (H) first."
                    : string.Empty;
            }
        }

        private void ClearInventoryButtons()
        {
            for (int i = 0; i < inventoryRows.Count; i++)
            {
                GameObject go = inventoryRows[i];
                if (go != null)
                {
                    Destroy(go);
                }
            }

            inventoryRows.Clear();
        }

        private void CreateCloseButton(RectTransform parent)
        {
            GameObject go = new GameObject("CloseButton");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(32f, 32f);
            rt.anchoredPosition = new Vector2(-6f, -6f);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.55f, 0.12f, 0.12f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => SetPanelVisible(false));

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(go.transform, false);
            var lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            var label = labelGo.AddComponent<Text>();
            label.font = uiFont;
            label.fontSize = 20;
            label.fontStyle = FontStyle.Bold;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleCenter;
            label.text = "X";
        }

        private static void SetLabelSize(Text label, Vector2 size)
        {
            if (label == null)
            {
                return;
            }

            RectTransform rt = label.rectTransform;
            rt.sizeDelta = size;
        }

        private Text CreateLabel(RectTransform parent, string text, Vector2 pos, int fontSize, FontStyle style)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(panelSize.x - 32f, 72f);
            rt.anchoredPosition = pos;
            var t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleCenter;
            t.text = text;
            return t;
        }

        private void CreateTitle(RectTransform parent, string text, Vector2 pos, int fontSize, FontStyle style)
        {
            CreateLabel(parent, text, pos, fontSize, style);
        }

        private static void EnsureEventSystemExists()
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
