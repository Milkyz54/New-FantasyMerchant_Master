using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — dim overlay + tooltip + optional spotlight ring.</summary>
    [DisallowMultipleComponent]
    public sealed class HighlightOverlay : MonoBehaviour
    {
        private const int OverlaySortingOrder = 32060;

        private Canvas rootCanvas;
        private Image dimImage;
        private Image spotlightImage;
        private Text messageText;
        private Button actionButton;
        private Text actionLabel;
        private System.Action onActionClicked;

        public bool IsVisible => rootCanvas != null && rootCanvas.enabled;

        public void EnsureBuilt(Transform host)
        {
            if (rootCanvas != null)
            {
                return;
            }

            Font uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18)
                ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject canvasGo = new GameObject("CoachMarkHighlightCanvas");
            canvasGo.transform.SetParent(host, false);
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

            GameObject panelGo = new GameObject("TooltipPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0f);
            panelRt.pivot = new Vector2(0.5f, 0f);
            panelRt.anchoredPosition = new Vector2(0f, 48f);
            panelRt.sizeDelta = new Vector2(780f, 220f);
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.1f, 0.14f, 0.2f, 0.96f);
            panelBg.raycastTarget = true;

            GameObject msgGo = new GameObject("Message");
            msgGo.transform.SetParent(panelGo.transform, false);
            RectTransform msgRt = msgGo.AddComponent<RectTransform>();
            msgRt.anchorMin = new Vector2(0f, 0.35f);
            msgRt.anchorMax = new Vector2(1f, 1f);
            msgRt.offsetMin = new Vector2(16f, 8f);
            msgRt.offsetMax = new Vector2(-16f, -8f);
            messageText = msgGo.AddComponent<Text>();
            messageText.font = uiFont;
            messageText.fontSize = 17;
            messageText.color = Color.white;
            messageText.alignment = TextAnchor.UpperLeft;
            messageText.horizontalOverflow = HorizontalWrapMode.Wrap;
            messageText.verticalOverflow = VerticalWrapMode.Overflow;
            messageText.supportRichText = false;

            actionButton = CreateButton(panelGo.transform, uiFont, new Vector2(0f, -52f));
            actionLabel = actionButton.GetComponentInChildren<Text>();
            actionButton.onClick.AddListener(OnActionClicked);

            HideImmediate();
        }

        public void Present(
            string message,
            string actionLabelText,
            bool showSpotlight,
            Vector2? screenPoint,
            System.Action onAction,
            bool showActionButton)
        {
            onActionClicked = onAction;
            messageText.text = message ?? string.Empty;
            actionLabel.text = actionLabelText ?? "Next";
            actionButton.gameObject.SetActive(showActionButton);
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
        }

        public void HideImmediate()
        {
            onActionClicked = null;
            if (spotlightImage != null)
            {
                spotlightImage.gameObject.SetActive(false);
            }

            if (rootCanvas != null)
            {
                rootCanvas.enabled = false;
            }
        }

        private void OnActionClicked()
        {
            onActionClicked?.Invoke();
        }

        private static Button CreateButton(Transform parent, Font font, Vector2 pos)
        {
            GameObject go = new GameObject("ActionButton");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(180f, 40f);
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
            label.fontSize = 18;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            return button;
        }
    }
}
