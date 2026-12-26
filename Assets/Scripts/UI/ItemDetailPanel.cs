using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Item detail popup — left-click row/slot · X / ESC close. Hero-bag RMB routing: §FPF-2 <see cref="HeroBagRmbPriorityBridge"/>.</summary>
    [DisallowMultipleComponent]
    public sealed class ItemDetailPanel : MonoBehaviour
    {
        public static ItemDetailPanel Instance { get; private set; }

        private const string HostObjectName = "__ItemDetailPanelHost";
        private const int OverlayCanvasSortingOrder = short.MaxValue - 11;

        private Canvas rootCanvas;
        private TMP_FontAsset fontAsset;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI bodyText;
        private ItemCardPage card;
        private bool panelOpen;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<ItemDetailPanel>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<ItemDetailPanel>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            BuildPanel();
            SetPanelOpen(false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (panelOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                Close();
            }
        }

        public void ShowItem(string itemId, int quantity, int upgradeTier = -1)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            if (titleText != null)
            {
                titleText.text = ItemDetailPanelUiRules.FormatTitle(itemId, upgradeTier);
            }

            if (bodyText != null)
            {
                bodyText.text = ItemDetailPanelUiRules.FormatBody(itemId, quantity, upgradeTier);
            }

            SetPanelOpen(true);
            if (card != null)
            {
                card.Show(itemId, titleText.text, bodyText.text);
            }
        }

        public void Close()
        {
            SetPanelOpen(false);
        }

        private void SetPanelOpen(bool open)
        {
            panelOpen = open;
            if (rootCanvas != null)
            {
                rootCanvas.enabled = open;
            }
        }

        private void BuildPanel()
        {
            rootCanvas = gameObject.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlayCanvasSortingOrder;
            gameObject.AddComponent<GraphicRaycaster>();
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(transform, false);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = ItemDetailPanelLayoutRules.AnchorMin;
            prt.anchorMax = ItemDetailPanelLayoutRules.AnchorMax;
            prt.pivot = ItemDetailPanelLayoutRules.Pivot;
            prt.anchoredPosition = ItemDetailPanelLayoutRules.AnchoredPosition;
            prt.sizeDelta = ItemDetailPanelLayoutRules.PanelSize;
            panel.GetComponent<Image>().color = new Color(0.96f, 0.97f, 1f, 0.98f);

            GameObject header = new GameObject("Header", typeof(RectTransform));
            header.transform.SetParent(panel.transform, false);
            RectTransform hrt = header.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0f, 1f);
            hrt.anchorMax = new Vector2(1f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.sizeDelta = new Vector2(0f, 48f);

            GameObject titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGo.transform.SetParent(header.transform, false);
            RectTransform titleRt = titleGo.GetComponent<RectTransform>();
            titleRt.anchorMin = Vector2.zero;
            titleRt.anchorMax = Vector2.one;
            titleRt.offsetMin = new Vector2(16f, 0f);
            titleRt.offsetMax = new Vector2(-56f, 0f);
            titleText = titleGo.GetComponent<TextMeshProUGUI>();
            titleText.fontSize = 22f;
            titleText.fontStyle = FontStyles.Bold;
            titleText.alignment = TextAlignmentOptions.MidlineLeft;
            titleText.color = Color.black;
            ApplyFont(titleText);

            AddCloseButton(header.transform);

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
            bodyGo.transform.SetParent(panel.transform, false);
            RectTransform bodyRt = bodyGo.GetComponent<RectTransform>();
            bodyRt.anchorMin = Vector2.zero;
            bodyRt.anchorMax = Vector2.one;
            bodyRt.offsetMin = new Vector2(16f, 16f);
            bodyRt.offsetMax = new Vector2(-16f, -52f);
            bodyText = bodyGo.GetComponent<TextMeshProUGUI>();
            bodyText.fontSize = ItemDetailPanelLayoutRules.BodyFontSize;
            bodyText.alignment = TextAlignmentOptions.TopLeft;
            bodyText.enableWordWrapping = true;
            bodyText.overflowMode = TextOverflowModes.Overflow;
            bodyText.color = new Color(0.2f, 0.2f, 0.24f, 1f);
            ApplyFont(bodyText);

            card = ItemCardPage.Hang(prt, Close);
        }

        private void AddCloseButton(Transform headerRoot)
        {
            GameObject btnGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(headerRoot, false);
            RectTransform rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(44f, 40f);
            rt.anchoredPosition = new Vector2(-8f, -4f);
            btnGo.GetComponent<Image>().color = new Color(0.85f, 0.91f, 1f, 1f);
            btnGo.GetComponent<Button>().onClick.AddListener(Close);

            GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = labelGo.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = labelGo.GetComponent<TextMeshProUGUI>();
            tmp.text = "X";
            tmp.fontSize = 26f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.black;
            ApplyFont(tmp);
        }

        private void ApplyFont(TextMeshProUGUI tmp)
        {
            if (fontAsset != null && tmp != null)
            {
                tmp.font = fontAsset;
            }
        }
    }
}
