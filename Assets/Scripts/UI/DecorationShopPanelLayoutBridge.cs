using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Robin construction shop panel — full-width list + category tray insets.</summary>
    public static class DecorationShopPanelLayoutBridge
    {
        public const float SidePadding = 16f;
        public const float ListBottomPadding = 44f;
        public const float CategoryTopInset = 260f;
        public const float CategoryBlockHeight = 64f;
        public const float ListTopInset = CategoryTopInset + CategoryBlockHeight + 4f;

        public static void ApplyCategoryTrayLayout(RectTransform trayRt)
        {
            if (trayRt == null)
            {
                return;
            }

            trayRt.anchorMin = new Vector2(0f, 1f);
            trayRt.anchorMax = new Vector2(1f, 1f);
            trayRt.pivot = new Vector2(0.5f, 1f);
            trayRt.offsetMin = new Vector2(SidePadding, -(CategoryTopInset + CategoryBlockHeight));
            trayRt.offsetMax = new Vector2(-SidePadding, -CategoryTopInset);
        }

        public static void ApplyItemListLayout(RectTransform scrollRt)
        {
            if (scrollRt == null)
            {
                return;
            }

            scrollRt.anchorMin = Vector2.zero;
            scrollRt.anchorMax = Vector2.one;
            scrollRt.pivot = new Vector2(0.5f, 0.5f);
            scrollRt.offsetMin = new Vector2(SidePadding, ListBottomPadding);
            scrollRt.offsetMax = new Vector2(-SidePadding, -ListTopInset);
        }

        public static void SyncListContentToViewport(ScrollRect listScroll, RectTransform contentRt)
        {
            if (listScroll == null || listScroll.viewport == null || contentRt == null)
            {
                return;
            }

            float width = listScroll.viewport.rect.width;
            if (width <= 1f)
            {
                return;
            }

            contentRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        }
    }
}
