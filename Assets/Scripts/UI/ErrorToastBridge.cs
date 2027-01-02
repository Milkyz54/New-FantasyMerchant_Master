using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Soft error toast (2s) — Design §21.3 / §P1-C.</summary>
    [DisallowMultipleComponent]
    public sealed class ErrorToastBridge : MonoBehaviour
    {
        private const string HostObjectName = "__ErrorToastBridgeHost";
        private const int OverlaySortingOrder = 32050;

        private static ErrorToastBridge instance;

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
            host.AddComponent<ErrorToastBridge>();
        }

        public static void ShowInsufficientGold(int requiredGold, int currentGold)
        {
            Show(ErrorToastRules.FormatInsufficientGold(requiredGold, currentGold));
        }

        public static void ShowBagFull()
        {
            TrophyBook.Did(74);
            Show(ErrorToastRules.FormatBagFull());
        }

        public static void ShowStaminaDepleted()
        {
            Show(ErrorToastRules.FormatStaminaDepleted());
        }

        public static bool TryShowCraftFailureAsSoftToast(string message)
        {
            if (!ErrorToastRules.ShouldRouteCraftFailureToSoftToast(message))
            {
                return false;
            }

            Show(message);
            return true;
        }

        public static void Show(string message)
        {
            if (!Application.isPlaying || string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            ToastQueueManager.Enqueue(
                ToastQueuePriority.P3_Normal,
                message.Trim(),
                ToastQueuePlacement.TopCenter,
                ToastQueueStyle.Neutral,
                ErrorToastRules.DefaultDurationSeconds);
        }

        private static void EnsureInstance()
        {
            if (instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<ErrorToastBridge>();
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
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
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
            GameObject canvasGo = new GameObject("ErrorToastCanvas");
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
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 1f);
            panelRt.pivot = new Vector2(0.5f, 1f);
            panelRt.sizeDelta = new Vector2(520f, 72f);
            panelRt.anchoredPosition = new Vector2(0f, -96f);

            panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.35f, 0.18f, 0.12f, 0.94f);
            panelBg.raycastTarget = false;

            GameObject textGo = new GameObject("Message");
            textGo.transform.SetParent(panelGo.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(14f, 8f);
            textRt.offsetMax = new Vector2(-14f, -8f);

            messageText = textGo.AddComponent<Text>();
            messageText.font = uiFont;
            messageText.fontSize = 20;
            messageText.fontStyle = FontStyle.Bold;
            messageText.alignment = TextAnchor.MiddleCenter;
            messageText.color = new Color(1f, 0.95f, 0.75f, 1f);
            messageText.horizontalOverflow = HorizontalWrapMode.Wrap;
            messageText.verticalOverflow = VerticalWrapMode.Overflow;
            messageText.raycastTarget = false;
        }

        private void Present(string message)
        {
            if (messageText == null || panelRt == null)
            {
                return;
            }

            messageText.text = message;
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
            yield return new WaitForSecondsRealtime(ErrorToastRules.DefaultDurationSeconds);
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
    }
}
