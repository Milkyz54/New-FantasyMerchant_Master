using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Scroll viewport for daily summary text when livestock block is long.</summary>
    public static class DailySummaryScrollBridge
    {
        public static void EnsureScrollAroundSummaryText(Text summaryText, Vector2 panelSize)
        {
            if (summaryText == null)
            {
                return;
            }

            RectTransform textRt = summaryText.rectTransform;
            Transform parent = textRt.parent;
            if (parent == null)
            {
                return;
            }

            Transform existingScroll = parent.Find("SummaryScroll");
            if (existingScroll != null)
            {
                return;
            }

            Vector2 anchored = textRt.anchoredPosition;
            Vector2 size = textRt.sizeDelta;

            GameObject scrollGo = new GameObject("SummaryScroll", typeof(RectTransform));
            scrollGo.transform.SetParent(parent, false);
            RectTransform scrollRt = scrollGo.GetComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0.5f, 0.5f);
            scrollRt.anchorMax = new Vector2(0.5f, 0.5f);
            scrollRt.pivot = new Vector2(0.5f, 0.5f);
            scrollRt.anchoredPosition = anchored;
            scrollRt.sizeDelta = new Vector2(panelSize.x - 40f, panelSize.y - 200f);

            Image scrollBg = scrollGo.AddComponent<Image>();
            scrollBg.color = new Color(0f, 0f, 0f, 0.12f);
            scrollBg.raycastTarget = true;

            ScrollRect sr = scrollGo.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 24f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform));
            viewport.transform.SetParent(scrollGo.transform, false);
            RectTransform vrt = viewport.GetComponent<RectTransform>();
            StretchFull(vrt);
            viewport.AddComponent<RectMask2D>();
            sr.viewport = vrt;

            textRt.SetParent(viewport.transform, false);
            StretchFull(textRt);
            textRt.sizeDelta = size;
            textRt.anchoredPosition = Vector2.zero;
            textRt.pivot = new Vector2(0.5f, 1f);
            textRt.anchorMin = new Vector2(0f, 1f);
            textRt.anchorMax = new Vector2(1f, 1f);
            textRt.offsetMin = new Vector2(8f, textRt.offsetMin.y);
            textRt.offsetMax = new Vector2(-8f, textRt.offsetMax.y);

            ContentSizeFitter fitter = summaryText.gameObject.GetComponent<ContentSizeFitter>();
            if (fitter == null)
            {
                fitter = summaryText.gameObject.AddComponent<ContentSizeFitter>();
            }

            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            summaryText.verticalOverflow = VerticalWrapMode.Overflow;
            summaryText.horizontalOverflow = HorizontalWrapMode.Wrap;
            sr.content = textRt;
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
