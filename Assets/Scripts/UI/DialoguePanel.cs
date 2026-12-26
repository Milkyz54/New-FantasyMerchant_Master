using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Modal dialogue popup used by <c>TalkInteraction</c> + Heart Event flow.
    /// Two display modes share the same panel skin:
    ///   • <see cref="ShowDialogue"/> — single line, plain header.
    ///   • <see cref="ShowHeartEvent"/> — pink banner "Heart Event N" + multi-line body.
    ///
    /// Self-bootstraps a DontDestroyOnLoad host (no scene wiring needed) and
    /// closes on ESC, the X button, or by calling <see cref="Close"/>.
    /// <see cref="IsOpen"/> is exposed so other interactions can avoid stacking
    /// menus on top of an open dialogue (e.g. GiftInteraction polls this before
    /// opening its own menu).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DialoguePanel : MonoBehaviour
    {
        private const string HostObjectName = "__DialoguePanelHost";

        private static DialoguePanel _instance;
        public static DialoguePanel Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = UnityEngine.Object.FindFirstObjectByType<DialoguePanel>(FindObjectsInactive.Include);
                }
                return _instance;
            }
            private set { _instance = value; }
        }

        public bool IsOpen { get; private set; }

        [SerializeField] private Vector2 panelSize = new Vector2(620f, 360f);

        private Canvas canvas;
        private RectTransform panelRt;
        private GameObject backdrop;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI bodyText;
        private GameObject bannerGo;
        private TextMeshProUGUI bannerText;
        private TMP_FontAsset fontAsset;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<DialoguePanel>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;

            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

            BuildUi();
            SetVisible(false);
        }

        private void Update()
        {
            if (!IsOpen)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Close();
            }
        }

        // ===== Public API =====

        public void ShowDialogue(string npcName, string line)
        {
            if (titleText != null)
            {
                titleText.text = string.IsNullOrWhiteSpace(npcName) ? "?" : npcName;
            }

            if (bodyText != null)
            {
                bodyText.text = string.IsNullOrWhiteSpace(line) ? "..." : line;
            }

            if (bannerGo != null)
            {
                bannerGo.SetActive(false);
            }

            SetVisible(true);
            Sounds.SpokenWords.Say(bodyText, npcName);
        }

        public void ShowHeartEvent(string npcName, string[] lines, int milestone)
        {
            if (titleText != null)
            {
                titleText.text = string.IsNullOrWhiteSpace(npcName) ? "?" : npcName;
            }

            if (bodyText != null)
            {
                if (lines == null || lines.Length == 0)
                {
                    bodyText.text = "...";
                }
                else
                {
                    bodyText.text = string.Join("\n\n", lines);
                }
            }

            if (bannerGo != null)
            {
                bannerGo.SetActive(true);
                if (bannerText != null)
                {
                    bannerText.text = "Heart Event  " + Mathf.Max(0, milestone) + " hearts";
                }
            }

            SetVisible(true);
            Sounds.SpokenWords.Say(bodyText, npcName);
        }

        public void Close()
        {
            SetVisible(false);
        }

        // ===== UI construction =====

        private void BuildUi()
        {
            EnsureEventSystem();

            GameObject canvasGo = new GameObject("DialogueCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 30;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            // Backdrop click does NOT close — must use X or ESC.
            backdrop = new GameObject("Backdrop");
            backdrop.transform.SetParent(canvasGo.transform, false);
            RectTransform backdropRt = backdrop.AddComponent<RectTransform>();
            backdropRt.anchorMin = Vector2.zero;
            backdropRt.anchorMax = Vector2.one;
            backdropRt.offsetMin = Vector2.zero;
            backdropRt.offsetMax = Vector2.zero;
            Image backdropImg = backdrop.AddComponent<Image>();
            backdropImg.color = new Color(0f, 0f, 0f, 0.45f);
            backdropImg.raycastTarget = true;

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = panelSize;
            panelRt.anchoredPosition = Vector2.zero;
            Image bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.07f, 0.07f, 0.11f, 0.98f);

            BuildBanner(panelGo.transform);
            titleText = CreateLabel(panelGo.transform, "?",
                new Vector2(0f, panelSize.y / 2f - 70f),
                new Vector2(panelSize.x - 80f, 36f),
                22, FontStyles.Bold,
                new Color(1f, 0.94f, 0.6f, 1f),
                TextAlignmentOptions.Center);

            bodyText = CreateLabel(panelGo.transform, "...",
                new Vector2(0f, -10f),
                new Vector2(panelSize.x - 60f, panelSize.y - 180f),
                17, FontStyles.Normal,
                new Color(0.95f, 0.95f, 0.95f, 1f),
                TextAlignmentOptions.Top);
            bodyText.enableWordWrapping = true;
            bodyText.overflowMode = TextOverflowModes.Overflow;

            BuildCloseButton(panelGo.transform);
            BuildContinueButton(panelGo.transform);
        }

        private void BuildBanner(Transform parent)
        {
            bannerGo = new GameObject("Banner");
            bannerGo.transform.SetParent(parent, false);
            RectTransform rt = bannerGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(panelSize.x - 28f, 32f);
            rt.anchoredPosition = new Vector2(0f, panelSize.y / 2f - 26f);
            Image img = bannerGo.AddComponent<Image>();
            img.color = new Color(0.95f, 0.40f, 0.62f, 1f);

            GameObject txtGo = new GameObject("Text");
            txtGo.transform.SetParent(bannerGo.transform, false);
            RectTransform txtRt = txtGo.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;
            bannerText = txtGo.AddComponent<TextMeshProUGUI>();
            ApplyFont(bannerText);
            bannerText.fontSize = 16;
            bannerText.fontStyle = FontStyles.Bold;
            bannerText.alignment = TextAlignmentOptions.Center;
            bannerText.color = Color.white;
            bannerText.text = "Heart Event";

            bannerGo.SetActive(false);
        }

        private void BuildContinueButton(Transform parent)
        {
            GameObject btnGo = new GameObject("ContinueButton");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(160f, 38f);
            rt.anchoredPosition = new Vector2(0f, -panelSize.y / 2f + 30f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.32f, 0.52f, 0.72f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(Close);

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            TextMeshProUGUI txt = labelGo.AddComponent<TextMeshProUGUI>();
            ApplyFont(txt);
            txt.fontSize = 15;
            txt.alignment = TextAlignmentOptions.Center;
            txt.color = Color.white;
            txt.text = "Continue (ESC)";
        }

        private void BuildCloseButton(Transform parent)
        {
            GameObject btnGo = new GameObject("CloseButton");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(32f, 32f);
            rt.anchoredPosition = new Vector2(-8f, -8f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.60f, 0.12f, 0.18f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(Close);

            GameObject xGo = new GameObject("X");
            xGo.transform.SetParent(btnGo.transform, false);
            RectTransform xRt = xGo.AddComponent<RectTransform>();
            xRt.anchorMin = Vector2.zero;
            xRt.anchorMax = Vector2.one;
            xRt.offsetMin = Vector2.zero;
            xRt.offsetMax = Vector2.zero;
            TextMeshProUGUI xTxt = xGo.AddComponent<TextMeshProUGUI>();
            ApplyFont(xTxt);
            xTxt.fontSize = 18;
            xTxt.alignment = TextAlignmentOptions.Center;
            xTxt.color = Color.white;
            xTxt.text = "X";
        }

        private TextMeshProUGUI CreateLabel(Transform parent, string text, Vector2 anchoredPos, Vector2 size,
            int fontSize, FontStyles style, Color color, TextAlignmentOptions anchor)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            ApplyFont(t);
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.alignment = anchor;
            t.color = color;
            t.text = text ?? string.Empty;
            t.raycastTarget = false;
            return t;
        }

        private void ApplyFont(TextMeshProUGUI tmp)
        {
            if (tmp != null && fontAsset != null)
            {
                tmp.font = fontAsset;
            }
        }

        private void SetVisible(bool v)
        {
            if (!v && IsOpen)
            {
                NpcSocialInteractWanderPauseBridge.OnDialogueClosed();
            }

            IsOpen = v;
            if (canvas != null)
            {
                canvas.gameObject.SetActive(v);
            }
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
