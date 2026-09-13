using System;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Blocking error modal with retry (Design §21.2 / §P1-C).</summary>
    [DisallowMultipleComponent]
    public sealed class ErrorModalController : MonoBehaviour
    {
        private const string HostObjectName = "__ErrorModalControllerHost";
        private const int OverlaySortingOrder = 32100;

        private static ErrorModalController instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Text titleText;
        private Text messageText;
        private Text tipText;
        private Button primaryButton;
        private Button secondaryButton;
        private Text primaryLabel;
        private Text secondaryLabel;
        private Font uiFont;
        private ErrorModalData activeData;

        public static bool IsVisible => instance != null && instance.panelRt != null && instance.panelRt.gameObject.activeSelf;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<ErrorModalController>();
        }

        public static void Show(ErrorModalData data)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            EnsureInstance();
            instance?.Present(data);
        }

        public static void Hide()
        {
            instance?.HideImmediate();
        }

        private static void EnsureInstance()
        {
            if (instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<ErrorModalController>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 20);
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            BuildUi();
            HideImmediate();
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("ErrorModalCanvas");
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
            dimImg.color = new Color(0f, 0f, 0f, 0.72f);
            dimImg.raycastTarget = true;

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(520f, 280f);
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.12f, 0.12f, 0.16f, 0.98f);
            panelBg.raycastTarget = true;

            titleText = CreateLabel(panelGo.transform, "Title", new Vector2(0f, 96f), new Vector2(480f, 36f), 24, FontStyle.Bold);
            messageText = CreateLabel(panelGo.transform, "Message", new Vector2(0f, 36f), new Vector2(480f, 72f), 18, FontStyle.Normal);
            messageText.alignment = TextAnchor.UpperCenter;
            tipText = CreateLabel(panelGo.transform, "Tip", new Vector2(0f, -24f), new Vector2(480f, 40f), 16, FontStyle.Italic);
            tipText.color = new Color(0.85f, 0.85f, 0.9f, 1f);

            primaryButton = CreateButton(panelGo.transform, "Primary", new Vector2(-90f, -88f), new Vector2(180f, 44f));
            primaryLabel = primaryButton.GetComponentInChildren<Text>();
            secondaryButton = CreateButton(panelGo.transform, "Secondary", new Vector2(110f, -88f), new Vector2(180f, 44f));
            secondaryLabel = secondaryButton.GetComponentInChildren<Text>();
        }

        private void Present(ErrorModalData data)
        {
            activeData = data;
            titleText.text = data.Title;
            messageText.text = data.Message;
            tipText.text = string.IsNullOrWhiteSpace(data.Tip) ? string.Empty : "💡 " + data.Tip;

            primaryLabel.text = data.PrimaryLabel;
            primaryButton.onClick.RemoveAllListeners();
            primaryButton.onClick.AddListener(OnPrimaryClicked);

            bool showSecondary = data.ShowSecondary && !string.IsNullOrWhiteSpace(data.SecondaryLabel);
            secondaryButton.gameObject.SetActive(showSecondary);
            if (showSecondary)
            {
                secondaryLabel.text = data.SecondaryLabel;
                secondaryButton.onClick.RemoveAllListeners();
                secondaryButton.onClick.AddListener(OnSecondaryClicked);
            }

            panelRt.gameObject.SetActive(true);
            if (rootCanvas != null)
            {
                rootCanvas.enabled = true;
            }
        }

        private void OnPrimaryClicked()
        {
            Action action = activeData.PrimaryAction;
            HideImmediate();
            action?.Invoke();
        }

        private void OnSecondaryClicked()
        {
            Action action = activeData.SecondaryAction;
            HideImmediate();
            action?.Invoke();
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
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text txt = go.AddComponent<Text>();
            txt.font = uiFont;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;
            return txt;
        }

        private Button CreateButton(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.25f, 0.45f, 0.85f, 1f);
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            GameObject labelGo = new GameObject("Label", typeof(RectTransform));
            labelGo.transform.SetParent(go.transform, false);
            RectTransform labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            Text label = labelGo.AddComponent<Text>();
            label.font = uiFont;
            label.fontSize = 18;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
            return btn;
        }
    }
}
