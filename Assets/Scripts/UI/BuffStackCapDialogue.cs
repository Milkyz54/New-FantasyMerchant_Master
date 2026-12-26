using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§P3-C stack-cap popup when amusement building hits copy cap (Design §14).</summary>
    [DisallowMultipleComponent]
    public sealed class BuffStackCapDialogue : MonoBehaviour
    {
        private const string HostObjectName = "__BuffStackCapDialogueHost";
        private const int OverlaySortingOrder = 32755;

        private static BuffStackCapDialogue s_instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Text titleText;
        private Text summaryText;
        private Text heroLineText;
        private Button dismissButton;

        public static bool IsVisible =>
            s_instance != null && s_instance.panelRt != null && s_instance.panelRt.gameObject.activeSelf;

        public static void Show(string buildingId, int cap)
        {
            if (!Application.isPlaying || !BuffStackCapDialogueCopyRules.TryBuild(buildingId, cap, out _, out _, out _))
            {
                return;
            }

            EnsureInstance();
            s_instance.Present(buildingId, cap);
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

            EnsureInstance();
        }

        private static void EnsureInstance()
        {
            if (s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            s_instance = host.AddComponent<BuffStackCapDialogue>();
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

            GameObject canvasGo = new GameObject("BuffStackCapCanvas");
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
            dimImg.color = new Color(0f, 0f, 0f, 0.5f);
            dimImg.raycastTarget = true;

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(520f, 380f);
            panelGo.AddComponent<Image>().color = new Color(0.14f, 0.12f, 0.2f, 0.98f);

            titleText = CreateLabel(panelGo.transform, uiFont, new Vector2(0f, 130f), new Vector2(480f, 40f), 22, FontStyle.Bold);
            summaryText = CreateLabel(panelGo.transform, uiFont, new Vector2(0f, 20f), new Vector2(480f, 140f), 15, FontStyle.Normal);
            summaryText.alignment = TextAnchor.UpperLeft;
            heroLineText = CreateLabel(panelGo.transform, uiFont, new Vector2(0f, -90f), new Vector2(480f, 48f), 14, FontStyle.Italic);
            heroLineText.color = new Color(0.9f, 0.85f, 1f, 1f);

            dismissButton = CreateButton(panelGo.transform, uiFont, new Vector2(0f, -150f));
            dismissButton.GetComponentInChildren<Text>().text = "Great!";
            dismissButton.onClick.AddListener(HideImmediate);
        }

        private void Present(string buildingId, int cap)
        {
            if (!BuffStackCapDialogueCopyRules.TryBuild(buildingId, cap, out string title, out string summary, out string heroLine))
            {
                return;
            }

            titleText.text = title;
            summaryText.text = summary;
            heroLineText.text = $"Hero: \"{heroLine}\"";
            panelRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;
            Sounds.SpokenWords.Say(heroLineText);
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
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button CreateButton(Transform parent, Font font, Vector2 pos)
        {
            GameObject go = new GameObject("Dismiss");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(200f, 44f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.55f, 0.28f, 0.72f, 1f);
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
