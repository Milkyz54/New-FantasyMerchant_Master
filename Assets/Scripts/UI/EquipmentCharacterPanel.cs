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
    /// Equipment window: five equip slots and the tool in hand around the hero, ATK/DEF, buffs, the gear in the bag and its wear.
    /// Press Q to toggle. Supersedes legacy <see cref="EquipmentPanel"/> when active.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EquipmentCharacterPanel : MonoBehaviour
    {
        public const string HostObjectName = "__EquipmentCharacterPanelHost";

        private const KeyCode ToggleKey = KeyCode.Q;

        private static EquipmentCharacterPanel instance;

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
            uiFont = PixelUi.Font ? PixelUi.Font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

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

            if (ShortcutKeys.Down(ToggleKey))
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

            if (!visible)
            {
                ItemDetailPanelOpenBridge.Close();             // the card of a thing on this list goes with the list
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
                EquipmentCharacterPanelEquippedDurabilityBridge.Rebuild(durabilityContent);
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

            canvas = PixelUi.Overlay(transform, "EquipmentCharacterPanelUi", EquipmentCharacterPanelLayoutRules.SortOrderWhenClosed);
            Image sheet = PixelUi.Frame(canvas.transform, "Panel", PixelUi.Skin.Window);
            panel = sheet.rectTransform;
            panel.sizeDelta = EquipmentCharacterPanelLayoutRules.PanelSize;
            PixelUiWindow.Hang(sheet);

            Image ribbon = PixelUi.Frame(panel, "Ribbon", PixelUi.Skin.Ribbon);
            PixelUi.At(ribbon, 0f, 0f, panel.sizeDelta.x, EquipmentCharacterPanelLayoutRules.RibbonHeight);
            Text title = PixelUi.Label(ribbon.transform, "Title", "Equipment", PixelUi.TitleText, PixelUi.Cream);
            PixelUi.Stretch(title.rectTransform, 44f, 0f, 200f, 4f);
            PixelUiInk.Shade(title);
            Button close = PixelUi.Press(ribbon.transform, "CloseButton", "X", PixelUi.Skin.Red, PixelUi.HeadText);
            PixelUi.At(close, panel.sizeDelta.x - 82f, 10f, 52f, 50f);
            close.onClick.AddListener(() => SetPanelVisible(false));

            RectTransform stage = BuildStage();
            fiveSlotRefs = new EquipmentCharacterPanelFiveSlotRefs();
            EquipmentCharacterPanelFiveSlotBridge.BuildSlots(stage, fiveSlotRefs, UnequipFiveSlot);
            farmToolSlotRefs = EquipmentCharacterPanelToolSlotBridge.BuildEquipSlot(stage, UnequipFarmTool);

            Image numbers = Piece("Numbers", PixelUi.Skin.Card, EquipmentCharacterPanelLayoutRules.Numbers);
            PixelUi.At(PixelUi.Icon(numbers.transform, "Sword", PixelUi.Picture("sword")), 18f, 7f, 44f, 46f);
            PixelUi.At(PixelUi.Icon(numbers.transform, "Shield", PixelUi.Picture("shield")), numbers.rectTransform.sizeDelta.x - 62f, 7f, 44f, 46f);
            statsText = PixelUi.Label(numbers.transform, "Stats", EquipmentCharacterPanelStatsBridge.BuildSummaryBlock(), PixelUi.HeadText, PixelUi.Ink, TextAnchor.MiddleCenter);
            PixelUi.Stretch(statsText.rectTransform, 64f, 0f, 64f, 4f);

            Image buffs = Piece("Buffs", PixelUi.Skin.Well, EquipmentCharacterPanelLayoutRules.Buffs);
            activeFarmToolText = Line(buffs.transform, "ActiveFarmToolLine", 8f, 24f, PixelUi.InkSoft);
            foodBuffText = Line(buffs.transform, "FoodBuffStatus", 34f, 44f, PixelUi.InkGreen);
            cityBuffText = Line(buffs.transform, "CityBuffStatus", 80f, 42f, PixelUi.InkGold);

            bagListHeaderText = Heading("BagTitle", EquipmentCharacterPanelLayoutRules.BagTitle);
            BuildBagScroll(Piece("BagScroll", PixelUi.Skin.Well, EquipmentCharacterPanelLayoutRules.Bag));
            Heading("WearTitle", EquipmentCharacterPanelLayoutRules.WearTitle).text = "Wear";
            Image wear = Piece("DurabilitySection", PixelUi.Skin.Well, EquipmentCharacterPanelLayoutRules.Wear);
            durabilityContent = PixelUi.Node(wear.transform, "Rows");
            PixelUi.Stretch(durabilityContent, 14f, 8f, 14f, 8f);
            VerticalLayoutGroup rows = durabilityContent.gameObject.AddComponent<VerticalLayoutGroup>();
            rows.spacing = 1f;
            rows.childForceExpandHeight = false;

            Rect at = EquipmentCharacterPanelLayoutRules.Status;
            statusText = PixelUi.Label(panel, "Status", "Press Q to close.", PixelUi.SmallText, PixelUi.InkSoft, TextAnchor.MiddleCenter);
            PixelUi.At(statusText, at.x, at.y, at.width, at.height);
        }

        private Image Piece(string id, PixelUi.Skin skin, Rect at)
        {
            Image piece = PixelUi.Frame(panel, id, skin);
            PixelUi.At(piece, at.x, at.y, at.width, at.height);
            return piece;
        }

        private Text Heading(string id, Rect at)
        {
            Text words = PixelUi.Label(panel, id, string.Empty, PixelUi.HeadText, PixelUi.Ink);
            PixelUi.At(words, at.x + 4f, at.y, at.width, at.height);
            return words;
        }

        private static Text Line(Transform parent, string id, float top, float height, Color ink)
        {
            Text words = PixelUi.Label(parent, id, string.Empty, PixelUi.SmallText, ink, TextAnchor.UpperCenter);
            PixelUi.At(words, 10f, top, EquipmentCharacterPanelLayoutRules.Buffs.width - 20f, height);
            words.verticalOverflow = VerticalWrapMode.Truncate;
            return words;
        }

        // The hero stands in front of the morning at home, between two rows of slots.
        private RectTransform BuildStage()
        {
            Image stage = Piece("HeroStage", PixelUi.Skin.Slot, EquipmentCharacterPanelLayoutRules.Stage);
            RectTransform view = PixelUi.Node(stage.transform, "View");
            PixelUi.Stretch(view, 6f, 6f, 6f, 8f);
            view.gameObject.AddComponent<RectMask2D>();
            Scenery(view, "home_sky", 0f);
            Scenery(view, "home_hills", 62f);
            Scenery(view, "home_yard", 10f);
            Image glow = PixelUi.Icon(view, "Glow", PixelUi.Picture("glow"));
            PixelUi.At(glow, 34f, 60f, 400f, 400f);
            Image shade = PixelUi.Icon(view, "Shade", PixelUi.Picture("glow"));
            shade.color = new Color(.05f, .03f, .08f, .9f);
            shade.preserveAspect = false;
            PixelUi.At(shade, 154f, 366f, 160f, 34f);
            previewImage = PixelUi.Icon(view, "HeroPortrait", null);
            PixelUi.At(previewImage, 124f, 172f, 220f, 224f);
            EquipmentCharacterPanelPreviewBridge.Refresh(previewImage, 128);
            return stage.rectTransform;
        }

        // The backdrop is the last page of the story, seen close by the door; its layers keep the places they have there.
        private static void Scenery(Transform view, string id, float top)
        {
            Texture2D[] art = IntroStoryStage.Load(id);
            if (art.Length == 0) return;
            RawImage image = PixelUi.Node(view, id).gameObject.AddComponent<RawImage>();
            image.texture = art[0];
            image.raycastTarget = false;
            image.color = new Color(.74f, .72f, .82f);
            PixelUi.At(image, -62f * 3f, (top - 90f) * 3f, art[0].width * 3f, art[0].height * 3f);
        }

        private void BuildBagScroll(Image well)
        {
            RectTransform view = PixelUi.Node(well.transform, "Viewport");
            PixelUi.Stretch(view, 6f, 6f, 6f, 6f);
            view.gameObject.AddComponent<RectMask2D>();
            inventoryScrollContent = PixelUi.Node(view, "Content");
            inventoryScrollContent.anchorMin = new Vector2(0f, 1f);
            inventoryScrollContent.anchorMax = new Vector2(1f, 1f);
            inventoryScrollContent.pivot = new Vector2(.5f, 1f);
            inventoryScrollContent.sizeDelta = Vector2.zero;
            var rows = inventoryScrollContent.gameObject.AddComponent<VerticalLayoutGroup>();
            rows.padding = new RectOffset(6, 6, 6, 6);
            rows.spacing = 6f;
            rows.childForceExpandHeight = false;
            inventoryScrollContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = well.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            scroll.viewport = view;
            scroll.content = inventoryScrollContent;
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
                bagListHeaderText.text = "In the bag (" + rows.Count + ")";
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
