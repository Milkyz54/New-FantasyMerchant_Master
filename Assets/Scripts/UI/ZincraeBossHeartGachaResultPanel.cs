using FantasyMerchant.Hero;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Popup after Zincrae BossHeart gacha unlock (§HS11).</summary>
    [DisallowMultipleComponent]
    public sealed class ZincraeBossHeartGachaResultPanel : MonoBehaviour
    {
        private const string HostObjectName = "__ZincraeBossHeartGachaResultPanelHost";
        private const int OverlayCanvasSortingOrder = 30530;

        private static ZincraeBossHeartGachaResultPanel instance;

        private Canvas rootCanvas;
        private GameObject dimRoot;
        private GameObject panelRoot;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI bodyText;
        private TMP_FontAsset fontAsset;

        public static void ShowUnlock(string heroId, string grade, string detailMessage)
        {
            EnsureInstance();
            if (instance == null)
            {
                return;
            }

            instance.PresentSuccess(heroId, grade, detailMessage);
        }

        public static void ShowFailure(string message)
        {
            EnsureInstance();
            if (instance == null)
            {
                return;
            }

            instance.PresentFailure(message);
        }

        public static void ShowRollsExhausted(string message)
        {
            EnsureInstance();
            if (instance == null)
            {
                return;
            }

            instance.PresentRollsExhausted(message);
        }

        public static void ShowInfo(string title, string message)
        {
            EnsureInstance();
            if (instance == null)
            {
                return;
            }

            instance.PresentInfo(title, message);
        }

        private static void EnsureInstance()
        {
            if (instance != null)
            {
                return;
            }

            if (!Application.isPlaying)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            instance = host.AddComponent<ZincraeBossHeartGachaResultPanel>();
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
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            BuildUi();
            Hide();
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void PresentSuccess(string heroId, string grade, string detailMessage)
        {
            if (panelRoot == null)
            {
                return;
            }

            string name = ResolveHeroName(heroId);
            titleText.text = "Hero Unlocked!";
            bodyText.text = name + " (" + heroId + ")"
                + (string.IsNullOrWhiteSpace(grade) ? string.Empty : "\nGrade: " + grade)
                + "\n\nPress J to swap heroes."
                + (string.IsNullOrWhiteSpace(detailMessage) ? string.Empty : "\n\n" + detailMessage);
            ShowPanel();
        }

        private void PresentFailure(string message)
        {
            if (panelRoot == null)
            {
                return;
            }

            titleText.text = "Summon Failed";
            bodyText.text = string.IsNullOrWhiteSpace(message)
                ? "The hero summon failed. BossHeart was consumed."
                : message;
            ShowPanel();
        }

        private void PresentRollsExhausted(string message)
        {
            if (panelRoot == null)
            {
                return;
            }

            titleText.text = "No Rolls Left";
            bodyText.text = string.IsNullOrWhiteSpace(message)
                ? "You used all BossHeart rolls for this Zincrae visit.\nCome back another night."
                : message + "\n\nCome back when Zincrae visits again.";
            ShowPanel();
        }

        private void PresentInfo(string title, string message)
        {
            if (panelRoot == null)
            {
                return;
            }

            titleText.text = string.IsNullOrWhiteSpace(title) ? "Notice" : title;
            bodyText.text = message ?? string.Empty;
            ShowPanel();
        }

        private void ShowPanel()
        {
            if (rootCanvas != null)
            {
                rootCanvas.enabled = true;
            }

            if (dimRoot != null)
            {
                dimRoot.SetActive(true);
            }

            panelRoot.SetActive(true);
        }

        private static string ResolveHeroName(string heroId)
        {
            HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
            if (roster?.heroes == null || string.IsNullOrWhiteSpace(heroId))
            {
                return heroId ?? string.Empty;
            }

            for (int i = 0; i < roster.heroes.Length; i++)
            {
                HeroRosterEntryJson entry = roster.heroes[i];
                if (entry != null
                    && string.Equals(entry.id, heroId.Trim(), System.StringComparison.Ordinal))
                {
                    return string.IsNullOrWhiteSpace(entry.name) ? heroId : entry.name;
                }
            }

            return heroId;
        }

        public static bool IsShown => instance != null && instance.panelRoot != null && instance.panelRoot.activeInHierarchy;

        public static void DismissIfVisible()
        {
            instance?.Hide();
        }

        private void Hide()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }

            if (dimRoot != null)
            {
                dimRoot.SetActive(false);
            }

            if (rootCanvas != null)
            {
                rootCanvas.enabled = false;
            }
        }

        private void BuildUi()
        {
            rootCanvas = gameObject.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlayCanvasSortingOrder;
            gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            gameObject.AddComponent<GraphicRaycaster>();

            dimRoot = new GameObject("Dim");
            dimRoot.transform.SetParent(transform, false);
            RectTransform dimRt = dimRoot.AddComponent<RectTransform>();
            dimRt.anchorMin = Vector2.zero;
            dimRt.anchorMax = Vector2.one;
            dimRt.offsetMin = Vector2.zero;
            dimRt.offsetMax = Vector2.zero;
            Image dimImg = dimRoot.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0.55f);
            dimImg.raycastTarget = false;

            panelRoot = new GameObject("Panel");
            panelRoot.transform.SetParent(transform, false);
            RectTransform panelRt = panelRoot.AddComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.5f, 1f);
            panelRt.anchorMax = new Vector2(0.5f, 1f);
            panelRt.pivot = new Vector2(0.5f, 1f);
            panelRt.anchoredPosition = new Vector2(0f, -24f);
            panelRt.sizeDelta = new Vector2(420f, 220f);
            Image panelBg = panelRoot.AddComponent<Image>();
            panelBg.color = new Color(0.12f, 0.1f, 0.16f, 0.96f);
            panelBg.raycastTarget = false;

            titleText = CreateTmp(panelRoot.transform, "Title", new Vector2(0f, 72f), 22, FontStyles.Bold);
            bodyText = CreateTmp(panelRoot.transform, "Body", new Vector2(0f, -8f), 16, FontStyles.Normal);
            bodyText.alignment = TextAlignmentOptions.Center;

            GameObject okGo = new GameObject("OkButton");
            okGo.transform.SetParent(panelRoot.transform, false);
            RectTransform okRt = okGo.AddComponent<RectTransform>();
            okRt.anchorMin = new Vector2(0.5f, 0f);
            okRt.anchorMax = new Vector2(0.5f, 0f);
            okRt.anchoredPosition = new Vector2(0f, -82f);
            okRt.sizeDelta = new Vector2(140f, 36f);
            Image okImg = okGo.AddComponent<Image>();
            okImg.color = new Color(0.45f, 0.22f, 0.35f, 1f);
            Button okBtn = okGo.AddComponent<Button>();
            okBtn.onClick.AddListener(Hide);

            TextMeshProUGUI okLabel = CreateTmp(okGo.transform, "Label", Vector2.zero, 16, FontStyles.Bold);
            okLabel.text = "OK";
            RectTransform okLabelRt = okLabel.rectTransform;
            okLabelRt.anchorMin = Vector2.zero;
            okLabelRt.anchorMax = Vector2.one;
            okLabelRt.offsetMin = Vector2.zero;
            okLabelRt.offsetMax = Vector2.zero;
        }

        private TextMeshProUGUI CreateTmp(
            Transform parent,
            string name,
            Vector2 anchoredPos,
            float fontSize,
            FontStyles style)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(380f, 120f);
            rt.anchoredPosition = anchoredPos;
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            if (fontAsset != null)
            {
                tmp.font = fontAsset;
            }

            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return tmp;
        }
    }
}
