using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Stardew-style fullscreen black overlay + scrollable summary text.</summary>
    public static class DailySummaryFullscreenOverlayBridge
    {
        private const string BlackBackdropName = "BlackBackdrop";
        private const string ParchmentName = "ParchmentCard";
        private const string TitleName = "SummaryTitle";
        private static readonly Color BackdropBlack = new Color(0f, 0f, 0f, 0.96f);
        private static readonly Color ParchmentTan = new Color(0.91f, 0.84f, 0.72f, 0.98f);
        private static readonly Color ParchmentText = new Color(0.22f, 0.16f, 0.1f, 1f);

        public static void Apply(RectTransform root, Text summaryText, Button closeButton)
        {
            if (root == null)
            {
                return;
            }

            StretchFullScreen(root);
            EnsureOverlayCanvas(root);
            EnsureBlackBackdrop(root);
            RectTransform parchment = EnsureParchmentCard(root);
            EnsureTitle(parchment);
            EnsureScrollOnParchment(parchment, summaryText);
            StyleSummaryText(summaryText);
            EnsureCloseButton(closeButton, parchment);
            DailySummaryPanelLayoutBridge.ResetScrollToTop(summaryText);
        }

        /// <summary>The first line goes over the sheet as its heading when a ruled line follows it; the rest is the report.</summary>
        public static void Write(Text summaryText, string words)
        {
            Transform card = summaryText.transform;
            while (card != null && card.name != ParchmentName) card = card.parent;
            Text title = card != null && card.Find(TitleName) is { } found && found ? found.GetComponent<Text>() : null;
            string[] parts = words.Split(new[] { '\n' }, 3);
            bool split = title != null && parts.Length == 3 && parts[1].StartsWith("──");
            if (title != null) title.text = split ? parts[0] : string.Empty;
            summaryText.text = split ? parts[2] : words;
        }

        private static void EnsureTitle(RectTransform parchment)
        {
            if (parchment.Find(TitleName) != null) return;
            Text title = PixelUi.Label(parchment, TitleName, string.Empty, PixelUi.TitleText, PixelUi.Ink, TextAnchor.MiddleCenter);
            RectTransform rt = title.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -18f);
            rt.sizeDelta = new Vector2(-56f, 52f);
        }

        private static void StretchFullScreen(RectTransform root)
        {
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.pivot = new Vector2(0.5f, 0.5f);
            root.anchoredPosition = Vector2.zero;
            root.sizeDelta = Vector2.zero;
        }

        private static void EnsureOverlayCanvas(RectTransform root)
        {
            Canvas canvas = root.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = root.gameObject.AddComponent<Canvas>();
            }

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = DailySummaryPanelLayoutBridge.OverlayCanvasSortingOrder;

            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = root.gameObject.AddComponent<CanvasScaler>();
            }

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            if (root.GetComponent<GraphicRaycaster>() == null)
            {
                root.gameObject.AddComponent<GraphicRaycaster>();
            }
        }

        private static void EnsureBlackBackdrop(RectTransform root)
        {
            Transform legacyBg = root.Find("Background");
            if (legacyBg != null)
            {
                legacyBg.gameObject.SetActive(false);
            }

            Transform backdrop = root.Find(BlackBackdropName);
            GameObject go = backdrop != null ? backdrop.gameObject : new GameObject(BlackBackdropName, typeof(RectTransform));
            go.transform.SetParent(root, false);
            go.transform.SetAsFirstSibling();

            RectTransform rt = go.GetComponent<RectTransform>();
            StretchFull(rt);

            Image img = go.GetComponent<Image>();
            if (img == null)
            {
                img = go.AddComponent<Image>();
            }

            img.color = BackdropBlack;
            img.raycastTarget = true;
        }

        private static RectTransform EnsureParchmentCard(RectTransform root)
        {
            Transform existing = root.Find(ParchmentName);
            GameObject cardGo = existing != null ? existing.gameObject : new GameObject(ParchmentName, typeof(RectTransform));
            cardGo.transform.SetParent(root, false);

            RectTransform rt = cardGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(860f, 720f);

            Image img = cardGo.GetComponent<Image>();
            if (img == null)
            {
                img = cardGo.AddComponent<Image>();
            }

            img.color = ParchmentTan;
            img.raycastTarget = true;
            return rt;
        }

        private static void EnsureScrollOnParchment(RectTransform parchment, Text summaryText)
        {
            if (parchment == null || summaryText == null)
            {
                return;
            }

            Transform scrollT = parchment.Find("SummaryScroll");
            GameObject scrollGo = scrollT != null
                ? scrollT.gameObject
                : new GameObject("SummaryScroll", typeof(RectTransform));
            scrollGo.transform.SetParent(parchment, false);

            RectTransform scrollRt = scrollGo.GetComponent<RectTransform>();
            scrollRt.anchorMin = Vector2.zero;
            scrollRt.anchorMax = Vector2.one;
            scrollRt.offsetMin = new Vector2(28f, 72f);
            scrollRt.offsetMax = new Vector2(-28f, -84f);

            Image scrollBg = scrollGo.GetComponent<Image>();
            if (scrollBg == null)
            {
                scrollBg = scrollGo.AddComponent<Image>();
            }

            scrollBg.color = new Color(0f, 0f, 0f, 0.06f);
            scrollBg.raycastTarget = true;

            ScrollRect sr = scrollGo.GetComponent<ScrollRect>();
            if (sr == null)
            {
                sr = scrollGo.AddComponent<ScrollRect>();
            }

            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 28f;

            Transform viewportT = scrollGo.transform.Find("Viewport");
            GameObject viewportGo = viewportT != null
                ? viewportT.gameObject
                : new GameObject("Viewport", typeof(RectTransform));
            viewportGo.transform.SetParent(scrollGo.transform, false);
            RectTransform vrt = viewportGo.GetComponent<RectTransform>();
            StretchFull(vrt);
            vrt.offsetMin = new Vector2(24f, 14f);
            vrt.offsetMax = new Vector2(-24f, -18f);

            RectMask2D mask = viewportGo.GetComponent<RectMask2D>();
            if (mask == null)
            {
                mask = viewportGo.AddComponent<RectMask2D>();
            }

            sr.viewport = vrt;

            summaryText.transform.SetParent(viewportGo.transform, false);
            RectTransform textRt = summaryText.rectTransform;
            textRt.anchorMin = new Vector2(0f, 1f);
            textRt.anchorMax = new Vector2(1f, 1f);
            textRt.pivot = new Vector2(0.5f, 1f);
            textRt.anchoredPosition = Vector2.zero;
            textRt.sizeDelta = new Vector2(0f, 0f);
            textRt.offsetMin = new Vector2(12f, textRt.offsetMin.y);
            textRt.offsetMax = new Vector2(-12f, textRt.offsetMax.y);

            ContentSizeFitter fitter = summaryText.GetComponent<ContentSizeFitter>();
            if (fitter == null)
            {
                fitter = summaryText.gameObject.AddComponent<ContentSizeFitter>();
            }

            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.content = textRt;
        }

        private static void StyleSummaryText(Text summaryText)
        {
            if (summaryText == null)
            {
                return;
            }

            summaryText.color = ParchmentText;
            summaryText.fontSize = PixelUi.HeadText;
            summaryText.lineSpacing = 1.2f;
            summaryText.alignment = TextAnchor.UpperLeft;
            summaryText.horizontalOverflow = HorizontalWrapMode.Wrap;
            summaryText.verticalOverflow = VerticalWrapMode.Overflow;
            summaryText.resizeTextForBestFit = false;
            summaryText.supportRichText = false;
        }

        private static void EnsureCloseButton(Button closeButton, RectTransform parchment)
        {
            if (closeButton == null || parchment == null)
            {
                return;
            }

            closeButton.transform.SetParent(parchment, false);
            RectTransform rt = closeButton.transform as RectTransform;
            if (rt == null)
            {
                return;
            }

            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 16f);
            rt.sizeDelta = new Vector2(160f, 40f);
            closeButton.transform.SetAsLastSibling();

            Image img = closeButton.GetComponent<Image>();
            if (img != null)
            {
                img.color = new Color(0.45f, 0.32f, 0.22f, 1f);
            }

            Text label = closeButton.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.color = Color.white;
                label.fontSize = 18;
                label.text = "Close";
            }
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
        }
    }
}
