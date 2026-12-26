using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.House
{
    /// <summary>Home wardrobe storage UI — E at wardrobe; RMB deposit/withdraw (§HS9).</summary>
    [DisallowMultipleComponent]
    public sealed class HouseWardrobePanel : MonoBehaviour
    {
        public static HouseWardrobePanel Instance { get; private set; }

        public static bool IsOpen => Instance != null && Instance.canvas != null && Instance.canvas.gameObject.activeSelf;

        private const string HostObjectName = "__HouseWardrobePanelHost";
        private const int OverlayCanvasSortingOrder = short.MaxValue - 6;

        private Canvas canvas;
        private RectTransform heroListContent;
        private RectTransform wardrobeListContent;
        private Text statusText;
        private Font uiFont;
        private readonly List<GameObject> rowObjects = new List<GameObject>();
        private WardrobePage page;                    // the drawn window; the plain lists below are only shown while its pictures are missing

        public static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<HouseWardrobePanel>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            BuildUi();
            page = WardrobePage.Hang((RectTransform)canvas.transform, () => SetOpen(false));
            if (page) canvas.sortingOrder = WardrobePage.Layer;
            SetOpen(false);
            HeroInventorySystem.OnInventoryChanged += HandleStorageChanged;
            WardrobeSystem.OnWardrobeChanged += HandleStorageChanged;
        }

        private void OnDestroy()
        {
            HeroInventorySystem.OnInventoryChanged -= HandleStorageChanged;
            WardrobeSystem.OnWardrobeChanged -= HandleStorageChanged;
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (canvas != null && canvas.gameObject.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            {
                SetOpen(false);
            }
        }

        private void HandleStorageChanged()
        {
            if (canvas != null && canvas.gameObject.activeSelf)
            {
                RebuildLists();
            }
        }

        public void Open()
        {
            if (!ProgressiveUIGatekeeperPanelOpenBridge.TryOpenOrShowLocked(
                    ProgressiveUIGatekeeperRules.HouseWardrobePanelKey))
            {
                return;
            }

            HouseWardrobeDepositOnlySaveMigrationBridge.RunBeforeLoad();
            HouseWardrobeDepositOnlySaveMigrationBridge.SyncRuntimeIfSaveWardrobeEmpty();
            SetOpen(true);
            RebuildLists();
        }

        public static void CloseIfOpen()
        {
            if (IsOpen)
            {
                Instance.SetOpen(false);
            }
        }

        public void RefreshIfOpen()
        {
            if (canvas != null && canvas.gameObject.activeSelf)
            {
                RebuildLists();
            }
        }

        public void SetStatusMessage(string message)
        {
            if (page && !string.IsNullOrWhiteSpace(message)) page.Say(message);
            if (statusText != null && !string.IsNullOrWhiteSpace(message))
            {
                statusText.text = message;
            }
        }

        private void SetOpen(bool open)
        {
            if (canvas != null)
            {
                canvas.gameObject.SetActive(open);
            }
        }

        private void RebuildLists()
        {
            if (page)
            {
                page.Refresh();
                return;
            }

            ClearRows();
            BuildHeroRows();
            BuildWardrobeRows();
            HouseWardrobePanelLayoutBridge.ForceRebuild(heroListContent, wardrobeListContent);
            if (statusText != null)
            {
                int bagCount = 0;
                List<HouseWardrobeHeroBagRow> bagRows = HouseWardrobePanelListBridge.CollectHeroBagRows();
                for (int i = 0; i < bagRows.Count; i++)
                {
                    if (bagRows[i].canDeposit)
                    {
                        bagCount++;
                    }
                }
                int storedCount = HouseWardrobePanelListBridge.CollectWardrobeRows().Count;
                statusText.text = $"Bag rows: {bagCount} · Stored: {storedCount} · RMB deposit/withdraw";
            }
        }

        private void BuildHeroRows()
        {
            if (heroListContent == null)
            {
                return;
            }

            List<HouseWardrobeHeroBagRow> rows = HouseWardrobePanelListBridge.CollectHeroBagRows();
            for (int i = 0; i < rows.Count; i++)
            {
                HouseWardrobeHeroBagRow row = rows[i];
                if (!row.canDeposit)
                {
                    continue;
                }

                CreateRow(
                    heroListContent,
                    HouseWardrobePanelListBridge.FormatHeroBagRowLabel(
                        row.itemId, row.quantity, row.upgradeTier, row.canDeposit),
                    row.itemId,
                    row.upgradeTier,
                    isHeroRow: true,
                    allowInteract: row.canDeposit);
            }
        }

        private void BuildWardrobeRows()
        {
            if (wardrobeListContent == null)
            {
                return;
            }

            List<HouseWardrobeStoredRow> rows = HouseWardrobePanelListBridge.CollectWardrobeRows();
            for (int i = 0; i < rows.Count; i++)
            {
                HouseWardrobeStoredRow row = rows[i];
                CreateRow(
                    wardrobeListContent,
                    HouseWardrobePanelListBridge.FormatStoredRowLabel(
                        row.itemId, row.quantity, row.upgradeTier),
                    row.itemId,
                    row.upgradeTier,
                    isHeroRow: false,
                    allowInteract: true);
            }
        }

        private void CreateRow(
            RectTransform parent,
            string label,
            string itemId,
            int upgradeTier,
            bool isHeroRow,
            bool allowInteract)
        {
            GameObject rowGo = new GameObject("Row_" + itemId);
            rowGo.transform.SetParent(parent, false);
            var rt = rowGo.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, 34f);
            LayoutElement layout = rowGo.AddComponent<LayoutElement>();
            layout.preferredHeight = 34f;
            layout.minHeight = 34f;
            var img = rowGo.AddComponent<Image>();
            img.color = new Color(0.14f, 0.14f, 0.2f, 0.92f);
            img.raycastTarget = true;
            PixelUi.At(PixelUi.Icon(rowGo.transform, "Picture", ShopPlaceholderSprites.GetOrCreate(itemId)), 6f, 3f, 28f, 28f);

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(rowGo.transform, false);
            var lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(42f, 2f);
            lrt.offsetMax = new Vector2(-8f, -2f);
            var txt = labelGo.AddComponent<Text>();
            txt.font = uiFont;
            txt.fontSize = 15;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleLeft;
            txt.text = label;
            txt.raycastTarget = false;

            HouseWardrobeRowInteractBridge.Bind(rowGo, itemId, upgradeTier, isHeroRow, allowInteract, (ok, msg) =>
            {
                if (statusText != null)
                {
                    statusText.text = msg;
                }

                if (ok)
                {
                    RebuildLists();
                }
            });

            rowObjects.Add(rowGo);
        }

        private void ClearRows()
        {
            for (int i = 0; i < rowObjects.Count; i++)
            {
                if (rowObjects[i] != null)
                {
                    Destroy(rowObjects[i]);
                }
            }

            rowObjects.Clear();
        }

        private void BuildUi()
        {
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            GameObject uiRoot = new GameObject("HouseWardrobeUi");
            uiRoot.transform.SetParent(transform, false);
            canvas = uiRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = OverlayCanvasSortingOrder;
            uiRoot.AddComponent<GraphicRaycaster>();

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(uiRoot.transform, false);
            var panel = panelGo.AddComponent<RectTransform>();
            panel.sizeDelta = new Vector2(720f, 480f);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            var bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.96f);

            CreateTitle(panel, "Home Wardrobe", new Vector2(0f, 200f));
            CreateHint(panel, "Hero bag (I) or list below: right-click weapon/armor → deposit · Wardrobe list: right-click → take to bag", new Vector2(0f, 168f));
            heroListContent = CreateListColumn(panel, "Hero bag — deposit", new Vector2(-170f, -20f), out _);
            wardrobeListContent = CreateListColumn(panel, "Wardrobe — withdraw", new Vector2(170f, -20f), out _);

            statusText = CreateFooter(panel, "Press Esc to close.");
            CreateCloseButton(panel);
        }

        private void CreateTitle(RectTransform parent, string text, Vector2 pos)
        {
            GameObject go = new GameObject("Title");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(600f, 36f);
            var lbl = go.AddComponent<Text>();
            lbl.font = uiFont;
            lbl.fontSize = 22;
            lbl.fontStyle = FontStyle.Bold;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.color = Color.white;
            lbl.text = text;
        }

        private void CreateHint(RectTransform parent, string text, Vector2 pos)
        {
            GameObject go = new GameObject("Hint");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(680f, 28f);
            var lbl = go.AddComponent<Text>();
            lbl.font = uiFont;
            lbl.fontSize = 13;
            lbl.fontStyle = FontStyle.Italic;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.color = new Color(0.85f, 0.85f, 0.9f, 1f);
            lbl.text = text;
        }

        private Text CreateFooter(RectTransform parent, string text)
        {
            GameObject go = new GameObject("Status");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(0f, -210f);
            rt.sizeDelta = new Vector2(660f, 24f);
            var lbl = go.AddComponent<Text>();
            lbl.font = uiFont;
            lbl.fontSize = 14;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.color = new Color(0.75f, 0.78f, 0.85f, 1f);
            lbl.text = text;
            return lbl;
        }

        private RectTransform CreateListColumn(RectTransform parent, string header, Vector2 pos, out RectTransform content)
        {
            GameObject col = new GameObject(header);
            col.transform.SetParent(parent, false);
            var colRt = col.AddComponent<RectTransform>();
            colRt.anchoredPosition = pos;
            colRt.sizeDelta = new Vector2(300f, 320f);

            GameObject hdr = new GameObject("Header");
            hdr.transform.SetParent(col.transform, false);
            var hrt = hdr.AddComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0f, 1f);
            hrt.anchorMax = new Vector2(1f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.sizeDelta = new Vector2(0f, 24f);
            var htxt = hdr.AddComponent<Text>();
            htxt.font = uiFont;
            htxt.fontSize = 15;
            htxt.fontStyle = FontStyle.Bold;
            htxt.color = Color.white;
            htxt.alignment = TextAnchor.MiddleCenter;
            htxt.text = header;

            GameObject scrollGo = new GameObject("Scroll");
            scrollGo.transform.SetParent(col.transform, false);
            var scrollRt = scrollGo.AddComponent<RectTransform>();
            scrollRt.anchorMin = Vector2.zero;
            scrollRt.anchorMax = Vector2.one;
            scrollRt.offsetMin = new Vector2(0f, 0f);
            scrollRt.offsetMax = new Vector2(0f, -28f);
            scrollGo.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);
            scrollGo.AddComponent<RectMask2D>();

            GameObject contentGo = new GameObject("Content");
            contentGo.transform.SetParent(scrollGo.transform, false);
            content = contentGo.AddComponent<RectTransform>();
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = Vector2.zero;          // as wide as the list; it stood out on both sides and was cut off there
            var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.spacing = 4f;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            var fitter = contentGo.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return content;
        }

        private void CreateCloseButton(RectTransform parent)
        {
            GameObject go = new GameObject("Close");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(36f, 36f);
            rt.anchoredPosition = new Vector2(-8f, -8f);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.55f, 0.12f, 0.12f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => SetOpen(false));
            GameObject lblGo = new GameObject("Label");
            lblGo.transform.SetParent(go.transform, false);
            var lrt = lblGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            var lbl = lblGo.AddComponent<Text>();
            lbl.font = uiFont;
            lbl.fontSize = 20;
            lbl.fontStyle = FontStyle.Bold;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.color = Color.white;
            lbl.text = "X";
        }
    }
}
