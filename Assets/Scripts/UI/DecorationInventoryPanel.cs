using System.Collections.Generic;
using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// In-house virtual inventory picker for decoration mode (place ghost with mouse).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DecorationInventoryPanel : MonoBehaviour
    {
        private const string HostObjectName = "__DecorationInventoryPanel";

        private static DecorationInventoryPanel _instance;

        private Font uiFont;
        private Canvas canvas;
        private Transform listContent;
        private ScrollRect listScroll;
        private readonly List<GameObject> listRows = new List<GameObject>();
        private bool panelVisible;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            _instance = host.AddComponent<DecorationInventoryPanel>();
        }

        public static bool IsAnyVisible()
        {
            return _instance != null && _instance.panelVisible;
        }

        public static void ShowPanelStatic()
        {
            EnsureHost();
            _instance?.Show();
        }

        public static void HidePanelStatic()
        {
            _instance?.Hide();
        }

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
                Hide();
            }
        }

        private void Show()
        {
            EnsureEventSystem();
            if (canvas == null)
            {
                BuildUi();
            }

            panelVisible = true;
            if (canvas != null)
            {
                canvas.gameObject.SetActive(true);
            }

            RefreshList();
        }

        private void Hide()
        {
            panelVisible = false;
            if (canvas != null)
            {
                canvas.gameObject.SetActive(false);
            }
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

            Dictionary<string, int> inv = sys.CopyVirtualInventory();
            foreach (KeyValuePair<string, int> kv in inv)
            {
                if (kv.Value <= 0)
                {
                    continue;
                }

                if (!sys.TryGetDefinition(kv.Key, out FurnitureDefinition def) || def == null)
                {
                    continue;
                }

                GameObject row = CreateRow(listContent, def, kv.Value);
                listRows.Add(row);
            }

            if (listScroll != null)
            {
                listScroll.verticalNormalizedPosition = 1f;
            }
        }

        private GameObject CreateRow(Transform parent, FurnitureDefinition def, int count)
        {
            GameObject row = new GameObject("InvRow_" + def.id);
            row.transform.SetParent(parent, false);
            RectTransform rt = row.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, 40f);
            LayoutElement le = row.AddComponent<LayoutElement>();
            le.preferredHeight = 40f;
            le.minHeight = 40f;
            le.flexibleWidth = 1f;
            row.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.06f);

            // Stretch name label so it won't overflow on narrow aspect ratios.
            Text nameTxt = CreateText(row.transform, def.nameEn + "  x" + count, 13,
                TextAnchor.MiddleLeft, new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(10f, 0f), new Vector2(-120f, 0f));
            nameTxt.color = Color.white;

            string fid = def.id;
            GameObject btnGo = new GameObject("Pick");
            btnGo.transform.SetParent(row.transform, false);
            RectTransform brt = btnGo.AddComponent<RectTransform>();
            brt.anchorMin = brt.anchorMax = brt.pivot = new Vector2(1f, 0.5f);
            brt.sizeDelta = new Vector2(96f, 30f);
            brt.anchoredPosition = new Vector2(-10f, 0f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.22f, 0.42f, 0.62f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            bool canPlaceNow = HouseInteriorManager.Instance != null && HouseInteriorManager.Instance.IsInsideHouse;
            btn.onClick.AddListener(() =>
            {
                if (!canPlaceNow)
                {
                    Debug.Log("[DecorationInventoryPanel] View-only outside house. Enter house, press Y, then Place.");
                    return;
                }

                HouseDecorationSystem.Instance?.PickUpFromInventory(fid);
                Hide();
            });

            GameObject lg = new GameObject("Label");
            lg.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = lg.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            Text bt = lg.AddComponent<Text>();
            bt.font = uiFont;
            bt.fontSize = 12;
            bt.alignment = TextAnchor.MiddleCenter;
            bt.color = Color.white;
            bt.text = canPlaceNow ? "Place" : "View";

            return row;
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

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("DecorationInventoryCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 35;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject backdrop = new GameObject("Backdrop");
            backdrop.transform.SetParent(canvasGo.transform, false);
            RectTransform bdRt = backdrop.AddComponent<RectTransform>();
            bdRt.anchorMin = Vector2.zero;
            bdRt.anchorMax = Vector2.one;
            bdRt.offsetMin = Vector2.zero;
            bdRt.offsetMax = Vector2.zero;
            backdrop.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panelGo.AddComponent<RectTransform>();
            // Right dock with screen-relative margins so the panel stays fully on-screen at any aspect ratio.
            panelRt.anchorMin = new Vector2(0.62f, 0.06f);
            panelRt.anchorMax = new Vector2(0.98f, 0.94f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;
            panelGo.AddComponent<Image>().color = new Color(0.08f, 0.1f, 0.14f, 0.97f);

            GameObject titleGo = new GameObject("Title");
            titleGo.transform.SetParent(panelGo.transform, false);
            RectTransform titleRt = titleGo.AddComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.sizeDelta = new Vector2(0f, 36f);
            titleRt.anchoredPosition = new Vector2(0f, -8f);
            Text titleTxt = titleGo.AddComponent<Text>();
            titleTxt.font = uiFont;
            titleTxt.fontSize = 16;
            titleTxt.fontStyle = FontStyle.Bold;
            titleTxt.alignment = TextAnchor.MiddleCenter;
            titleTxt.color = Color.white;
            titleTxt.text = "Decoration — owned furniture";

            GameObject scrollGo = new GameObject("Scroll");
            scrollGo.transform.SetParent(panelGo.transform, false);
            RectTransform scrollRt = scrollGo.AddComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0f, 0f);
            scrollRt.anchorMax = new Vector2(1f, 1f);
            scrollRt.pivot = new Vector2(0.5f, 0.5f);
            scrollRt.offsetMin = new Vector2(10f, 52f);
            scrollRt.offsetMax = new Vector2(-10f, -52f);
            scrollGo.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.2f);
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
            vlg.padding = new RectOffset(6, 6, 8, 8);
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            GameObject closeGo = new GameObject("Close");
            closeGo.transform.SetParent(panelGo.transform, false);
            RectTransform closeRt = closeGo.AddComponent<RectTransform>();
            closeRt.anchorMin = closeRt.anchorMax = closeRt.pivot = new Vector2(1f, 1f);
            closeRt.sizeDelta = new Vector2(32f, 32f);
            closeRt.anchoredPosition = new Vector2(-6f, -6f);
            closeGo.AddComponent<Image>().color = new Color(0.5f, 0.15f, 0.18f, 1f);
            Button closeBtn = closeGo.AddComponent<Button>();
            closeBtn.targetGraphic = closeGo.GetComponent<Image>();
            closeBtn.onClick.AddListener(Hide);

            GameObject xGo = new GameObject("X");
            xGo.transform.SetParent(closeGo.transform, false);
            RectTransform xRt = xGo.AddComponent<RectTransform>();
            xRt.anchorMin = Vector2.zero;
            xRt.anchorMax = Vector2.one;
            xRt.offsetMin = Vector2.zero;
            xRt.offsetMax = Vector2.zero;
            Text xTxt = xGo.AddComponent<Text>();
            xTxt.font = uiFont;
            xTxt.fontSize = 18;
            xTxt.alignment = TextAnchor.MiddleCenter;
            xTxt.color = Color.white;
            xTxt.text = "x";

            GameObject hintGo = new GameObject("Hints");
            hintGo.transform.SetParent(panelGo.transform, false);
            RectTransform hintRt = hintGo.AddComponent<RectTransform>();
            hintRt.anchorMin = new Vector2(0f, 0f);
            hintRt.anchorMax = new Vector2(1f, 0f);
            hintRt.pivot = new Vector2(0.5f, 0f);
            hintRt.sizeDelta = new Vector2(0f, 40f);
            hintRt.anchoredPosition = new Vector2(0f, 8f);
            Text hintTxt = hintGo.AddComponent<Text>();
            hintTxt.font = uiFont;
            hintTxt.fontSize = 11;
            hintTxt.alignment = TextAnchor.MiddleCenter;
            hintTxt.color = new Color(0.85f, 0.88f, 0.92f, 1f);
            hintTxt.text = "Y toggles panel · Q/R rotate · LMB place · click piece then Delete/Backspace";

            canvas.gameObject.SetActive(false);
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
