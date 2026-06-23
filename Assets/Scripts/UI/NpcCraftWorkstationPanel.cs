using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>RO-style crafting workstation: Food · Gear · Refine · Repair (§HS9b).</summary>
    public sealed class NpcCraftWorkstationPanel : MonoBehaviour
    {
        private const string HostObjectName = "__NpcCraftWorkstationPanel";

        private Canvas canvas;
        private RectTransform panelRoot;
        private RectTransform listScrollRoot;
        private RectTransform listContent;
        private RectTransform detailRoot;
        private Text statusText;
        private Font uiFont;
        private bool visible;
        private NpcCraftWorkstationTab activeTab = NpcCraftWorkstationTab.Food;
        private string selectedKey = string.Empty;
        private readonly List<Button> listButtons = new List<Button>();

        public static NpcCraftWorkstationPanel Instance { get; private set; }

        public static NpcCraftWorkstationPanel EnsureInstance()
        {
            if (Instance != null)
            {
                return Instance;
            }

            GameObject existing = GameObject.Find(HostObjectName);
            if (existing != null)
            {
                Instance = existing.GetComponent<NpcCraftWorkstationPanel>();
                if (Instance != null)
                {
                    return Instance;
                }
            }

            GameObject go = new GameObject(HostObjectName);
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<NpcCraftWorkstationPanel>();
            return Instance;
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
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            BuildUi();
            SetVisible(false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Toggle()
        {
            SetVisible(!visible);
            if (visible)
            {
                RebuildAll();
            }
        }

        public void SetVisible(bool show)
        {
            visible = show;
            if (panelRoot != null)
            {
                panelRoot.gameObject.SetActive(show);
            }
        }

        public bool IsVisible => visible;

        private void BuildUi()
        {
            if (EventSystem.current == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            GameObject host = new GameObject("WorkstationCanvas");
            host.transform.SetParent(transform, false);
            canvas = host.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = NpcCraftWorkstationLayoutRules.CanvasSortOrder;
            host.AddComponent<GraphicRaycaster>();

            panelRoot = CreateRect(host.transform, "WorkstationPanel");
            panelRoot.anchorMin = panelRoot.anchorMax = new Vector2(0.5f, 0.5f);
            panelRoot.sizeDelta = NpcCraftWorkstationFoodTabLayoutRules.PanelSize;
            Image bg = panelRoot.gameObject.AddComponent<Image>();
            bg.color = NpcCraftWorkstationLayoutRules.PanelBg;

            float halfH = NpcCraftWorkstationFoodTabLayoutRules.PanelSize.y * 0.5f;
            float innerW = NpcCraftWorkstationFoodTabLayoutRules.PanelSize.x - 24f;
            CreateText(panelRoot, "Crafting Station", new Vector2(0f, halfH - 24f), new Vector2(innerW, 32f), 20, FontStyle.Bold,
                new Color(0.15f, 0.2f, 0.3f, 1f));

            float tabY = halfH - 58f;
            CreateTab(panelRoot, "Food", new Vector2(-156f, tabY), () => SetTab(NpcCraftWorkstationTab.Food));
            CreateTab(panelRoot, "Gear", new Vector2(-52f, tabY), () => SetTab(NpcCraftWorkstationTab.Gear));
            CreateTab(panelRoot, "Refine", new Vector2(52f, tabY), () => SetTab(NpcCraftWorkstationTab.Refine));
            CreateTab(panelRoot, "Repair", new Vector2(156f, tabY), () => SetTab(NpcCraftWorkstationTab.Repair));

            float splitH = NpcCraftWorkstationFoodTabLayoutRules.GetBodySplitHeight();
            listScrollRoot = CreateRect(panelRoot, "ListScroll");
            listScrollRoot.anchorMin = listScrollRoot.anchorMax = new Vector2(0.5f, 0.5f);
            listScrollRoot.sizeDelta = new Vector2(NpcCraftWorkstationFoodTabLayoutRules.ListWidth, splitH);
            listScrollRoot.anchoredPosition = new Vector2(
                NpcCraftWorkstationFoodTabLayoutRules.ListOffsetX,
                NpcCraftWorkstationFoodTabLayoutRules.ListContentYOffset);
            listScrollRoot.gameObject.AddComponent<Image>().color = new Color(0.55f, 0.6f, 0.68f, 0.25f);
            listContent = BuildListViewport(listScrollRoot);

            detailRoot = CreateRect(panelRoot, "Detail");
            detailRoot.anchorMin = detailRoot.anchorMax = new Vector2(0.5f, 0.5f);
            detailRoot.sizeDelta = new Vector2(NpcCraftWorkstationFoodTabLayoutRules.DetailWidth, splitH);
            detailRoot.anchoredPosition = new Vector2(
                NpcCraftWorkstationFoodTabLayoutRules.DetailOffsetX,
                NpcCraftWorkstationFoodTabLayoutRules.ListContentYOffset);
            Image detailBg = detailRoot.gameObject.AddComponent<Image>();
            detailBg.color = NpcCraftWorkstationLayoutRules.DetailPanelBg;
            detailBg.raycastTarget = false;

            NpcCraftWorkstationListLayoutBridge.BringListAboveDetail(listScrollRoot, detailRoot);

            statusText = CreateText(
                panelRoot,
                string.Empty,
                new Vector2(NpcCraftWorkstationFoodTabLayoutRules.DetailOffsetX, -halfH + NpcCraftWorkstationLayoutRules.PanelStatusBottomInset),
                new Vector2(260f, 22f),
                12,
                FontStyle.Normal,
                new Color(0.25f, 0.32f, 0.42f, 1f));

            Button close = CreateButton(
                panelRoot,
                "Close (H)",
                new Vector2(NpcCraftWorkstationFoodTabLayoutRules.CloseButtonPosition.x, -halfH + 30f),
                NpcCraftWorkstationFoodTabLayoutRules.CloseButtonSize,
                new Color(0.75f, 0.28f, 0.28f, 1f));
            close.onClick.AddListener(() => SetVisible(false));
        }

        private void SetTab(NpcCraftWorkstationTab tab)
        {
            activeTab = tab;
            selectedKey = string.Empty;
            RebuildAll();
        }

        private void RebuildAll()
        {
            RebuildList();
            RebuildDetail();
        }

        private void RebuildList()
        {
            ClearListButtons();
            if (listContent == null)
            {
                return;
            }

            ItemDatabase.EnsureLoaded();

            switch (activeTab)
            {
                case NpcCraftWorkstationTab.Food:
                    PopulateRecipeList(foodOnly: true);
                    break;
                case NpcCraftWorkstationTab.Gear:
                    PopulateRecipeList(foodOnly: false);
                    break;
                case NpcCraftWorkstationTab.Refine:
                case NpcCraftWorkstationTab.Repair:
                    PopulateEquipmentList();
                    break;
            }

            if (string.IsNullOrEmpty(selectedKey) && listButtons.Count > 0)
            {
                selectedKey = listButtons[0].gameObject.name.Replace("ListRow_", string.Empty);
            }

            HighlightSelection();
            NpcCraftWorkstationListLayoutBridge.FinishListRebuild(listContent);
        }

        private void PopulateRecipeList(bool foodOnly)
        {
            if (FoodCraftRecipeSystem.Instance == null)
            {
                SetStatus("Recipe system unavailable.");
                return;
            }

            List<string> ids = FoodCraftRecipeLookupBridge.GetAllRecipeIds()
                .Where(id => foodOnly
                    ? NpcCraftUnifiedPanelRecipeRules.IsFoodRecipeId(id)
                    : NpcCraftUnifiedPanelRecipeRules.IsWeaponEquipmentRecipeId(id))
                .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
                .ToList();

            for (int i = 0; i < ids.Count; i++)
            {
                string recipeId = ids[i];
                if (!FoodCraftRecipeLookupBridge.TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe) || recipe == null)
                {
                    continue;
                }

                string label = ItemDatabase.GetItemDisplayName(recipe.outputItemId);
                AddListRow(recipeId, label);
            }

            int heroRows = 0;
            int farmEquipRows = 0;
            if (!foodOnly)
            {
                heroRows = NpcCraftWorkstationWeaponCraftListBridge.AppendGearRecipeRows(AddListRow);
                farmEquipRows = NpcCraftWorkstationFarmEquipmentListBridge.AppendGearRecipeRows(AddListRow);
            }

            if (!foodOnly)
            {
                string filterNote = NpcCraftWorkstationGearHeroFilterBridge.FormatGearTabFilterNote(
                    NpcCraftWorkstationGearHeroFilterBridge.ResolveActiveHeroId());
                SetStatus(ids.Count + heroRows + farmEquipRows + " recipe(s) — " + filterNote + ".");
            }
            else
            {
                SetStatus(ids.Count + heroRows + farmEquipRows + " recipe(s) — select · detail on the right.");
            }
        }

        private void PopulateEquipmentList()
        {
            bool refineTab = activeTab == NpcCraftWorkstationTab.Refine;
            List<(string itemId, int tier, int qty)> rows = refineTab
                ? NpcCraftWorkstationRefineListBridge.CollectRefinableRows()
                : NpcCraftWorkstationRefineListBridge.CollectAllGearStacks();
            for (int i = 0; i < rows.Count; i++)
            {
                string id = rows[i].itemId;
                int tier = rows[i].tier;
                string key = EquipmentStackSelectionKey.Format(id, tier);
                AddListRow(key, EquipmentUpgradeUiRules.FormatItemLine(id, tier) + " ×" + rows[i].qty);
            }

            SetStatus(rows.Count == 0
                ? refineTab
                    ? "No gear left to refine in hero bag (I) or wardrobe."
                    : "No gear in hero bag (I) or home wardrobe."
                : "Select item — Refine or Repair on the right.");
        }

        private void AddListRow(string key, string label)
        {
            GameObject rowGo = new GameObject("ListRow_" + key, typeof(RectTransform));
            rowGo.transform.SetParent(listContent, false);
            LayoutElement le = rowGo.AddComponent<LayoutElement>();
            le.preferredHeight = NpcCraftWorkstationFoodTabLayoutRules.ListRowHeight;
            Image img = rowGo.AddComponent<Image>();
            img.color = NpcCraftWorkstationLayoutRules.ListRowBg;
            Button btn = rowGo.AddComponent<Button>();
            btn.targetGraphic = img;
            string capture = key;
            btn.onClick.AddListener(() =>
            {
                selectedKey = capture;
                HighlightSelection();
                RebuildDetail();
            });
            listButtons.Add(btn);
            NpcCraftWorkstationListLayoutBridge.ApplyRowLabel(rowGo, label, uiFont);
        }

        private void HighlightSelection()
        {
            for (int i = 0; i < listButtons.Count; i++)
            {
                Button btn = listButtons[i];
                if (btn == null)
                {
                    continue;
                }

                string key = btn.gameObject.name.Replace("ListRow_", string.Empty);
                bool sel = string.Equals(key, selectedKey, StringComparison.OrdinalIgnoreCase);
                Image img = btn.targetGraphic as Image;
                if (img != null)
                {
                    img.color = sel
                        ? NpcCraftWorkstationLayoutRules.ListRowSelected
                        : NpcCraftWorkstationLayoutRules.ListRowBg;
                }
            }
        }

        private void RebuildDetail()
        {
            if (detailRoot == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(selectedKey))
            {
                NpcCraftWorkstationDetailBridge.Clear(detailRoot);
                NpcCraftWorkstationFoodDetailFooterBridge.Hide(detailRoot.parent as RectTransform);
                return;
            }

            System.Action refresh = RebuildAll;
            Action<string> setStatus = SetStatus;

            switch (activeTab)
            {
                case NpcCraftWorkstationTab.Food:
                case NpcCraftWorkstationTab.Gear:
                    if (FoodCraftRecipeLookupBridge.TryGetRecipe(selectedKey, out FoodCraftRecipeJson recipe))
                    {
                        bool can = NpcCraftUnifiedPanelCraftBridge.CanCraftRecipe(selectedKey);
                        NpcCraftWorkstationDetailBridge.ShowCraftRecipe(
                            detailRoot, uiFont, selectedKey, recipe, can, refresh, setStatus);
                    }
                    else if (activeTab == NpcCraftWorkstationTab.Gear)
                    {
                        NpcCraftWorkstationFoodDetailFooterBridge.Hide(detailRoot.parent as RectTransform);
                        if (!NpcCraftWorkstationHeroCraftDetailBridge.TryShow(
                                detailRoot, uiFont, selectedKey, refresh, setStatus))
                        {
                            NpcCraftWorkstationFarmEquipmentDetailBridge.TryShow(
                                detailRoot, uiFont, selectedKey, refresh, setStatus);
                        }
                    }

                    break;
                case NpcCraftWorkstationTab.Refine:
                    NpcCraftWorkstationFoodDetailFooterBridge.Hide(detailRoot.parent as RectTransform);
                    NpcCraftWorkstationDetailBridge.ShowRefineItem(detailRoot, uiFont, selectedKey, refresh, setStatus);
                    break;
                case NpcCraftWorkstationTab.Repair:
                    NpcCraftWorkstationFoodDetailFooterBridge.Hide(detailRoot.parent as RectTransform);
                    NpcCraftWorkstationDetailBridge.ShowRepairItem(detailRoot, uiFont, selectedKey, refresh, setStatus);
                    break;
            }
        }

        private void ClearListButtons()
        {
            for (int i = 0; i < listButtons.Count; i++)
            {
                if (listButtons[i] != null)
                {
                    Destroy(listButtons[i].gameObject);
                }
            }

            listButtons.Clear();
            if (listContent != null)
            {
                for (int c = listContent.childCount - 1; c >= 0; c--)
                {
                    Destroy(listContent.GetChild(c).gameObject);
                }
            }
        }

        private static RectTransform BuildListViewport(RectTransform scrollRoot)
        {
            RectTransform viewport = CreateRectStatic(scrollRoot, "Viewport");
            Stretch(viewport);
            Image viewportImg = viewport.gameObject.AddComponent<Image>();
            viewportImg.color = new Color(1f, 1f, 1f, 0.92f);
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            RectTransform content = CreateRectStatic(viewport, "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0f, 0f);
            VerticalLayoutGroup vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 4f;
            vlg.padding = new RectOffset(4, 4, 4, 4);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ScrollRect sr = scrollRoot.gameObject.AddComponent<ScrollRect>();
            sr.viewport = viewport;
            sr.content = content;
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            NpcCraftWorkstationListScrollBridge.Configure(sr);
            return content;
        }

        private static RectTransform CreateRectStatic(Transform parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private void SetStatus(string msg)
        {
            if (statusText != null)
            {
                statusText.text = msg ?? string.Empty;
            }
        }

        private void CreateTab(RectTransform parent, string label, Vector2 pos, Action onClick)
        {
            Button btn = CreateButton(parent, label, pos, new Vector2(92f, 30f), NpcCraftWorkstationLayoutRules.AccentBlue);
            btn.onClick.AddListener(() => onClick?.Invoke());
        }

        private RectTransform CreateRect(Transform parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private Text CreateText(RectTransform parent, string text, Vector2 pos, Vector2 size, int fontSize, FontStyle style, Color color)
        {
            RectTransform rt = CreateRect(parent, "Text");
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Text t = rt.gameObject.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.text = text;
            t.raycastTarget = false;
            return t;
        }

        private Button CreateButton(RectTransform parent, string label, Vector2 pos, Vector2 size, Color color)
        {
            RectTransform rt = CreateRect(parent, label + "Btn");
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            Text t = CreateText(rt, label, Vector2.zero, size, 13, FontStyle.Bold, Color.white);
            t.raycastTarget = false;
            return btn;
        }
    }
}
