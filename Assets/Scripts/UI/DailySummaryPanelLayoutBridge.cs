using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Modal chrome for daily summary — overlay canvas, scroll body, bottom close.</summary>
    public static class DailySummaryPanelLayoutBridge
    {
        public const int OverlayCanvasSortingOrder = short.MaxValue - 14;

        public static void EnsureModalLayout(RectTransform root, Text summaryText, Button closeButton, Vector2 panelSize)
        {
            if (root == null)
            {
                return;
            }

            DailySummaryFullscreenOverlayBridge.Apply(root, summaryText, closeButton);
        }

        public static void ResetScrollToTop(Text summaryText)
        {
            if (summaryText == null)
            {
                return;
            }

            Transform scroll = summaryText.transform.parent;
            while (scroll != null && scroll.GetComponent<ScrollRect>() == null)
            {
                scroll = scroll.parent;
            }

            ScrollRect sr = scroll != null ? scroll.GetComponent<ScrollRect>() : null;
            if (sr != null)
            {
                Canvas.ForceUpdateCanvases();
                sr.verticalNormalizedPosition = 1f;
            }
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
