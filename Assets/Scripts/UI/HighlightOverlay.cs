using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// §P2-A — a hint in a box at the foot of the screen, with an optional spotlight ring. It leaves by itself after a while, and a
    /// button ends all hints (owner, 2026-12-25).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HighlightOverlay : MonoBehaviour
    {
        private const int OverlaySortingOrder = 32060;
        private const float Wide = 780f, Edge = 28f, ButtonWide = 190f, ButtonHigh = 46f, Gap = 14f, LeastHigh = 140f, FadeSeconds = 0.35f;

        private Canvas rootCanvas;
        private Image dimImage;
        private Image spotlightImage;
        private Text messageText;
        private Button actionButton;
        private Button skipButton;
        private Text actionLabel;
        private RectTransform panelRt;
        private CanvasGroup fade;
        private System.Action onActionClicked;
        private System.Action onSkipClicked;
        private System.Action onRead;
        private float secondsLeft;

        public bool IsVisible => rootCanvas != null && rootCanvas.enabled;

        public void EnsureBuilt(Transform host)
        {
            if (rootCanvas != null)
            {
                return;
            }

            GameObject canvasGo = new GameObject("CoachMarkHighlightCanvas");
            canvasGo.transform.SetParent(host, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlaySortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();
            fade = canvasGo.AddComponent<CanvasGroup>();

            GameObject dimGo = new GameObject("Dimmer");
            dimGo.transform.SetParent(canvasGo.transform, false);
            RectTransform dimRt = dimGo.AddComponent<RectTransform>();
            dimRt.anchorMin = Vector2.zero;
            dimRt.anchorMax = Vector2.one;
            dimRt.offsetMin = Vector2.zero;
            dimRt.offsetMax = Vector2.zero;
            dimImage = dimGo.AddComponent<Image>();
            dimImage.color = new Color(0f, 0f, 0f, 0.72f);
            dimImage.raycastTarget = true;

            GameObject spotGo = new GameObject("Spotlight");
            spotGo.transform.SetParent(canvasGo.transform, false);
            RectTransform spotRt = spotGo.AddComponent<RectTransform>();
            spotRt.sizeDelta = new Vector2(96f, 96f);
            spotlightImage = spotGo.AddComponent<Image>();
            spotlightImage.color = new Color(1f, 0.92f, 0.35f, 0.35f);
            spotlightImage.raycastTarget = false;

            Image panel = PixelUi.Frame(canvasGo.transform, "TooltipPanel", PixelUi.Skin.Window);
            panel.raycastTarget = true;
            panelRt = panel.rectTransform;
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0f);
            panelRt.anchoredPosition = new Vector2(0f, 48f);

            messageText = PixelUi.Label(panel.transform, "Message", string.Empty, PixelUi.BodyText, PixelUi.Ink, TextAnchor.UpperLeft);
            messageText.supportRichText = false;
            RectTransform msgRt = messageText.rectTransform;
            msgRt.anchorMin = new Vector2(0f, 1f);
            msgRt.anchorMax = Vector2.one;
            msgRt.pivot = new Vector2(0.5f, 1f);
            msgRt.anchoredPosition = new Vector2(0f, -Edge);
            msgRt.sizeDelta = new Vector2(-Edge * 2f, 0f);

            actionButton = MakeButton(panel.transform, "ActionButton", PixelUi.Skin.Green);
            actionLabel = actionButton.GetComponentInChildren<Text>();
            actionButton.onClick.AddListener(() => onActionClicked?.Invoke());
            skipButton = MakeButton(panel.transform, "SkipButton", PixelUi.Skin.Wood);
            skipButton.GetComponentInChildren<Text>().text = "Skip tutorial";
            skipButton.onClick.AddListener(() => onSkipClicked?.Invoke());
            Arrange();

            HideImmediate();
        }

        public void Present(
            string message,
            string actionLabelText,
            bool showSpotlight,
            Vector2? screenPoint,
            System.Action onAction,
            bool showActionButton,
            System.Action onSkip = null,
            float seconds = 0f,
            System.Action onTimeRead = null)
        {
            onActionClicked = onAction;
            onSkipClicked = onSkip;
            onRead = onTimeRead;
            secondsLeft = seconds;
            fade.alpha = 1f;
            messageText.text = message ?? string.Empty;
            actionLabel.text = actionLabelText ?? "Next";
            actionButton.gameObject.SetActive(showActionButton);
            skipButton.gameObject.SetActive(onSkip != null);
            dimImage.raycastTarget = false;

            if (showSpotlight && screenPoint.HasValue)
            {
                spotlightImage.gameObject.SetActive(true);
                RectTransform spotRt = spotlightImage.rectTransform;
                spotRt.position = screenPoint.Value;
            }
            else
            {
                spotlightImage.gameObject.SetActive(false);
            }

            rootCanvas.enabled = true;
            Arrange();
        }

        /// <summary>Counts down in game time, so a paused game or a story scene does not use up the hint.</summary>
        private void Update()
        {
            if (!IsVisible || secondsLeft <= 0f)
            {
                return;
            }

            secondsLeft -= Time.deltaTime;
            fade.alpha = Mathf.Clamp01(secondsLeft / FadeSeconds);
            if (secondsLeft > 0f)
            {
                return;
            }

            System.Action read = onRead;
            HideImmediate();
            read?.Invoke();
        }

        private void LateUpdate()
        {
            if (IsVisible)
            {
                Arrange();
            }
        }

        // The box is as high as its words need, with the buttons in a row below them.
        private void Arrange()
        {
            bool buttons = actionButton.gameObject.activeSelf || skipButton.gameObject.activeSelf;
            panelRt.sizeDelta = new Vector2(Wide, panelRt.sizeDelta.y);
            float words = Mathf.Ceil(LanguageText.High(messageText));
            messageText.rectTransform.sizeDelta = new Vector2(-Edge * 2f, words);
            float high = Mathf.Max(LeastHigh, Edge + words + (buttons ? Gap + ButtonHigh : 0f) + Edge);
            if (!Mathf.Approximately(panelRt.sizeDelta.y, high))
            {
                panelRt.sizeDelta = new Vector2(Wide, high);
            }

            float right = -Edge;
            if (actionButton.gameObject.activeSelf)
            {
                ((RectTransform)actionButton.transform).anchoredPosition = new Vector2(right, Edge);
                right -= ButtonWide + Gap;
            }

            ((RectTransform)skipButton.transform).anchoredPosition = new Vector2(right, Edge);
        }

        public void HideImmediate()
        {
            onActionClicked = null;
            onSkipClicked = null;
            onRead = null;
            secondsLeft = 0f;
            if (spotlightImage != null)
            {
                spotlightImage.gameObject.SetActive(false);
            }

            if (rootCanvas != null)
            {
                rootCanvas.enabled = false;
            }
        }

        private static Button MakeButton(Transform parent, string name, PixelUi.Skin skin)
        {
            Button button = PixelUi.Press(parent, name, string.Empty, skin);
            var rt = (RectTransform)button.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0f);
            rt.sizeDelta = new Vector2(ButtonWide, ButtonHigh);
            return button;
        }
    }
}
