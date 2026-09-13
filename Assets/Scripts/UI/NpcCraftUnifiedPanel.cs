using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Single crafting NPC panel: Food · Weapons/Equipment · Upgrade categories (§HS9).
    /// Opened via <see cref="CraftingStationUnifiedInteraction"/> (H near CraftingStation).
    /// </summary>
    public sealed class NpcCraftUnifiedPanel : MonoBehaviour
    {
        private const string HostObjectName = "__NpcCraftUnifiedPanel";

        [SerializeField] private Vector2 panelSize = new Vector2(660f, 540f);

        private Canvas canvas;
        private RectTransform panelRoot;
        private RectTransform listContent;
        private Text statusText;
        private Font uiFont;
        private bool visible;
        private NpcCraftUnifiedPanelCategory activeCategory = NpcCraftUnifiedPanelCategory.Food;
        private Button foodTab;
        private Button weaponTab;
        private Button upgradeTab;

        public static NpcCraftUnifiedPanel Instance { get; private set; }

        public static NpcCraftUnifiedPanel EnsureInstance()
        {
            if (Instance != null)
            {
                return Instance;
            }

            GameObject existing = GameObject.Find(HostObjectName);
            if (existing != null)
            {
                Instance = existing.GetComponent<NpcCraftUnifiedPanel>();
                if (Instance != null)
                {
                    return Instance;
                }
            }

            GameObject go = new GameObject(HostObjectName);
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<NpcCraftUnifiedPanel>();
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
                RebuildActiveCategory();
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

            GameObject host = new GameObject("NpcCraftUnifiedCanvas");
            host.transform.SetParent(transform, false);
            canvas = host.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 17;
            host.AddComponent<GraphicRaycaster>();

            panelRoot = CreateRect(host.transform, "UnifiedCraftPanel");
            panelRoot.anchorMin = panelRoot.anchorMax = new Vector2(0.5f, 0.5f);
            panelRoot.sizeDelta = panelSize;
            panelRoot.anchoredPosition = Vector2.zero;
            Image bg = panelRoot.gameObject.AddComponent<Image>();
            bg.color = new Color(0.07f, 0.09f, 0.12f, 0.96f);
            bg.raycastTarget = true;

            float halfH = panelSize.y * 0.5f;
            float innerW = panelSize.x - 32f;
            CreateText(panelRoot, "Header", "Crafting Station", new Vector2(0f, halfH - 26f), new Vector2(innerW, 36f), 22, FontStyle.Bold);

            float tabY = halfH - 64f;
            foodTab = CreateTab(panelRoot, "TabFood", "Food", new Vector2(-210f, tabY), OnFoodTab);
            weaponTab = CreateTab(panelRoot, "TabWeapon", "Weapons / Gear", new Vector2(0f, tabY), OnWeaponTab);
            upgradeTab = CreateTab(panelRoot, "TabUpgrade", "Upgrade", new Vector2(210f, tabY), OnUpgradeTab);

            float scrollTop = halfH - 100f;
            float scrollBottom = -halfH + 100f;
            float scrollH = scrollTop - scrollBottom;
            RectTransform scroll = CreateRect(panelRoot, "Scroll");
            scroll.anchorMin = scroll.anchorMax = new Vector2(0.5f, 0.5f);
            scroll.sizeDelta = new Vector2(innerW, scrollH);
            scroll.anchoredPosition = new Vector2(0f, (scrollBottom + scrollTop) * 0.5f);
            Image scrollBg = scroll.gameObject.AddComponent<Image>();
            scrollBg.color = new Color(0f, 0f, 0f, 0.22f);
            scrollBg.raycastTarget = false;

            RectTransform viewport = CreateRect(scroll, "Viewport");
            Stretch(viewport);
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            Image viewportBg = viewport.gameObject.AddComponent<Image>();
            viewportBg.color = new Color(0f, 0f, 0f, 0.02f);
            viewportBg.raycastTarget = false;

            listContent = CreateRect(viewport, "Content");
            listContent.anchorMin = new Vector2(0f, 1f);
            listContent.anchorMax = new Vector2(1f, 1f);
            listContent.pivot = new Vector2(0.5f, 1f);
            listContent.anchoredPosition = Vector2.zero;
            listContent.sizeDelta = new Vector2(0f, 0f);
            VerticalLayoutGroup vlg = listContent.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = false;
            ContentSizeFitter fitter = listContent.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scroll.gameObject.AddComponent<ScrollRect>();
            sr.viewport = viewport;
            sr.content = listContent;
            sr.horizontal = false;
            sr.vertical = true;

            statusText = CreateText(panelRoot, "Status", string.Empty, new Vector2(0f, -halfH + 72f), new Vector2(innerW, 28f), 13, FontStyle.Normal);
            statusText.color = new Color(0.82f, 0.86f, 0.9f, 1f);

            Button close = CreateButton(panelRoot, "Close", "Close (H)", new Vector2(0f, -halfH + 28f), new Vector2(200f, 38f), new Color(0.72f, 0.22f, 0.22f, 0.95f));
            close.onClick.AddListener(() => SetVisible(false));

            RefreshTabColors();
        }

        private void OnFoodTab() => SetCategory(NpcCraftUnifiedPanelCategory.Food);
        private void OnWeaponTab() => SetCategory(NpcCraftUnifiedPanelCategory.WeaponEquipment);
        private void OnUpgradeTab() => SetCategory(NpcCraftUnifiedPanelCategory.Upgrade);

        private void SetCategory(NpcCraftUnifiedPanelCategory category)
        {
            activeCategory = category;
            RefreshTabColors();
            RebuildActiveCategory();
        }

        private void RefreshTabColors()
        {
            SetTabSelected(foodTab, activeCategory == NpcCraftUnifiedPanelCategory.Food);
            SetTabSelected(weaponTab, activeCategory == NpcCraftUnifiedPanelCategory.WeaponEquipment);
            SetTabSelected(upgradeTab, activeCategory == NpcCraftUnifiedPanelCategory.Upgrade);
        }

        private static void SetTabSelected(Button tab, bool selected)
        {
            if (tab == null)
            {
                return;
            }

            Image img = tab.targetGraphic as Image;
            if (img != null)
            {
                img.color = selected
                    ? new Color(0.25f, 0.55f, 0.42f, 0.98f)
                    : new Color(0.22f, 0.26f, 0.32f, 0.92f);
            }
        }

        private void RebuildActiveCategory()
        {
            if (listContent == null)
            {
                return;
            }

            NpcCraftUnifiedPanelContentBridge.Populate(
                activeCategory,
                listContent,
                uiFont,
                msg => { if (statusText != null) statusText.text = msg; },
                RebuildActiveCategory);
            LayoutRebuilder.ForceRebuildLayoutImmediate(listContent);
        }

        private Button CreateTab(RectTransform parent, string name, string label, Vector2 pos, UnityEngine.Events.UnityAction onClick)
        {
            Button btn = CreateButton(parent, name, label, pos, new Vector2(190f, 34f), new Color(0.22f, 0.26f, 0.32f, 0.92f));
            btn.onClick.AddListener(onClick);
            return btn;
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

        private Text CreateText(RectTransform parent, string name, string text, Vector2 pos, Vector2 size, int fontSize, FontStyle style)
        {
            RectTransform rt = CreateRect(parent, name);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Text t = rt.gameObject.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = text;
            t.raycastTarget = false;
            return t;
        }

        private Button CreateButton(RectTransform parent, string name, string label, Vector2 pos, Vector2 size, Color color)
        {
            RectTransform rt = CreateRect(parent, name);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            Text t = CreateText(rt, "Label", label, Vector2.zero, size, 13, FontStyle.Bold);
            t.raycastTarget = false;
            return btn;
        }
    }
}
