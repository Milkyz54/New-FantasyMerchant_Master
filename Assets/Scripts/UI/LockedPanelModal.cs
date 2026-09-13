using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-B — blocking modal when a day/progress gated panel is opened too early.</summary>
    [DisallowMultipleComponent]
    public sealed class LockedPanelModal : MonoBehaviour
    {
        private const string HostObjectName = "__LockedPanelModalHost";
        private const int OverlaySortingOrder = 32110;

        private static LockedPanelModal s_instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Text titleText;
        private Text messageText;
        private Font uiFont;

        public static bool IsVisible =>
            s_instance != null && s_instance.panelRt != null && s_instance.panelRt.gameObject.activeSelf;

        public static void Show(string title, string message)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            EnsureInstance();
            s_instance.Present(title, message);
        }

        public static void Hide()
        {
            s_instance?.HideImmediate();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<LockedPanelModal>();
        }

        private static void EnsureInstance()
        {
            if (s_instance != null)
            {
                return;
            }

            EnsureRuntime();
        }

        private void Awake()
        {
            if (s_instance != null && s_instance != this)
            {
                Destroy(gameObject);
                return;
            }

            s_instance = this;
            DontDestroyOnLoad(gameObject);
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 20)
                ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildUi();
            HideImmediate();
        }

        private void OnDestroy()
        {
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("LockedPanelModalCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlaySortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject dimGo = new GameObject("Dimmer");
            dimGo.transform.SetParent(canvasGo.transform, false);
            RectTransform dimRt = dimGo.AddComponent<RectTransform>();
            dimRt.anchorMin = Vector2.zero;
            dimRt.anchorMax = Vector2.one;
            dimRt.offsetMin = Vector2.zero;
            dimRt.offsetMax = Vector2.zero;
            Image dimImg = dimGo.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0.6f);
            Button dimBtn = dimGo.AddComponent<Button>();
            dimBtn.transition = Selectable.Transition.None;
            dimBtn.onClick.AddListener(HideImmediate);

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(480f, 220f);
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.12f, 0.12f, 0.18f, 0.98f);

            titleText = CreateLabel(panelGo.transform, "Title", new Vector2(0f, 48f), new Vector2(440f, 36f), 22, FontStyle.Bold);
            messageText = CreateLabel(panelGo.transform, "Message", new Vector2(0f, -8f), new Vector2(440f, 80f), 18, FontStyle.Normal);
            messageText.alignment = TextAnchor.UpperCenter;

            Button closeBtn = CreateButton(panelGo.transform, new Vector2(0f, -72f));
            Text closeLabel = closeBtn.GetComponentInChildren<Text>();
            closeLabel.text = "OK";
            closeBtn.onClick.AddListener(HideImmediate);
        }

        private void Present(string title, string message)
        {
            titleText.text = string.IsNullOrWhiteSpace(title) ? "Locked" : title;
            messageText.text = message ?? string.Empty;
            panelRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;
        }

        private void HideImmediate()
        {
            if (panelRt != null)
            {
                panelRt.gameObject.SetActive(false);
            }

            if (rootCanvas != null)
            {
                rootCanvas.enabled = false;
            }
        }

        private Text CreateLabel(Transform parent, string name, Vector2 pos, Vector2 size, int fontSize, FontStyle style)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text text = go.AddComponent<Text>();
            text.font = uiFont;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            return text;
        }

        private Button CreateButton(Transform parent, Vector2 pos)
        {
            GameObject go = new GameObject("CloseButton");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(140f, 40f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.3f, 0.45f, 0.65f, 1f);
            Button button = go.AddComponent<Button>();
            button.targetGraphic = img;

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(go.transform, false);
            RectTransform labelRt = labelGo.AddComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            Text label = labelGo.AddComponent<Text>();
            label.font = uiFont;
            label.fontSize = 18;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            return button;
        }
    }
}
