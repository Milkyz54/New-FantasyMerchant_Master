using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P4-D — expanded panel layout: the title at the top, the text below it, and neither the title nor the buttons over a line of it.</summary>
    public static class CommercialPadPlacedBuildingPanelLayoutBridge
    {
        public const float PanelWidth = 440f;
        public const float PanelHeight = 500f;
        public const float TitleHeight = 36f;
        public const float TitleAnchoredY = 216f;
        public const float BodyHeight = 356f;
        public const float BodyAnchoredY = 14f;
        public const float FooterHeight = 52f;
        public const float FooterAnchoredY = -198f;

        public static void ApplyExpandedLayout(
            RectTransform panelRoot,
            RectTransform bodyRect,
            RectTransform footerRect)
        {
            if (panelRoot != null)
            {
                panelRoot.sizeDelta = new Vector2(PanelWidth, PanelHeight);
            }

            if (bodyRect != null)
            {
                bodyRect.sizeDelta = new Vector2(400f, BodyHeight);
                bodyRect.anchoredPosition = new Vector2(0f, BodyAnchoredY);
            }

            if (footerRect != null)
            {
                footerRect.anchoredPosition = new Vector2(0f, FooterAnchoredY);
            }
        }
    }
}
