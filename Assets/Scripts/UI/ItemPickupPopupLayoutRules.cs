using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Layout for floating item pickup popups (Design §1 / §P1-A).</summary>
    public static class ItemPickupPopupLayoutRules
    {
        public static readonly Vector2 NormalPopupSize = new Vector2(280f, 72f);
        public static readonly Vector2 SpecialPopupSize = new Vector2(340f, 108f);
        /// <summary>A notice with buttons. It stays a small board over the hero's head; anything larger would be dressed as a window.</summary>
        public static readonly Vector2 ButtonPopupSize = new Vector2(400f, 128f);
        /// <summary>Where its headline, the words below and its buttons lie, from the lower edge (0) to the upper one (1). None reaches into another.</summary>
        public static readonly Vector2 HeadRow = new Vector2(0.775f, 0.975f), WordsRow = new Vector2(0.37f, 0.775f), ButtonRow = new Vector2(0.09f, 0.345f);
        public static readonly Vector2 AnchorFromHero = new Vector2(0f, 96f);
        public const float StackVerticalSpacing = 78f;
        /// <summary>How far a notice floats up in its time.</summary>
        public const float Rise = 36f;
        public const int TitleFontSize = 15;
        public const int SubtitleFontSize = 12;
        public const int OverlayCanvasSortingOrder = short.MaxValue - 2;
    }
}
