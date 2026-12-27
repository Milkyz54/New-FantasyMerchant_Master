using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Popup for <see cref="TVNewsSystem"/> daily lines (weather, market, town hint).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TVNewsPanel : MonoBehaviour
    {
        private const string HostObjectName = "__TVNewsPanel";

        private static TVNewsPanel _instance;

        private Font uiFont;
        private Canvas canvas;
        private Text bodyText;
        private bool visible;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            _instance = host.AddComponent<TVNewsPanel>();
        }

        public static void ShowNews()
        {
            EnsureHost();
            _instance?.ShowInternal();
        }

        public static bool IsShown => _instance != null && _instance.visible;

        public static void HideNews()
        {
            _instance?.SetVisible(false);
        }

        private void Awake()
        {
            EnsureGlobalEventSystem();
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
            }

            BuildUi();
            SetVisible(false);
        }

        private void Update()
        {
            if (!visible)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape) || ShortcutKeys.Down(KeyCode.E))
            {
                SetVisible(false);
            }
        }

        private void ShowInternal()
        {
            TVNewsSystem.EnsureHost();
            TVNewsSystem sys = TVNewsSystem.Instance;
            if (sys == null)
            {
                return;
            }

            sys.EnsureNewsForCurrentDay();
            TVNewsSystem.DailyNews news = sys.GetTodaysNews();
            if (news == null)
            {
                return;
            }

            if (bodyText != null)
            {
                bodyText.text = news.weatherLine + "\n\n" + news.marketHighlightLine + "\n\n" + news.upcomingEventLine;
            }

            SetVisible(true);
        }

        private void SetVisible(bool on)
        {
            visible = on;
            if (canvas != null)
            {
                canvas.gameObject.SetActive(on);
            }
        }

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("TVNewsCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 20;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject backdrop = new GameObject("Backdrop");
            backdrop.transform.SetParent(canvasGo.transform, false);
            RectTransform bdRt = backdrop.AddComponent<RectTransform>();
            bdRt.anchorMin = Vector2.zero;
            bdRt.anchorMax = Vector2.one;
            bdRt.offsetMin = Vector2.zero;
            bdRt.offsetMax = Vector2.zero;
            backdrop.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.45f);
            Button bdBtn = backdrop.AddComponent<Button>();
            bdBtn.targetGraphic = backdrop.GetComponent<Image>();
            bdBtn.onClick.AddListener(() => SetVisible(false));

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.sizeDelta = new Vector2(520f, 320f);
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelGo.AddComponent<Image>().color = new Color(0.06f, 0.08f, 0.1f, 0.98f);

            GameObject titleGo = new GameObject("Title");
            titleGo.transform.SetParent(panelGo.transform, false);
            RectTransform titleRt = titleGo.AddComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0.5f, 1f);
            titleRt.anchorMax = new Vector2(0.5f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.sizeDelta = new Vector2(480f, 32f);
            titleRt.anchoredPosition = new Vector2(0f, -10f);
            Text titleTxt = titleGo.AddComponent<Text>();
            titleTxt.font = uiFont;
            titleTxt.fontSize = 18;
            titleTxt.fontStyle = FontStyle.Bold;
            titleTxt.alignment = TextAnchor.MiddleCenter;
            titleTxt.color = new Color(1f, 0.92f, 0.55f, 1f);
            titleTxt.text = "TV — Daily Briefing";

            GameObject bodyGo = new GameObject("Body");
            bodyGo.transform.SetParent(panelGo.transform, false);
            RectTransform bodyRt = bodyGo.AddComponent<RectTransform>();
            bodyRt.anchorMin = new Vector2(0.5f, 0.5f);
            bodyRt.anchorMax = new Vector2(0.5f, 0.5f);
            bodyRt.pivot = new Vector2(0.5f, 0.5f);
            bodyRt.sizeDelta = new Vector2(480f, 220f);
            bodyRt.anchoredPosition = new Vector2(0f, -8f);
            bodyText = bodyGo.AddComponent<Text>();
            bodyText.font = uiFont;
            bodyText.fontSize = 14;
            bodyText.alignment = TextAnchor.UpperLeft;
            bodyText.color = Color.white;
            bodyText.supportRichText = false;

            GameObject hintGo = new GameObject("Hint");
            hintGo.transform.SetParent(panelGo.transform, false);
            RectTransform hintRt = hintGo.AddComponent<RectTransform>();
            hintRt.anchorMin = new Vector2(0.5f, 0f);
            hintRt.anchorMax = new Vector2(0.5f, 0f);
            hintRt.pivot = new Vector2(0.5f, 0f);
            hintRt.sizeDelta = new Vector2(480f, 28f);
            hintRt.anchoredPosition = new Vector2(0f, 12f);
            Text hintTxt = hintGo.AddComponent<Text>();
            hintTxt.font = uiFont;
            hintTxt.fontSize = 12;
            hintTxt.alignment = TextAnchor.MiddleCenter;
            hintTxt.color = new Color(0.75f, 0.8f, 0.9f, 1f);
            hintTxt.text = "E / ESC to close";

            canvas.gameObject.SetActive(false);
        }

        private static void EnsureGlobalEventSystem()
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
