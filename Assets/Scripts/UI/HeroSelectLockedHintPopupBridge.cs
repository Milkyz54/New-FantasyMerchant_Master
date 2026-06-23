using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Center popup ~3s for locked hero [Unlock] (§HS13).</summary>
    [DisallowMultipleComponent]
    public sealed class HeroSelectLockedHintPopupBridge : MonoBehaviour
    {
        private const string HostObjectName = "__HeroSelectLockedHintPopupHost";
        private const int OverlayCanvasSortingOrder = short.MaxValue - 14;

        private static HeroSelectLockedHintPopupBridge instance;

        private Canvas rootCanvas;
        private CanvasGroup panelGroup;
        private TextMeshProUGUI bodyText;
        private TMP_FontAsset fontAsset;
        private Coroutine hideRoutine;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            instance = host.AddComponent<HeroSelectLockedHintPopupBridge>();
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
            HideImmediate();
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        public static void ShowLockedHeroHint()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            ToastQueueManager.Enqueue(
                ToastQueuePriority.P3_Normal,
                HeroSelectLockedHintPopupUiRules.ResolveMessage(),
                ToastQueuePlacement.ScreenCenter,
                ToastQueueStyle.Neutral,
                3f);
        }

        private void Show(string message)
        {
            if (panelGroup == null || bodyText == null)
            {
                return;
            }

            bodyText.text = string.IsNullOrWhiteSpace(message)
                ? HeroSelectLockedHintPopupUiRules.ResolveMessage()
                : message.Trim();
            panelGroup.alpha = 1f;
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
            float hold = Mathf.Max(0.1f, HeroSelectLockedHintPopupUiRules.DisplaySeconds);
            yield return new WaitForSecondsRealtime(hold);

            float fade = Mathf.Max(0.05f, HeroSelectLockedHintPopupUiRules.FadeOutSeconds);
            float elapsed = 0f;
            while (elapsed < fade)
            {
                elapsed += Time.unscaledDeltaTime;
                if (panelGroup != null)
                {
                    panelGroup.alpha = 1f - Mathf.Clamp01(elapsed / fade);
                }

                yield return null;
            }

            HideImmediate();
            hideRoutine = null;
        }

        private void HideImmediate()
        {
            if (panelGroup != null)
            {
                panelGroup.alpha = 0f;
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
            gameObject.AddComponent<GraphicRaycaster>();
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject panel = new GameObject("HintPanel", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            panel.transform.SetParent(transform, false);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.pivot = new Vector2(0.5f, 0.5f);
            prt.anchoredPosition = Vector2.zero;
            prt.sizeDelta = new Vector2(520f, 120f);
            panel.GetComponent<Image>().color = new Color(0.12f, 0.1f, 0.16f, 0.92f);
            panelGroup = panel.GetComponent<CanvasGroup>();

            GameObject titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGo.transform.SetParent(panel.transform, false);
            RectTransform titleRt = titleGo.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.sizeDelta = new Vector2(0f, 32f);
            titleRt.anchoredPosition = new Vector2(0f, -8f);
            TextMeshProUGUI titleTmp = titleGo.GetComponent<TextMeshProUGUI>();
            titleTmp.text = "Hero Locked";
            titleTmp.fontSize = 22f;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = new Color(1f, 0.92f, 0.55f, 1f);
            if (fontAsset != null)
            {
                titleTmp.font = fontAsset;
            }

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
            bodyGo.transform.SetParent(panel.transform, false);
            RectTransform bodyRt = bodyGo.GetComponent<RectTransform>();
            bodyRt.anchorMin = Vector2.zero;
            bodyRt.anchorMax = Vector2.one;
            bodyRt.offsetMin = new Vector2(16f, 12f);
            bodyRt.offsetMax = new Vector2(-16f, -40f);
            bodyText = bodyGo.GetComponent<TextMeshProUGUI>();
            bodyText.fontSize = 18f;
            bodyText.alignment = TextAlignmentOptions.Center;
            bodyText.enableWordWrapping = true;
            bodyText.color = Color.white;
            if (fontAsset != null)
            {
                bodyText.font = fontAsset;
            }
        }
    }
}
