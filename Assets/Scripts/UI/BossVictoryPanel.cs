using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§P3-B — victory screen + hero dialog line after boss defeat (Design §3.2).</summary>
    [DisallowMultipleComponent]
    public sealed class BossVictoryPanel : MonoBehaviour
    {
        private const string HostObjectName = "__BossVictoryPanelHost";

        private static BossVictoryPanel s_instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Text titleText;
        private Text rewardsText;
        private Text heroDialogText;
        private Button continueButton;

        public static bool IsVisible =>
            s_instance != null && s_instance.panelRt != null && s_instance.panelRt.gameObject.activeSelf;

        public static void Show(BossVictoryShowRequest request)
        {
            if (!Application.isPlaying || request == null)
            {
                return;
            }

            EnsureInstance();
            s_instance.Present(request);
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
            s_instance = host.AddComponent<BossVictoryPanel>();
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

            GameObject canvasGo = new GameObject("BossVictoryCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = BossVictoryPanelLayoutRules.OverlaySortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject dimGo = new GameObject("Dimmer");
            dimGo.transform.SetParent(canvasGo.transform, false);
            RectTransform dimRt = dimGo.AddComponent<RectTransform>();
            dimRt.anchorMin = Vector2.zero;
            dimRt.anchorMax = VectorOne();
            dimRt.offsetMin = Vector2.zero;
            dimRt.offsetMax = Vector2.zero;
            Image dimImg = dimGo.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, BossVictoryPanelLayoutRules.DimmerAlpha);
            dimImg.raycastTarget = true;

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = BossVictoryPanelLayoutRules.PanelSize;
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.12f, 0.14f, 0.2f, 0.98f);

            titleText = CreateLabel(panelGo.transform, uiFont, new Vector2(0f, 150f), new Vector2(480f, 44f), 24, FontStyle.Bold);
            rewardsText = CreateLabel(panelGo.transform, uiFont, new Vector2(0f, 40f), new Vector2(480f, 120f), 16, FontStyle.Normal);
            rewardsText.alignment = TextAnchor.UpperLeft;
            heroDialogText = CreateLabel(panelGo.transform, uiFont, new Vector2(0f, -70f), new Vector2(480f, 56f), 15, FontStyle.Italic);
            heroDialogText.color = new Color(0.85f, 0.92f, 1f, 1f);

            continueButton = CreateButton(panelGo.transform, uiFont, new Vector2(0f, -150f));
            Text continueLabel = continueButton.GetComponentInChildren<Text>();
            continueLabel.text = "Continue";
            continueButton.onClick.AddListener(HideImmediate);
        }

        private static Vector2 VectorOne() => Vector2.one;

        private void Present(BossVictoryShowRequest request)
        {
            string bossTitle = BossVictoryHeroDialogRules.FormatBossTitle(request.BossId, request.Floor);
            titleText.text = $"Victory — {bossTitle}";

            var rewards = new System.Text.StringBuilder();
            rewards.AppendLine("Rewards");
            if (request.GoldReward > 0)
            {
                rewards.AppendLine($"  Gold +{request.GoldReward:N0}G");
            }

            if (request.HeartDropped)
            {
                rewards.AppendLine("  Boss Heart x1 (Lucky!)");
            }

            if (request.GoldReward <= 0 && !request.HeartDropped)
            {
                rewards.AppendLine("  Floor cleared — loot on the ground.");
            }

            rewardsText.text = rewards.ToString().TrimEnd();
            heroDialogText.text = $"Hero: \"{BossVictoryHeroDialogRules.PickLine(request.BossId)}\"";

            panelRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;
            Sounds.SpokenWords.Say(heroDialogText);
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
            GameObject go = new GameObject("ContinueButton");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(220f, 48f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.22f, 0.48f, 0.82f, 1f);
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
