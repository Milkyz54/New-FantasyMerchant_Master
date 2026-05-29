using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Layout for floating item pickup popups (Design §1 / §P1-A).</summary>
    public static class ItemPickupPopupLayoutRules
    {
        public static readonly Vector2 NormalPopupSize = new Vector2(280f, 72f);
        public static readonly Vector2 SpecialPopupSize = new Vector2(340f, 108f);
        public static readonly Vector2 BagFullPopupSize = new Vector2(320f, 120f);
        public static readonly Vector2 AnchorFromHero = new Vector2(0f, 96f);
        public const float StackVerticalSpacing = 78f;
        public const int TitleFontSize = 15;
        public const int SubtitleFontSize = 12;
        public const int OverlayCanvasSortingOrder = short.MaxValue - 2;
    }
}
