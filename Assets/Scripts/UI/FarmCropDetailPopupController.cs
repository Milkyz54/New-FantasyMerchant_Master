using FantasyMerchant.Farm;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Readable popup for crop detail on farm tile LMB (§farm crop detail).</summary>
    [DisallowMultipleComponent]
    public sealed class FarmCropDetailPopupController : MonoBehaviour
    {
        private const string HostObjectName = "__FarmCropDetailPopupHost";

        private static FarmCropDetailPopupController s_instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Text titleText;
        private Text bodyText;
        private Button closeButton;
        private Font uiFont;

        public static bool IsVisible =>
            s_instance != null && s_instance.panelRt != null && s_instance.panelRt.gameObject.activeSelf;

        public static void Show(FarmCropDetailSnapshot snap)
        {
            if (!Application.isPlaying || !FarmCropDetailFormatRules.TryFormatPopup(snap, out string title, out string body))
            {
                return;
            }

            EnsureInstance();
            s_instance.Present(title, body);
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
            host.AddComponent<FarmCropDetailPopupController>();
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
            GameObject canvasGo = new GameObject("FarmCropDetailPopupCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = FarmCropDetailPopupLayoutRules.OverlaySortingOrder;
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
            dimImg.color = FarmCropDetailPopupLayoutRules.DimmerColor;
            dimImg.raycastTarget = true;
            Button dimBtn = dimGo.AddComponent<Button>();
            dimBtn.transition = Selectable.Transition.None;
            dimBtn.onClick.AddListener(HideImmediate);

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = FarmCropDetailPopupLayoutRules.PanelSize;
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = FarmCropDetailPopupLayoutRules.PanelColor;
            panelBg.raycastTarget = true;

            titleText = CreateLabel(panelGo.transform, "Title", new Vector2(0f, 72f), new Vector2(440f, 40f), 22, FontStyle.Bold);
            bodyText = CreateLabel(panelGo.transform, "Body", new Vector2(0f, -8f), new Vector2(440f, 120f), 18, FontStyle.Normal);
            bodyText.alignment = TextAnchor.UpperCenter;

            closeButton = CreateButton(panelGo.transform, new Vector2(0f, -88f));
            Text closeLabel = closeButton.GetComponentInChildren<Text>();
            closeLabel.text = "Close";
            closeButton.onClick.AddListener(HideImmediate);
        }

        private void Present(string title, string body)
        {
            titleText.text = title ?? string.Empty;
            bodyText.text = body ?? string.Empty;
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
            text.verticalOverflow = VerticalWrapMode.Overflow;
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
            rt.sizeDelta = new Vector2(160f, 40f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.25f, 0.55f, 0.35f, 1f);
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
