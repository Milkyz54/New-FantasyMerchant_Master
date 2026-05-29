using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>3s success/failure toast for all crafting-station actions (§WC-B).</summary>
    [DisallowMultipleComponent]
    public sealed class CraftStationResultToastBridge : MonoBehaviour
    {
        private const string HostObjectName = "__CraftStationResultToastHost";
        private const float ToastDurationSeconds = 3f;

        private static CraftStationResultToastBridge instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Image panelBg;
        private Text messageText;
        private Font uiFont;
        private Coroutine hideRoutine;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<CraftStationResultToastBridge>();
        }

        public static void ShowSuccess(string message)
        {
            Show(message, true);
        }

        public static void ShowFailure(string message)
        {
            Show(message, false);
        }

        public static void ShowFromUpgradeMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            bool success = message.IndexOf("failed", System.StringComparison.OrdinalIgnoreCase) < 0
                && message.IndexOf("regressed", System.StringComparison.OrdinalIgnoreCase) < 0;
            Show(message, success);
        }

        private static void Show(string message, bool success)
        {
            if (!Application.isPlaying)
            {
                return;
            }

            EnsureInstance();
            if (instance == null)
            {
                return;
            }

            instance.Present(message, success);
        }

        private static void EnsureInstance()
        {
            if (instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<CraftStationResultToastBridge>();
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
            GameObject canvasGo = new GameObject("ToastCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = CraftStationResultToastLayoutRules.OverlayCanvasSortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject panelGo = new GameObject("ToastPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 1f);
            panelRt.pivot = new Vector2(0.5f, 1f);
            panelRt.sizeDelta = CraftStationResultToastLayoutRules.ToastSize;
            panelRt.anchoredPosition = CraftStationResultToastLayoutRules.ScreenOffsetFromTop;

            panelBg = panelGo.AddComponent<Image>();
            panelBg.raycastTarget = false;

            GameObject textGo = new GameObject("Message");
            textGo.transform.SetParent(panelGo.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(12f, 6f);
            textRt.offsetMax = new Vector2(-12f, -6f);

            messageText = textGo.AddComponent<Text>();
            messageText.font = uiFont;
            messageText.fontSize = CraftStationResultToastLayoutRules.FontSize;
            messageText.fontStyle = FontStyle.Bold;
            messageText.alignment = TextAnchor.MiddleCenter;
            messageText.color = Color.white;
            messageText.raycastTarget = false;
        }

        private void Present(string message, bool success)
        {
            if (messageText == null || panelBg == null || panelRt == null)
            {
                return;
            }

            string body = string.IsNullOrWhiteSpace(message)
                ? (success ? "Success." : "Failed.")
                : message.Trim();
            messageText.text = Truncate(body);
            panelBg.color = success
                ? new Color(0.12f, 0.42f, 0.28f, 0.96f)
                : new Color(0.48f, 0.14f, 0.14f, 0.96f);

            gameObject.SetActive(true);
            panelRt.gameObject.SetActive(true);
            if (rootCanvas != null)
            {
                rootCanvas.enabled = true;
            }

            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
            }

            hideRoutine = StartCoroutine(HideAfterDelay());
        }

        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSecondsRealtime(ToastDurationSeconds);
            HideImmediate();
            hideRoutine = null;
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

        private static string Truncate(string message)
        {
            if (string.IsNullOrWhiteSpace(message) || message.Length <= 72)
            {
                return message;
            }

            return message.Substring(0, 69) + "...";
        }
    }
}
