using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-C §OB3 — modal when <see cref="GamePhaseManager"/> advances phase.</summary>
    [DisallowMultipleComponent]
    public sealed class PhaseUnlockPopup : MonoBehaviour
    {
        private const string HostObjectName = "__PhaseUnlockPopupHost";
        private const int OverlaySortingOrder = 32120;

        private static PhaseUnlockPopup s_instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Text titleText;
        private Text bodyText;
        private Font uiFont;
        private GamePhase m_presentedPhase = GamePhase.Phase1;

        public static bool IsVisible =>
            s_instance != null && s_instance.panelRt != null && s_instance.panelRt.gameObject.activeSelf;

        public static void Show(GamePhase phase)
        {
            if (!Application.isPlaying || phase <= GamePhase.Phase1)
            {
                return;
            }

            EnsureInstance();
            s_instance.Present(phase);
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
            host.AddComponent<PhaseUnlockPopup>();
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
            GameObject canvasGo = new GameObject("PhaseUnlockPopupCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = OverlaySortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(520f, 300f);
            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.1f, 0.12f, 0.2f, 0.98f);

            titleText = CreateLabel(panelGo.transform, "Title", new Vector2(0f, 88f), new Vector2(480f, 40f), 24, FontStyle.Bold);
            bodyText = CreateLabel(panelGo.transform, "Body", new Vector2(0f, -10f), new Vector2(480f, 140f), 18, FontStyle.Normal);
            bodyText.alignment = TextAnchor.UpperLeft;

            Button closeBtn = CreateButton(panelGo.transform, new Vector2(0f, -108f));
            Text closeLabel = closeBtn.GetComponentInChildren<Text>();
            closeLabel.text = "Continue";
            closeBtn.onClick.AddListener(HideImmediate);
        }

        private void Present(GamePhase phase)
        {
            m_presentedPhase = phase;
            titleText.text = PhaseUnlockPopupCopyRules.GetTitle(phase);
            bodyText.text = PhaseUnlockPopupCopyRules.GetBody(phase);
            panelRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;
        }

        private void HideImmediate()
        {
            if (m_presentedPhase > GamePhase.Phase1)
            {
                OnboardingSaveBridge.CompleteStep(PhaseUnlockPopupShowRules.StepId(m_presentedPhase));
            }

            if (panelRt != null)
            {
                panelRt.gameObject.SetActive(false);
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
            text.color = Color.white;
            text.supportRichText = true;
            return text;
        }

        private static Button CreateButton(Transform parent, Vector2 pos)
        {
            GameObject go = new GameObject("ContinueButton");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(160f, 44f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.35f, 0.55f, 0.95f, 1f);
            Button btn = go.AddComponent<Button>();
            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(go.transform, false);
            RectTransform labelRt = labelGo.AddComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = labelRt.offsetMax = Vector2.zero;
            Text label = labelGo.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 20;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleCenter;
            return btn;
        }
    }
}
