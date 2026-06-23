using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P4-D — expanded panel layout so synergy text does not overlap footer buttons.</summary>
    public static class CommercialPadPlacedBuildingPanelLayoutBridge
    {
        public const float PanelWidth = 440f;
        public const float PanelHeight = 500f;
        public const float BodyHeight = 300f;
        public const float BodyAnchoredY = 8f;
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
