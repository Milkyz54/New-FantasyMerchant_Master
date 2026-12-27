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
        /// <summary>The button of a house that has something for the hero stands between the text and the other buttons.</summary>
        public const float ServiceAnchoredY = -147f;
        public const float ServiceHeight = 42f;
        private const float ServiceRoom = 40f;

        public static void ApplyExpandedLayout(
            RectTransform panelRoot,
            RectTransform bodyRect,
            RectTransform footerRect,
            bool withService = false)
        {
            if (panelRoot != null)
            {
                panelRoot.sizeDelta = new Vector2(PanelWidth, PanelHeight);
            }

            if (bodyRect != null)
            {
                float less = withService ? ServiceRoom : 0f;
                bodyRect.sizeDelta = new Vector2(400f, BodyHeight - less);
                bodyRect.anchoredPosition = new Vector2(0f, BodyAnchoredY + less * 0.5f);
            }

            if (footerRect != null)
            {
                footerRect.anchoredPosition = new Vector2(0f, FooterAnchoredY);
            }
        }
    }
}
