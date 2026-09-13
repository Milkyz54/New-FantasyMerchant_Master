using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>NPC shop list scroll tuning — faster wheel + vertical scrollbar.</summary>
    public static class NpcShopPanelScrollBridge
    {
        public const float ScrollSensitivity = 400f;

        public static void Configure(ScrollRect scrollRect, Transform scrollRoot)
        {
            if (scrollRect == null || scrollRoot == null)
            {
                return;
            }

            scrollRect.scrollSensitivity = ScrollSensitivity;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = 0.25f;
            scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;

            if (scrollRect.verticalScrollbar != null)
            {
                return;
            }

            RectTransform scrollRt = scrollRoot as RectTransform;
            if (scrollRt == null)
            {
                scrollRt = scrollRoot.GetComponent<RectTransform>();
            }

            GameObject sbGo = new GameObject("Scrollbar Vertical", typeof(RectTransform));
            sbGo.transform.SetParent(scrollRoot, false);
            RectTransform sbRt = sbGo.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1f, 0f);
            sbRt.anchorMax = new Vector2(1f, 1f);
            sbRt.pivot = new Vector2(1f, 1f);
            sbRt.sizeDelta = new Vector2(16f, 0f);
            sbRt.anchoredPosition = Vector2.zero;
            Image sbBg = sbGo.AddComponent<Image>();
            sbBg.color = new Color(0.12f, 0.1f, 0.14f, 0.5f);

            GameObject handleArea = new GameObject("Sliding Area", typeof(RectTransform));
            handleArea.transform.SetParent(sbGo.transform, false);
            RectTransform haRt = handleArea.GetComponent<RectTransform>();
            StretchFull(haRt);
            haRt.offsetMin = new Vector2(3f, 3f);
            haRt.offsetMax = new Vector2(-3f, -3f);

            GameObject handle = new GameObject("Handle", typeof(RectTransform));
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRt = handle.GetComponent<RectTransform>();
            StretchFull(hRt);
            Image handleImg = handle.AddComponent<Image>();
            handleImg.color = new Color(0.75f, 0.55f, 0.68f, 0.95f);

            Scrollbar scrollbar = sbGo.AddComponent<Scrollbar>();
            scrollbar.handleRect = hRt;
            scrollbar.targetGraphic = handleImg;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            scrollRect.verticalScrollbar = scrollbar;
            scrollRect.verticalScrollbarSpacing = -16f;

            if (scrollRt != null)
            {
                scrollRt.offsetMax = new Vector2(-8f, scrollRt.offsetMax.y);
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
