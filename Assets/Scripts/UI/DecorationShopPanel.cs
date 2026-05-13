using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Robin's Construction shop UI — browses <see cref="HouseFurnitureData.json"/> categories,
    /// lists items with price, buys with gold into <see cref="HouseDecorationSystem"/> virtual inventory.
    /// Includes <b>Decorate House</b> when the player is inside the procedural interior.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DecorationShopPanel : MonoBehaviour
    {
        private const float PanelWidth = 720f;
        private const float PanelHeight = 520f;

        private Font uiFont;
        private Canvas canvas;
        private Text statusGoldText;
        private Text resultText;
        private Transform categoryStrip;
        private Transform listContent;
        private ScrollRect listScroll;
        private readonly List<Button> categoryButtons = new List<Button>();
        private readonly List<GameObject> listRows = new List<GameObject>();

        private bool panelVisible;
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

            panelVisible = true;
            if (canvas != null)
            {
                canvas.gameObject.SetActive(true);
            }

            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            List<string> cats = sys != null ? sys.GetAllCategoryKeys() : new List<string>();
            if (cats.Count > 0)
            {
                activeCategoryFilter = cats[0];
            }

            RebuildCategoryButtons();
            RefreshList();
            RefreshGoldLine();
            if (resultText != null)
            {
                resultText.text = string.Empty;
            }
        }

        public void CloseShop()
        {
            panelVisible = false;
            if (canvas != null)
            {
                canvas.gameObject.SetActive(false);
            }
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
            if (listContent == null || sys == null)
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
        }

        private GameObject CreateItemRow(Transform parent, FurnitureDefinition d)
        {
            GameObject row = new GameObject("Row_" + d.id);
            row.transform.SetParent(parent, false);
            RectTransform rt = row.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, 44f);
            LayoutElement le = row.AddComponent<LayoutElement>();
            le.preferredHeight = 44f;
            le.minHeight = 44f;
            le.flexibleWidth = 1f;

            Image bg = row.AddComponent<Image>();
            bg.color = new Color(1f, 1f, 1f, 0.05f);

            Text nameTxt = CreateText(row.transform, d.nameEn + "  (" + d.id + ")", 14,
                TextAnchor.MiddleLeft, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(12f, -22f), new Vector2(280f, 22f));
            nameTxt.color = Color.white;

            int owned = HouseDecorationSystem.Instance != null
                ? HouseDecorationSystem.Instance.GetVirtualCount(d.id)
                : 0;
            Text ownedTxt = CreateText(row.transform, "owned: " + owned, 11,
                TextAnchor.MiddleLeft, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(300f, -18f), new Vector2(420f, 18f));
            ownedTxt.color = new Color(0.75f, 0.8f, 0.95f, 1f);

            Text priceTxt = CreateText(row.transform, d.price + "g", 13,
                TextAnchor.MiddleRight, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-200f, -22f), new Vector2(-100f, 22f));
            priceTxt.color = new Color(1f, 0.9f, 0.5f, 1f);

            string fid = d.id;
            CreateBuyButton(row.transform, () =>
            {
                bool ok = TryBuy(fid);
                if (ok)
                {
                    RefreshList();
                    RefreshGoldLine();
                }
            });

            return row;
        }

        private void CreateBuyButton(Transform parent, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnGo = new GameObject("Buy");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0.5f);
            rt.sizeDelta = new Vector2(88f, 34f);
            rt.anchoredPosition = new Vector2(-12f, 0f);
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

            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            List<string> cats = sys != null ? sys.GetAllCategoryKeys() : new List<string>();
            float x = 6f;
            for (int i = 0; i < cats.Count; i++)
            {
                string cat = cats[i];
                GameObject btnGo = new GameObject("Cat_" + cat);
                btnGo.transform.SetParent(categoryStrip, false);
                RectTransform rt = btnGo.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(100f, 28f);
                rt.anchoredPosition = new Vector2(x + 50f, 0f);
                x += 108f;
                Image img = btnGo.AddComponent<Image>();
                bool active = string.Equals(cat, activeCategoryFilter, System.StringComparison.OrdinalIgnoreCase);
                img.color = active ? new Color(0.25f, 0.4f, 0.65f, 1f) : new Color(0.15f, 0.15f, 0.2f, 1f);
                Button btn = btnGo.AddComponent<Button>();
                btn.targetGraphic = img;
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
                lrt.offsetMin = Vector2.zero;
                lrt.offsetMax = Vector2.zero;
                Text t = lg.AddComponent<Text>();
                t.font = uiFont;
                t.fontSize = 11;
                t.alignment = TextAnchor.MiddleCenter;
                t.color = Color.white;
                t.text = cat;

                categoryButtons.Add(btn);
            }

            RectTransform stripRt = categoryStrip.GetComponent<RectTransform>();
            if (stripRt != null)
            {
                stripRt.sizeDelta = new Vector2(Mathf.Max(PanelWidth - 40f, x + 20f), 36f);
            }
        }

        private void RefreshGoldLine()
        {
            if (statusGoldText == null)
            {
                return;
            }

            LedgerSystem led = LedgerSystem.Instance;
            int g = led != null ? led.Gold : 0;
            statusGoldText.text = "Your gold: " + g + "g";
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
            ShowResult("Bought " + def.nameEn + " x1 (-" + def.price + "g).");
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

            GameObject stripGo = new GameObject("CategoryStrip");
            stripGo.transform.SetParent(panelGo.transform, false);
            RectTransform stripRt = stripGo.AddComponent<RectTransform>();
            stripRt.anchorMin = new Vector2(0.5f, 1f);
            stripRt.anchorMax = new Vector2(0.5f, 1f);
            stripRt.pivot = new Vector2(0.5f, 1f);
            stripRt.sizeDelta = new Vector2(PanelWidth - 32f, 36f);
            stripRt.anchoredPosition = new Vector2(0f, -100f);
            categoryStrip = stripGo.transform;

            GameObject scrollGo = new GameObject("ItemScroll");
            scrollGo.transform.SetParent(panelGo.transform, false);
            RectTransform scrollRt = scrollGo.AddComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0.5f, 0f);
            scrollRt.anchorMax = new Vector2(0.5f, 1f);
            scrollRt.pivot = new Vector2(0.5f, 0.5f);
            scrollRt.sizeDelta = new Vector2(PanelWidth - 32f, PanelHeight - 160f);
            scrollRt.anchoredPosition = new Vector2(0f, -24f);
            scrollRt.offsetMin = new Vector2(-PanelWidth / 2f + 16f, 48f);
            scrollRt.offsetMax = new Vector2(PanelWidth / 2f - 16f, -118f);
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
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.spacing = 4f;
            vlg.padding = new RectOffset(4, 4, 8, 8);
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
            img.color = new Color(0.18f, 0.22f, 0.26f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(OnOwnedFurnitureClicked);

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
            t.text = "Owned Furniture";
        }

        private void OnDecorateHouseClicked()
        {
            HouseInteriorManager him = HouseInteriorManager.Instance;
            HouseDecorationSystem deco = HouseDecorationSystem.Instance;
            if (him == null || deco == null)
            {
                ShowResult("Decoration systems unavailable.");
                return;
            }

            if (!him.IsInsideHouse)
            {
                ShowResult("Enter your house first, then use Decorate House.");
                return;
            }

            CloseShop();
            deco.EnterDecorationMode();
            DecorationInventoryPanel.ShowPanelStatic();
        }

        private void OnOwnedFurnitureClicked()
        {
            // Allow checking virtual inventory even outside the house.
            if (HouseDecorationSystem.Instance == null)
            {
                ShowResult("Decoration systems unavailable.");
                return;
            }

            DecorationInventoryPanel.ShowPanelStatic();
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
