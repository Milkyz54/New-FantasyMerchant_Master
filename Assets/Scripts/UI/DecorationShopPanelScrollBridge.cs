using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Robin construction shop scroll tuning — item list + category strip.</summary>
    public static class DecorationShopPanelScrollBridge
    {
        public const float ItemListScrollSensitivity = 400f;
        public const float CategoryScrollSensitivity = 120f;

        public static void ConfigureItemList(ScrollRect scrollRect)
        {
            if (scrollRect == null)
            {
                return;
            }

            scrollRect.scrollSensitivity = ItemListScrollSensitivity;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = 0.25f;
            scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;

            if (scrollRect.verticalScrollbar != null)
            {
                return;
            }

            Transform scrollRoot = scrollRect.transform;
            GameObject sbGo = new GameObject("Scrollbar Vertical", typeof(RectTransform));
            sbGo.transform.SetParent(scrollRoot, false);
            RectTransform sbRt = sbGo.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1f, 0f);
            sbRt.anchorMax = new Vector2(1f, 1f);
            sbRt.pivot = new Vector2(1f, 1f);
            sbRt.sizeDelta = new Vector2(14f, 0f);
            sbRt.anchoredPosition = Vector2.zero;
            Image sbBg = sbGo.AddComponent<Image>();
            sbBg.color = new Color(0.12f, 0.1f, 0.14f, 0.55f);

            GameObject handleArea = new GameObject("Sliding Area", typeof(RectTransform));
            handleArea.transform.SetParent(sbGo.transform, false);
            RectTransform haRt = handleArea.GetComponent<RectTransform>();
            StretchFull(haRt);
            haRt.offsetMin = new Vector2(2f, 2f);
            haRt.offsetMax = new Vector2(-2f, -2f);

            GameObject handle = new GameObject("Handle", typeof(RectTransform));
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRt = handle.GetComponent<RectTransform>();
            StretchFull(hRt);
            Image handleImg = handle.AddComponent<Image>();
            handleImg.color = new Color(0.55f, 0.72f, 0.95f, 0.95f);

            Scrollbar scrollbar = sbGo.AddComponent<Scrollbar>();
            scrollbar.handleRect = hRt;
            scrollbar.targetGraphic = handleImg;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            scrollRect.verticalScrollbar = scrollbar;
            scrollRect.verticalScrollbarSpacing = -14f;

            RectTransform scrollRt = scrollRoot.GetComponent<RectTransform>();
            if (scrollRt != null)
            {
                scrollRt.offsetMax = new Vector2(-2f, scrollRt.offsetMax.y);
            }
        }

        public static void ConfigureCategoryStrip(ScrollRect scrollRect, Transform trayRoot)
        {
            if (scrollRect == null)
            {
                return;
            }

            scrollRect.scrollSensitivity = CategoryScrollSensitivity;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = 0.2f;
            scrollRect.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;

            if (scrollRect.horizontalScrollbar != null)
            {
                return;
            }

            Transform parent = trayRoot != null ? trayRoot : scrollRect.transform.parent;
            if (parent == null)
            {
                return;
            }

            GameObject sbGo = new GameObject("Category Scrollbar", typeof(RectTransform));
            sbGo.transform.SetParent(parent, false);
            RectTransform sbRt = sbGo.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(0f, 0f);
            sbRt.anchorMax = new Vector2(1f, 0f);
            sbRt.pivot = new Vector2(0.5f, 0f);
            sbRt.sizeDelta = new Vector2(-16f, 10f);
            sbRt.anchoredPosition = new Vector2(0f, 2f);
            Image sbBg = sbGo.AddComponent<Image>();
            sbBg.color = new Color(0.1f, 0.12f, 0.16f, 0.65f);

            GameObject handleArea = new GameObject("Sliding Area", typeof(RectTransform));
            handleArea.transform.SetParent(sbGo.transform, false);
            RectTransform haRt = handleArea.GetComponent<RectTransform>();
            StretchFull(haRt);
            haRt.offsetMin = new Vector2(2f, 1f);
            haRt.offsetMax = new Vector2(-2f, -1f);

            GameObject handle = new GameObject("Handle", typeof(RectTransform));
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRt = handle.GetComponent<RectTransform>();
            StretchFull(hRt);
            Image handleImg = handle.AddComponent<Image>();
            handleImg.color = new Color(0.55f, 0.72f, 0.95f, 0.95f);

            Scrollbar scrollbar = sbGo.AddComponent<Scrollbar>();
            scrollbar.handleRect = hRt;
            scrollbar.targetGraphic = handleImg;
            scrollbar.direction = Scrollbar.Direction.LeftToRight;

            scrollRect.horizontalScrollbar = scrollbar;
            scrollRect.horizontalScrollbarSpacing = 0f;

            RectTransform scrollRt = scrollRect.GetComponent<RectTransform>();
            if (scrollRt != null)
            {
                scrollRt.offsetMax = new Vector2(scrollRt.offsetMax.x, -12f);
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
