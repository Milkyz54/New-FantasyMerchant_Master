using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>§P3-A — single overlay presenter for queued toasts.</summary>
    [DisallowMultipleComponent]
    public sealed class ToastQueueDisplayBridge : MonoBehaviour
    {
        private const string HostObjectName = "__ToastQueueDisplayBridge";
        private const int OverlaySortingOrder = 32040;

        private static ToastQueueDisplayBridge s_instance;

        private Canvas rootCanvas;
        private RectTransform panelRt;
        private Image panelBg;
        private Text messageText;
        private Font uiFont;
        private Coroutine hideRoutine;
        private bool m_subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            s_instance = host.AddComponent<ToastQueueDisplayBridge>();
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
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18)
                ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildUi();
            HideImmediate();
        }

        private void OnDestroy()
        {
            Unsubscribe();
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void Update()
        {
            TrySubscribe();
        }

        private void TrySubscribe()
        {
            if (m_subscribed)
            {
                return;
            }

            ToastQueueManager.OnShowRequested += HandleShowRequested;
            ToastQueueManager.OnHideRequested += HandleHideRequested;
            m_subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!m_subscribed)
            {
                return;
            }

            ToastQueueManager.OnShowRequested -= HandleShowRequested;
            ToastQueueManager.OnHideRequested -= HandleHideRequested;
            m_subscribed = false;
        }

        private static void HandleHideRequested()
        {
            s_instance?.HideImmediate();
        }

        private void HandleShowRequested(ToastQueueEntry entry)
        {
            if (entry == null)
            {
                ToastQueueManager.NotifyDisplayComplete();
                return;
            }

            Present(entry);
        }

        private void Present(ToastQueueEntry entry)
        {
            ApplyLayout(entry.Placement);
            ApplyStyle(entry.Style);
            messageText.text = entry.Message;
            panelRt.gameObject.SetActive(true);
            rootCanvas.enabled = true;

            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
            }

            float seconds = ToastQueueDurationRules.ResolveSeconds(entry);
            hideRoutine = StartCoroutine(HideAfter(seconds));
        }

        private void ApplyLayout(ToastQueuePlacement placement)
        {
            switch (placement)
            {
                case ToastQueuePlacement.BottomLeft:
                    panelRt.anchorMin = panelRt.anchorMax = new Vector2(0f, 0f);
                    panelRt.pivot = new Vector2(0f, 0f);
                    panelRt.anchoredPosition = new Vector2(24f, 24f);
                    panelRt.sizeDelta = new Vector2(520f, 72f);
                    break;
                case ToastQueuePlacement.ScreenCenter:
                    panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
                    panelRt.pivot = new Vector2(0.5f, 0.5f);
                    panelRt.anchoredPosition = Vector2.zero;
                    panelRt.sizeDelta = new Vector2(560f, 120f);
                    break;
                default:
                    panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 1f);
                    panelRt.pivot = new Vector2(0.5f, 1f);
                    panelRt.anchoredPosition = new Vector2(0f, -96f);
                    panelRt.sizeDelta = new Vector2(520f, 72f);
                    break;
            }
        }

        private void ApplyStyle(ToastQueueStyle style)
        {
            switch (style)
            {
                case ToastQueueStyle.Success:
                    panelBg.color = new Color(0.12f, 0.42f, 0.28f, 0.96f);
                    messageText.color = Color.white;
                    break;
                case ToastQueueStyle.Failure:
                    panelBg.color = new Color(0.48f, 0.14f, 0.14f, 0.96f);
                    messageText.color = Color.white;
                    break;
                case ToastQueueStyle.LevelUp:
                    panelBg.color = new Color(0.08f, 0.1f, 0.16f, 0.88f);
                    messageText.color = new Color(1f, 0.94f, 0.62f, 1f);
                    break;
                default:
                    panelBg.color = new Color(0.35f, 0.18f, 0.12f, 0.94f);
                    messageText.color = new Color(1f, 0.95f, 0.75f, 1f);
                    break;
            }
        }

        private IEnumerator HideAfter(float seconds)
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0.1f, seconds));
            HideImmediate();
            hideRoutine = null;
            ToastQueueManager.NotifyDisplayComplete();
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

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("ToastQueueCanvas");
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
            panelBg = panelGo.AddComponent<Image>();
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
            messageText.horizontalOverflow = HorizontalWrapMode.Wrap;
            messageText.verticalOverflow = VerticalWrapMode.Overflow;
            messageText.raycastTarget = false;
        }
    }
}
