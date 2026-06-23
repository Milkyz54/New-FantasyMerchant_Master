using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§OB1 — first-run welcome (once per profile via <see cref="OnboardingSaveBridge"/>).</summary>
    [DisallowMultipleComponent]
    public sealed class WelcomeModal : MonoBehaviour
    {
        private const string HostObjectName = "__WelcomeModalHost";
        private const int OverlaySortingOrder = 32050;

        private static WelcomeModal s_instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Text titleText;
        private Text messageText;
        private Button primaryButton;

        public static bool IsVisible =>
            s_instance != null && s_instance.panelRt != null && s_instance.panelRt.gameObject.activeSelf;

        public static void Show()
        {
            if (!Application.isPlaying || !OnboardingSaveBridge.ShouldShowWelcomeModal())
            {
                return;
            }

            EnsureInstance();
            s_instance.Present();
        }

        public static void Hide()
        {
            s_instance?.HideImmediate();
        }

        private static void EnsureInstance()
        {
            if (s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<WelcomeModal>();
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
            Font uiFont = Font.CreateDynamicFontFromOSFont("Arial", 20)
                ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject canvasGo = new GameObject("WelcomeModalCanvas");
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
            dimImg.color = new Color(0f, 0f, 0f, 0.65f);
            dimImg.raycastTarget = true;

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(560f, 360f);
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.1f, 0.12f, 0.18f, 0.98f);

            titleText = CreateLabel(panelGo.transform, uiFont, new Vector2(0f, 110f), new Vector2(520f, 40f), 26, FontStyle.Bold);
            messageText = CreateLabel(panelGo.transform, uiFont, new Vector2(0f, 20f), new Vector2(520f, 120f), 18, FontStyle.Normal);
            messageText.alignment = TextAnchor.UpperCenter;

            primaryButton = CreateButton(panelGo.transform, uiFont, new Vector2(0f, -120f));
            Text primaryLabel = primaryButton.GetComponentInChildren<Text>();
            primaryLabel.text = OnboardingWelcomeCopyRules.PrimaryLabel;
            primaryButton.onClick.AddListener(OnPrimaryClicked);
        }

        private void Present()
        {
            titleText.text = OnboardingWelcomeCopyRules.Title;
            messageText.text = OnboardingWelcomeCopyRules.Body;
            panelRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;
        }

        private void OnPrimaryClicked()
        {
            OnboardingSaveBridge.MarkWelcomeSeen();
            HideImmediate();
            CoachMarkRuntimeBridge.ScheduleShowIfNeeded();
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

        private static Text CreateLabel(
            Transform parent,
            Font font,
            Vector2 pos,
            Vector2 size,
            int fontSize,
            FontStyle style)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = Color.white;
            text.supportRichText = true;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button CreateButton(Transform parent, Font font, Vector2 pos)
        {
            GameObject go = new GameObject("PrimaryButton");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(220f, 48f);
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
            label.font = font;
            label.fontSize = 20;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            return button;
        }
    }
}
