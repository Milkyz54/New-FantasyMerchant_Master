using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Scroll viewport for warehouse Animals tab list.</summary>
    public static class FarmAnimalsTabScrollBridge
    {
        public const float ScrollSensitivity = 24f;

        public static Transform CreateScrollListContent(RectTransform tabRoot)
        {
            if (tabRoot == null)
            {
                return null;
            }

            Transform existing = tabRoot.Find("AnimalsScroll/Viewport/AnimalsList");
            if (existing != null)
            {
                return existing;
            }

            GameObject scrollGo = new GameObject("AnimalsScroll", typeof(RectTransform));
            scrollGo.transform.SetParent(tabRoot, false);
            RectTransform srt = scrollGo.GetComponent<RectTransform>();
            StretchFull(srt);

            ScrollRect sr = scrollGo.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = ScrollSensitivity;
            sr.inertia = true;
            sr.decelerationRate = 0.135f;
            Image scrollBg = scrollGo.AddComponent<Image>();
            scrollBg.color = new Color(0f, 0f, 0f, 0.08f);
            scrollBg.raycastTarget = true;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform));
            viewport.transform.SetParent(scrollGo.transform, false);
            RectTransform vrt = viewport.GetComponent<RectTransform>();
            StretchFull(vrt);
            viewport.AddComponent<RectMask2D>();
            Image vimg = viewport.AddComponent<Image>();
            vimg.color = Color.white;
            vimg.raycastTarget = false;
            sr.viewport = vrt;

            GameObject inner = new GameObject("AnimalsList", typeof(RectTransform));
            inner.transform.SetParent(viewport.transform, false);
            RectTransform ir = inner.GetComponent<RectTransform>();
            ir.anchorMin = new Vector2(0f, 1f);
            ir.anchorMax = new Vector2(1f, 1f);
            ir.pivot = new Vector2(0.5f, 1f);
            ir.offsetMin = Vector2.zero;
            ir.offsetMax = Vector2.zero;
            VerticalLayoutGroup vlg = inner.AddComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.spacing = 8f;
            vlg.padding = new RectOffset(4, 4, 6, 8);
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;
            ContentSizeFitter cf = inner.AddComponent<ContentSizeFitter>();
            cf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = ir;

            AttachVerticalScrollbar(scrollGo.transform, sr, srt);
            return inner.transform;
        }

        private static void AttachVerticalScrollbar(Transform scrollRoot, ScrollRect sr, RectTransform scrollRt)
        {
            GameObject sbGo = new GameObject("Scrollbar Vertical", typeof(RectTransform));
            sbGo.transform.SetParent(scrollRoot, false);
            RectTransform sbRt = sbGo.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1f, 0f);
            sbRt.anchorMax = new Vector2(1f, 1f);
            sbRt.pivot = new Vector2(1f, 1f);
            sbRt.sizeDelta = new Vector2(14f, 0f);
            sbRt.anchoredPosition = Vector2.zero;
            Image sbBg = sbGo.AddComponent<Image>();
            sbBg.color = new Color(0.08f, 0.08f, 0.1f, 0.55f);

            GameObject handleArea = new GameObject("Sliding Area", typeof(RectTransform));
            handleArea.transform.SetParent(sbGo.transform, false);
            RectTransform haRt = handleArea.GetComponent<RectTransform>();
            StretchFull(haRt);
            haRt.offsetMin = new Vector2(2f, 2f);
            haRt.offsetMax = new Vector2(-2f, -2f);

            GameObject handle = new GameObject("Handle", typeof(RectTransform));
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRt = handle.GetComponent<RectTransform>();
            hRt.anchorMin = Vector2.zero;
            hRt.anchorMax = Vector2.one;
            hRt.offsetMin = Vector2.zero;
            hRt.offsetMax = Vector2.zero;
            Image handleImg = handle.AddComponent<Image>();
            handleImg.color = new Color(0.55f, 0.58f, 0.65f, 0.95f);

            Scrollbar scrollbar = sbGo.AddComponent<Scrollbar>();
            scrollbar.handleRect = hRt;
            scrollbar.targetGraphic = handleImg;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            sr.verticalScrollbar = scrollbar;
            sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
            sr.verticalScrollbarSpacing = -14f;
            scrollRt.offsetMax = new Vector2(-2f, scrollRt.offsetMax.y);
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
