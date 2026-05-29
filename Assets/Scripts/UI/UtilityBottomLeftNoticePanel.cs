using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Bottom-left toast (UIManager global status overlay is hidden at runtime).</summary>
    public static class UtilityBottomLeftNoticePanel
    {
        private const string RootName = "UtilityBottomLeftNotice";
        private const float DefaultDurationSeconds = 9f;

        private static GameObject s_root;
        private static Canvas s_canvas;
        private static TextMeshProUGUI s_body;
        private static Coroutine s_hideRoutine;
        private static UtilityBottomLeftNoticeHost s_host;

        public static void Show(string message, float durationSeconds = DefaultDurationSeconds)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            EnsureHud();
            if (s_body != null)
            {
                s_body.text = message.Trim();
            }

            if (s_root != null)
            {
                s_root.SetActive(true);
                s_root.transform.SetAsLastSibling();
            }

            EnsureHost();
            if (s_host != null)
            {
                if (s_hideRoutine != null)
                {
                    s_host.StopCoroutine(s_hideRoutine);
                }

                s_hideRoutine = s_host.StartCoroutine(HideAfter(durationSeconds));
            }

            Debug.Log($"[UtilityNotice] {message}");
        }

        private static IEnumerator HideAfter(float seconds)
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(1f, seconds));
            if (s_root != null)
            {
                s_root.SetActive(false);
            }

            s_hideRoutine = null;
        }

        private static void EnsureHost()
        {
            if (s_host != null)
            {
                return;
            }

            GameObject hostGo = new GameObject(nameof(UtilityBottomLeftNoticeHost));
            Object.DontDestroyOnLoad(hostGo);
            s_host = hostGo.AddComponent<UtilityBottomLeftNoticeHost>();
        }

        private static void EnsureHud()
        {
            if (s_root != null && s_canvas != null)
            {
                return;
            }

            GameObject canvasGo = new GameObject("UtilityBottomLeftNoticeCanvas");
            s_canvas = canvasGo.AddComponent<Canvas>();
            s_canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            s_canvas.overrideSorting = true;
            s_canvas.sortingOrder = 4600;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            Object.DontDestroyOnLoad(canvasGo);

            s_root = new GameObject(RootName, typeof(RectTransform));
            s_root.transform.SetParent(s_canvas.transform, false);
            RectTransform rootRect = s_root.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.zero;
            rootRect.pivot = Vector2.zero;
            rootRect.anchoredPosition = new Vector2(16f, 16f);
            rootRect.sizeDelta = new Vector2(360f, 72f);

            GameObject panel = new GameObject("Panel", typeof(RectTransform));
            panel.transform.SetParent(s_root.transform, false);
            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = new Color(0.05f, 0.08f, 0.14f, 0.92f);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(panel.transform, false);
            s_body = bodyGo.AddComponent<TextMeshProUGUI>();
            s_body.fontSize = 14f;
            s_body.color = new Color(0.95f, 0.92f, 0.82f, 1f);
            s_body.alignment = TextAlignmentOptions.TopLeft;
            s_body.enableWordWrapping = true;
            TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (font != null)
            {
                s_body.font = font;
            }

            RectTransform bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(10f, 8f);
            bodyRect.offsetMax = new Vector2(-10f, -8f);
        }

        private sealed class UtilityBottomLeftNoticeHost : MonoBehaviour
        {
        }
    }
}
